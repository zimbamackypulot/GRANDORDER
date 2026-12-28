using Microsoft.AspNetCore.Authentication;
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
        else if (!string.IsNullOrEmpty(newPassword) && !Security.StrongEnough(newPassword)) Message = Security.PasswordRule;
        if (Message != null) return Page();

        string hash = string.IsNullOrEmpty(newPassword) ? user["PasswordHash"] : Passwords.Hash(newPassword);
        Db.Run("UPDATE users SET FullName = @n, ContactNumber = @c, PasswordHash = @p WHERE Email = @e",
            ("@n", FullName), ("@c", Contact), ("@e", User.Identity.Name), ("@p", hash));

        // renew this login; any other login of the same account ends if the password changed
        await HttpContext.SignInAsync(Security.Principal(User.Identity.Name, Contact, user["Role"], hash));
        return RedirectToPage(new { saved = true });
    }

    private Dictionary<string, string> Me() =>
        Db.Rows("SELECT FullName, ContactNumber, PasswordHash, Role FROM users WHERE Email = @e", ("@e", User.Identity.Name)).First();
}
