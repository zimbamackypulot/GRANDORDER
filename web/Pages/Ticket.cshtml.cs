using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class TicketModel : PageModel
{
    public Dictionary<string, string> Row { get; private set; }

    public bool CanCheckIn { get; private set; }
    public bool CheckedIn => Row["CheckedIn"] != "";

    public IActionResult OnPost(string pnr)
    {
        var today = Bookings.Today;
        Db.Run("UPDATE reservation SET CheckedIn = UTC_TIMESTAMP() WHERE PNR = @p AND UserEmail = @e AND BookingStatus = 'Confirmed' " +
               "AND CheckedIn IS NULL AND TravelDate BETWEEN @from AND @to",
            ("@p", pnr), ("@e", User.Identity.Name), ("@from", today.ToString("yyyy-MM-dd")), ("@to", today.AddDays(2).ToString("yyyy-MM-dd")));
        return RedirectToPage(new { pnr });
    }

    public IActionResult OnGet(string pnr)
    {
        // Only the owner can open a ticket.
        Row = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel, DATE_FORMAT(ReturnDate, '%Y-%m-%d') AS ReturnOn " +
                      "FROM reservation WHERE PNR = @p AND UserEmail = @e", ("@p", pnr), ("@e", User.Identity.Name)).FirstOrDefault();
        if (Row == null) return NotFound();
        CanCheckIn = !CheckedIn && Row["BookingStatus"] == "Confirmed" &&
                     DateTime.Parse(Row["Travel"]) >= Bookings.Today && DateTime.Parse(Row["Travel"]) <= Bookings.Today.AddDays(2);
        return Page();
    }
}
