using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class ProfileModel : PageModel
{
    public string FullName { get; private set; }
    public string Contact { get; private set; }
    public string Message { get; private set; }

    public void OnGet(bool saved)
    {
        var user = Me();
        (FullName, Contact) = (user["FullName"], user["ContactNumber"]);
        if (saved) Message = "Profile saved.";
    }

    public async Task<IActionResult> OnPostAsync(string fullName, string contact, string newPassword, string current)
    {
        var user = Me();
        (FullName, Contact) = (fullName?.Trim() ?? "", contact?.Trim() ?? "");

        if (!Passwords.Verify(current ?? "", user["PasswordHash"])) Message = "The current password is wrong.";
        else if (FullName.Length is 0 or > 100 || Contact.Length is 0 or > 30) Message = "Fill in your name and contact number.";
        else if (!string.IsNullOrEmpty(newPassword) && newPassword.Length < 6) Message = "Use 6 or more characters.";
        if (Message != null) return Page();

        Db.Run("UPDATE users SET FullName = @n, ContactNumber = @c, PasswordHash = @p WHERE Email = @e",
            ("@n", FullName), ("@c", Contact), ("@e", User.Identity.Name),
            ("@p", string.IsNullOrEmpty(newPassword) ? user["PasswordHash"] : Passwords.Hash(newPassword)));

        // the contact number is also kept in the login cookie
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, User.Identity.Name),
            new Claim("contact", Contact),
            new Claim(ClaimTypes.Role, user["Role"]),
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToPage(new { saved = true });
    }

    private Dictionary<string, string> Me() =>
        Db.Rows("SELECT FullName, ContactNumber, PasswordHash, Role FROM users WHERE Email = @e", ("@e", User.Identity.Name)).First();
}
