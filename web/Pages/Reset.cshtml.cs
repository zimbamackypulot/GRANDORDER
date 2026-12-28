using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class ResetModel : PageModel
{
    public string Token { get; private set; }
    public string Message { get; private set; }

    public void OnGet(string token) => Token = token;

    public IActionResult OnPost(string token, string code, string password, string confirm)
    {
        Token = token;
        if (!Security.StrongEnough(password)) Message = Security.PasswordRule;
        else if (password != confirm) Message = "Passwords do not match.";
        else if (Codes.Check(token, "reset", code) is not { } result) Message = "Wrong or expired code.";
        else
        {
            Db.Run("UPDATE users SET PasswordHash = @h WHERE Email = @e", ("@h", Passwords.Hash(password)), ("@e", result.Email));
            Security.Forgive(result.Email);
            return RedirectToPage("/Login", new { done = "reset" });
        }
        return Page();
    }
}
