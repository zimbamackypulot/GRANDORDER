using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Web.Data;

public static class Security
{
    // ----- logged-in sessions -----

    public static ClaimsPrincipal Principal(string email, string contact, string role, string passwordHash) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, email),
            new Claim("contact", contact ?? ""),
            new Claim(ClaimTypes.Role, role),
            new Claim("stamp", Stamp(passwordHash)),
        ], CookieAuthenticationDefaults.AuthenticationScheme));

    private static string Stamp(string passwordHash) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(passwordHash)))[..16];

    /// <summary>Ends a session when the account is gone, its role changed or its password changed.</summary>
    public static async Task Validate(CookieValidatePrincipalContext context)
    {
        var user = Db.Rows("SELECT Role, PasswordHash FROM users WHERE Email = @e", ("@e", context.Principal.Identity?.Name)).FirstOrDefault();
        if (user != null && context.Principal.IsInRole(user["Role"]) &&
            context.Principal.FindFirst("stamp")?.Value == Stamp(user["PasswordHash"])) return;

        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }

    // ----- new passwords -----

    public const string PasswordRule = "Use at least 8 characters, with a letter and a number.";

    public static bool StrongEnough(string password) =>
        password is { Length: >= 8 and <= 100 } && password.Any(char.IsLetter) && password.Any(char.IsDigit);

    // ----- wrong-password lockout, kept in the database because the server keeps nothing -----

    /// <summary>Five misses from one address, or twenty from anywhere, lock the account for 15 minutes.</summary>
    public static bool Locked(string email, string ip)
    {
        var row = Db.Rows("SELECT COUNT(*) AS Total, COALESCE(SUM(Ip = @ip), 0) AS Mine FROM login_fails " +
                          "WHERE Email = @e AND Created > UTC_TIMESTAMP() - INTERVAL 15 MINUTE", ("@e", email), ("@ip", ip))[0];
        return int.Parse(row["Mine"]) >= 5 || int.Parse(row["Total"]) >= 20;
    }

    public static void Failed(string email, string ip)
    {
        Db.Run("DELETE FROM login_fails WHERE Created < UTC_TIMESTAMP() - INTERVAL 1 DAY");
        Db.Run("INSERT INTO login_fails (Email, Ip, Created) VALUES (@e, @ip, UTC_TIMESTAMP())", ("@e", email), ("@ip", ip));
    }

    public static void Forgive(string email) => Db.Run("DELETE FROM login_fails WHERE Email = @e", ("@e", email));

    // ----- response headers -----

    public static Task Headers(HttpContext context, RequestDelegate next)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy =
                "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; " +
                "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers["Referrer-Policy"] = "same-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            if (context.Request.IsHttps) headers.StrictTransportSecurity = "max-age=31536000";
            // private pages must not stay in a shared computer's cache
            if (context.User.Identity?.IsAuthenticated == true) headers.CacheControl = "no-store";
            return Task.CompletedTask;
        });
        return next(context);
    }
}
