using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public record Pending(string FullName, string Gender, string Contact, string PasswordHash);

public class RegisterModel : PageModel
{
    public string Message { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string Contact { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string fullName, string gender, string email, string contact, string password, string confirm)
    {
        (FullName, Email, Contact) = (fullName?.Trim(), email?.Trim().ToLowerInvariant(), contact?.Trim());

        if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Contact))
            Message = "Please fill all fields.";
        else if (!Regex.IsMatch(Email ?? "", @"^(?=[^@]{6,30}@)[a-z0-9]+(\.[a-z0-9]+)*@gmail\.com$"))
            Message = "Please use a real Gmail address.";
        else if ((password?.Length ?? 0) < 6)
            Message = "The password needs at least 6 characters.";
        else if (password != confirm)
            Message = "Passwords do not match.";
        else if (Db.Rows("SELECT 1 AS x FROM users WHERE Email = @e", ("@e", Email)).Count > 0)
            Message = "That email already has an account. Log in or use Forgot password.";

        if (Message != null) return Page();

        try
        {
            var pending = new Pending(FullName, gender == "Female" ? "Female" : "Male", Contact, Passwords.Hash(password));
            string token = await Codes.Send(Email, "signup", JsonSerializer.Serialize(pending));
            return RedirectToPage("/Verify", new { token });
        }
        catch (InvalidOperationException ex)
        {
            Message = ex.Message;
            return Page();
        }
    }
}
