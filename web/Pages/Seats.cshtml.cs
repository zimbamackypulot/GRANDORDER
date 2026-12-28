using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web.Data;

namespace Web.Pages;

public class SeatsModel : PageModel
{
    // The trip travels in the address, and is checked again before saving.
    [BindProperty(SupportsGet = true)] public Trip Trip { get; set; }
    public decimal Fare { get; private set; }
    public string Message { get; private set; }
    public HashSet<string> Taken { get; private set; } = [];
    public List<Dictionary<string, string>> Promos { get; private set; } = [];

    public void OnGet() => Load();

    private void Load()
    {
        Message = Bookings.Check(Trip, out decimal fare);
        Fare = fare;
        if (Fare == 0) return;
        Taken = Bookings.Taken(Trip);
        Promos = Db.Rows("SELECT promo_name, discount FROM promos ORDER BY promo_name");
    }

    public async Task<IActionResult> OnPost(string[] seats, string firstName, string lastName, string gender, string meal, string message, string promo)
    {
        Load();
        if (Fare == 0) return Page();

        seats = seats.Distinct().ToArray();
        if (seats.Length != Trip.Passengers || !seats.All(Bookings.Seats(Trip.Class).Contains))
            Message = $"Please choose exactly {Trip.Passengers} seat(s).";
        else if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            Message = "Please enter the passenger's name.";
        if (Message != null) return Page();

        // The price is worked out here, never taken from the browser.
        decimal total = Fare * Trip.Passengers;
        var chosen = Promos.FirstOrDefault(p => p["promo_name"] == promo);
        if (chosen != null) total -= total * int.Parse(chosen["discount"]) / 100m;

        string pnr = Bookings.Save(Trip, total, firstName.Trim(), lastName.Trim(), gender, meal, message ?? "",
            chosen?["promo_name"] ?? "", seats, User.Identity.Name, User.FindFirst("contact")?.Value ?? "");
        if (pnr == null)
        {
            Message = "One of your seats was just taken. Please choose again.";
            Taken = Bookings.Taken(Trip);
            return Page();
        }
        await Codes.Notify(User.Identity.Name, $"Your e-ticket {pnr} - Grand Order Airline",
            $"Booking received.\n\nPNR: {pnr}\nPassenger: {firstName.Trim()} {lastName.Trim()}\nRoute: {Trip.From} to {Trip.To}\n" +
            $"Date: {Trip.Date:yyyy-MM-dd}\nClass: {Trip.Class}\nSeats: {string.Join(", ", seats)}\nTotal: PHP {total:N2}\n" +
            $"Status: Pending\n\nView your ticket: {Request.Scheme}://{Request.Host}/Ticket?pnr={pnr}");
        return RedirectToPage("/Ticket", new { pnr });
    }
}
