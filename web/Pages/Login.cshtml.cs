using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
        var user = Db.Rows("SELECT UserID, Email, ContactNumber, PasswordHash, Role FROM users WHERE Email = @e", ("@e", Email)).FirstOrDefault();
        if (user == null || !Passwords.Verify(password ?? "", user["PasswordHash"]))
        {
            Message = "Invalid email or password.";
            return Page();
        }

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, user["Email"]),
            new Claim("contact", user["ContactNumber"]),
            new Claim(ClaimTypes.Role, user["Role"]),
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

        // only ever return to a page on this site
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : user["Role"] == "ADMIN" ? "/Admin" : "/MyBookings");
    }
}
