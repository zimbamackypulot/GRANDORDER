using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages.Admin;

public class CustomersModel : PageModel
{
    public List<Dictionary<string, string>> Rows { get; private set; }

    public void OnGet() => Rows = Db.Rows(
        "SELECT u.FullName, u.Email, u.ContactNumber, COUNT(r.PNR) AS Bookings, " +
        "COALESCE(SUM(CASE WHEN r.BookingStatus <> 'Cancelled' THEN r.Fare END), 0) AS Total " +
        "FROM users u LEFT JOIN reservation r ON r.UserEmail = u.Email WHERE u.Role = 'USER' " +
        "GROUP BY u.UserID, u.FullName, u.Email, u.ContactNumber ORDER BY u.FullName");
}
