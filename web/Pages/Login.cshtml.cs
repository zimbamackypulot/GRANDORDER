using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class LoginModel : PageModel
{
    public string Message { get; private set; }
    public string Email { get; private set; }

    public void OnGet(string done) => Message = done switch
    {
        "registered" => "Account created. You can log in now.",
        "reset" => "Password changed. You can log in now.",
        _ => null
    };

    public async Task<IActionResult> OnPostAsync(string email, string password, string returnUrl)
    {
        Email = email?.Trim();
        Email = Email?.ToLowerInvariant() ?? "";
        string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (Security.Locked(Email, ip))
        {
            Message = "Too many wrong passwords. Try again in 15 minutes, or use Forgot password.";
            return Page();
        }

        var user = Db.Rows("SELECT Email, ContactNumber, PasswordHash, Role FROM users WHERE Email = @e", ("@e", Email)).FirstOrDefault();
        // Hash even when there is no such account, so the answer takes about as long either way.
        if (user == null) Passwords.Hash(password ?? "");
        if (user == null || !Passwords.Verify(password ?? "", user["PasswordHash"]))
        {
            Security.Failed(Email, ip);
            Message = "Invalid email or password.";
            return Page();
        }

        Security.Forgive(Email);
        await HttpContext.SignInAsync(Security.Principal(user["Email"], user["ContactNumber"], user["Role"], user["PasswordHash"]));

        // only ever return to a page on this site
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : user["Role"] == "ADMIN" ? "/Admin" : "/MyBookings");
    }
}
