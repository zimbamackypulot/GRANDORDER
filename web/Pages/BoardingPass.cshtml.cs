using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class BoardingPassModel : PageModel
{
    public Dictionary<string, string> Row { get; private set; }

    public IActionResult OnGet(string pnr)
    {
        // Only the owner, only after checking in, and not once it is cancelled.
        Row = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel FROM reservation WHERE PNR = @p AND UserEmail = @e " +
                      "AND CheckedIn IS NOT NULL AND BookingStatus = 'Confirmed'", ("@p", pnr), ("@e", User.Identity.Name)).FirstOrDefault();
        return Row == null ? NotFound() : Page();
    }
}
