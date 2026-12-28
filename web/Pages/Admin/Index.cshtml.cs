using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages.Admin;

public class IndexModel : PageModel
{
    public (string Caption, string Value)[] Stats { get; private set; }

    public void OnGet()
    {
        static string One(string sql) => Db.Rows(sql).FirstOrDefault()?.Values.First() ?? "-";
        Stats =
        [
            ("Total bookings", One("SELECT COUNT(*) FROM reservation")),
            ("Pending", One("SELECT COUNT(*) FROM reservation WHERE BookingStatus = 'Pending'")),
            ("Confirmed", One("SELECT COUNT(*) FROM reservation WHERE BookingStatus = 'Confirmed'")),
            ("Booking value (PHP)", One("SELECT FORMAT(COALESCE(SUM(Fare), 0), 0) FROM reservation WHERE BookingStatus <> 'Cancelled'")),
            ("Top route", One("SELECT CONCAT(`From`, ' → ', `To`) FROM reservation WHERE BookingStatus <> 'Cancelled' " +
                              "GROUP BY `From`, `To` ORDER BY COUNT(*) DESC LIMIT 1")),
            ("Customers", One("SELECT COUNT(*) FROM users WHERE Role = 'USER'")),
        ];
    }
}
