using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class TicketModel : PageModel
{
    public Dictionary<string, string> Row { get; private set; }

    public IActionResult OnGet(string pnr)
    {
        // Only the owner can open a ticket.
        Row = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel, DATE_FORMAT(ReturnDate, '%Y-%m-%d') AS ReturnOn " +
                      "FROM reservation WHERE PNR = @p AND UserEmail = @e", ("@p", pnr), ("@e", User.Identity.Name)).FirstOrDefault();
        return Row == null ? NotFound() : Page();
    }
}
