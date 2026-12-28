using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class VerifyModel : PageModel
{
    public string Token { get; private set; }
    public string Message { get; private set; }

    public void OnGet(string token) => Token = token;

    public IActionResult OnPost(string token, string code)
    {
        Token = token;
        if (Codes.Check(token, "signup", code) is not { } result)
        {
            Message = "Wrong or expired code. After five tries, start again.";
            return Page();
        }

        var user = JsonSerializer.Deserialize<Pending>(result.Payload);
        Db.Run("INSERT IGNORE INTO users (FullName, Gender, CountryCode, ContactNumber, PasswordHash, Email, Role) " +
               "VALUES (@n, @g, '+63', @c, @h, @e, 'USER')",
            ("@n", user.FullName), ("@g", user.Gender), ("@c", user.Contact), ("@h", user.PasswordHash), ("@e", result.Email));
        return RedirectToPage("/Login", new { done = "registered" });
    }
}
