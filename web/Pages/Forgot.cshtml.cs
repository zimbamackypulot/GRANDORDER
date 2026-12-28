using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class ForgotModel : PageModel
{
    public string Message { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string email)
    {
        email = email?.Trim().ToLowerInvariant();
        // Say the same thing whether or not the account exists.
        string token = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
        try
        {
            if (Db.Rows("SELECT 1 AS x FROM users WHERE Email = @e", ("@e", email)).Count > 0)
                token = await Codes.Send(email, "reset", "");
        }
        catch (InvalidOperationException ex)
        {
            Message = ex.Message;
            return Page();
        }
        return RedirectToPage("/Reset", new { token });
    }
}
