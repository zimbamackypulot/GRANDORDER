using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class MyBookingsModel : PageModel
{
    public List<Dictionary<string, string>> Rows { get; private set; }

    public void OnGet() =>
        Rows = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel FROM reservation WHERE UserEmail = @e " +
                       "ORDER BY TravelDate DESC", ("@e", User.Identity.Name));

    public IActionResult OnPost(string pnr)
    {
        Db.Run("UPDATE reservation SET BookingStatus = 'Cancelled' WHERE PNR = @p AND UserEmail = @e AND TravelDate >= @today",
            ("@p", pnr), ("@e", User.Identity.Name), ("@today", Bookings.Today.ToString("yyyy-MM-dd")));
        return RedirectToPage();
    }
}
