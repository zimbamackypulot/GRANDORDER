using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages.Admin;

public class ReportsModel : PageModel
{
    public (string Heading, List<Dictionary<string, string>> Rows)[] Charts { get; private set; }

    public void OnGet()
    {
        // The grouping text is fixed here, never taken from the request.
        static List<Dictionary<string, string>> By(string columns) => Db.Rows(
            $"SELECT {columns}, SUM(Fare) AS Total, COUNT(*) AS Bookings FROM reservation " +
            "WHERE BookingStatus <> 'Cancelled' GROUP BY Name ORDER BY Total DESC LIMIT 12");

        Charts =
        [
            ("By route", By("CONCAT(`From`, ' - ', `To`) AS Name")),
            ("By class", By("Class AS Name")),
            ("By month of travel", By("DATE_FORMAT(TravelDate, '%Y-%m') AS Name")),
        ];
    }
}
