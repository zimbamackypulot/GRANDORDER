using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages.Admin;

public class ReservationsModel : PageModel
{
    public static readonly string[] Statuses = ["Pending", "Confirmed", "Cancelled"];

    public List<Dictionary<string, string>> Rows { get; private set; }
    public string Q { get; private set; }
    public string Status { get; private set; }
    public string Date { get; private set; }
    public string Message { get; private set; }

    public void OnGet(string q, string status, string date) => Load(q, status, date);

    public async Task<IActionResult> OnPost(string pnr, string newStatus, string q, string status, string date)
    {
        if (!Statuses.Contains(newStatus)) return BadRequest();

        var row = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel FROM reservation WHERE PNR = @p", ("@p", pnr)).FirstOrDefault();
        if (row == null) return NotFound();

        // Bringing back a cancelled booking must not put two people in one seat.
        if (row["BookingStatus"] == "Cancelled" && newStatus != "Cancelled")
        {
            var taken = Bookings.Taken(new Trip { From = row["From"], To = row["To"], Date = DateTime.Parse(row["Travel"]) });
            if (taken.Overlaps(row["Seat"].Split(',', StringSplitOptions.RemoveEmptyEntries)))
            {
                Load(q, status, date);
                Message = $"Cannot restore {pnr}: its seat was booked by someone else.";
                return Page();
            }
        }

        Db.Run("UPDATE reservation SET BookingStatus = @s WHERE PNR = @p", ("@s", newStatus), ("@p", pnr));
        if (newStatus != row["BookingStatus"] && newStatus != "Pending")
            await Codes.Notify(row["UserEmail"], $"Booking {pnr} is {newStatus} - Grand Order Airline",
                $"Your booking {pnr} ({row["From"]} to {row["To"]}, {row["Travel"]}) is now {newStatus}." +
                (newStatus == "Confirmed" ? $"\n\nOnline check-in opens 2 days before your flight: {Request.Scheme}://{Request.Host}/Ticket?pnr={pnr}" : ""));
        return RedirectToPage(new { q, status, date });
    }

    public IActionResult OnGetCsv()
    {
        var rows = Db.Rows("SELECT PNR, FirstName, LastName, Contact, `From`, `To`, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel, " +
                           "Class, Passenger, Seat, Fare, Promo, BookingStatus, UserEmail FROM reservation ORDER BY reservation.TravelDate");
        string[] columns = ["PNR", "FirstName", "LastName", "Contact", "From", "To", "Travel", "Class", "Passenger", "Seat", "Fare", "Promo", "BookingStatus", "UserEmail"];

        static string Cell(string value)
        {
            // Stop spreadsheet programs from running typed text as a formula.
            if (value.Length > 0 && "=+-@\t\r".Contains(value[0])) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        var csv = new StringBuilder();
        csv.AppendLine(string.Join(",", columns.Select(Cell)));
        foreach (var r in rows) csv.AppendLine(string.Join(",", columns.Select(c => Cell(r[c]))));
        byte[] bytes = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return File(bytes, "text/csv", $"reservations-{Bookings.Today:yyyy-MM-dd}.csv");
    }

    private void Load(string q, string status, string date)
    {
        (Q, Status, Date) = (q?.Trim(), status, date);
        var where = new List<string>();
        var args = new List<(string, object)>();
        if (!string.IsNullOrEmpty(Q))
        {
            where.Add("(PNR LIKE @q OR FirstName LIKE @q OR LastName LIKE @q OR UserEmail LIKE @q)");
            args.Add(("@q", "%" + Q + "%"));
        }
        if (Statuses.Contains(Status)) { where.Add("BookingStatus = @s"); args.Add(("@s", Status)); }
        if (DateTime.TryParse(Date, out var day)) { where.Add("TravelDate = @d"); args.Add(("@d", day.ToString("yyyy-MM-dd"))); }

        Rows = Db.Rows("SELECT *, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS Travel FROM reservation" +
                       (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
                       " ORDER BY reservation.TravelDate DESC, PNR DESC LIMIT 500", [.. args]);
    }
}
