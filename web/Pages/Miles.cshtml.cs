using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class MilesModel : PageModel
{
    /// <summary>Null when nobody is logged in.</summary>
    public string Miles { get; private set; }

    public void OnGet()
    {
        if (User.Identity?.IsAuthenticated != true) return;
        Miles = Db.Rows("SELECT CAST(COALESCE(FLOOR(SUM(Fare) / 100), 0) AS CHAR) AS Miles FROM reservation " +
                        "WHERE UserEmail = @e AND BookingStatus = 'Confirmed'", ("@e", User.Identity.Name))[0]["Miles"];
    }
}
