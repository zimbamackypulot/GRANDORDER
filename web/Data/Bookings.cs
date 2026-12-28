using System.Globalization;
using MySql.Data.MySqlClient;

namespace Web.Data;

public class Trip
{
    public string Class { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public string TripType { get; set; }
    public DateTime Date { get; set; }
    public DateTime? Return { get; set; }
    public int Passengers { get; set; }
}

public static class Bookings
{
    public static readonly string[] Classes = ["Economy", "Premium", "Business", "First"];

    public static DateTime Today => DateTime.UtcNow.AddHours(8).Date; // Philippine time

    public static string[] Seats(string travelClass)
    {
        static IEnumerable<string> Row(string letter, int count) => Enumerable.Range(1, count).Select(i => letter + i);
        return travelClass switch
        {
            "First" => [.. Row("A", 5), .. Row("B", 5), .. Row("C", 6)],
            "Business" => [.. Row("D", 5), .. Row("E", 5), .. Row("F", 11)],
            "Premium" => [.. Row("G", 5), .. Row("H", 5), .. Row("I", 8)],
            "Economy" => [.. Row("J", 5), .. Row("K", 5), .. Row("L", 8)],
            _ => []
        };
    }

    /// <summary>Returns what is wrong with a trip, or null and the fare per passenger.</summary>
    public static string Check(Trip trip, out decimal fare)
    {
        fare = 0;
        if (!Classes.Contains(trip.Class)) return "Choose a class.";
        if (trip.Passengers is < 1 or > 9) return "Choose 1 to 9 passengers.";
        if (trip.TripType is not ("One Way" or "Round Trip")) return "Choose a trip type.";
        if (trip.Date < Today) return "The travel date cannot be in the past.";
        if (trip.TripType == "Round Trip" && (trip.Return == null || trip.Return < trip.Date))
            return "Choose a return date on or after the travel date.";

        // The column name is safe: the class was checked against the list above.
        var row = Db.Rows($"SELECT {trip.Class}ClassFare AS Fare FROM sector WHERE Source = @f AND Destination = @t LIMIT 1",
            ("@f", trip.From), ("@t", trip.To)).FirstOrDefault();
        if (row == null) return "There is no flight for this route.";
        fare = decimal.Parse(row["Fare"], CultureInfo.CurrentCulture);
        return null;
    }

    public static HashSet<string> Taken(Trip trip, MySqlConnection conn = null)
    {
        using var own = conn == null ? Db.Open() : null;
        using var reader = Db.Command(conn ?? own,
            "SELECT Seat FROM reservation WHERE `From` = @f AND `To` = @t AND TravelDate = @d AND BookingStatus <> 'Cancelled'",
            ("@f", trip.From), ("@t", trip.To), ("@d", trip.Date.ToString("yyyy-MM-dd"))).ExecuteReader();
        var taken = new HashSet<string>();
        while (reader.Read())
            taken.UnionWith((reader["Seat"].ToString() ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries));
        return taken;
    }

    /// <summary>Saves the booking; returns the PNR, or null when a seat was just taken.</summary>
    public static string Save(Trip trip, decimal total, string firstName, string lastName, string gender, string meal,
                              string message, string promo, string[] seats, string email, string contact)
    {
        using var conn = Db.Open();
        // One booking at a time, so two people cannot take the same seat or PNR.
        if (Convert.ToInt32(Db.Command(conn, "SELECT GET_LOCK('booking', 10)").ExecuteScalar()) != 1)
            throw new InvalidOperationException("The system is busy. Please try again.");
        try
        {
            if (Taken(trip, conn).Overlaps(seats)) return null;

            int next = Convert.ToInt32(Db.Command(conn,
                "SELECT COALESCE(MAX(CAST(SUBSTRING(PNR, 2) AS UNSIGNED)), 0) + 1 FROM reservation").ExecuteScalar());
            string pnr = "P" + next.ToString("D4");

            Db.Command(conn,
                "INSERT INTO reservation (PNR, FirstName, LastName, Gender, `From`, `To`, TravelDate, ReturnDate, Class, Fare, Promo, " +
                "Message, MealPreference, Passenger, Seat, TripType, Contact, BookingStatus, UserEmail) VALUES (@pnr, @first, @last, " +
                "@gender, @from, @to, @date, @return, @class, @fare, @promo, @message, @meal, @count, @seat, @type, @contact, 'Pending', @email)",
                ("@pnr", pnr), ("@first", firstName), ("@last", lastName), ("@gender", gender), ("@from", trip.From), ("@to", trip.To),
                ("@date", trip.Date.ToString("yyyy-MM-dd")),
                ("@return", trip.TripType == "Round Trip" ? trip.Return?.ToString("yyyy-MM-dd") : null),
                ("@class", trip.Class), ("@fare", total), ("@promo", promo), ("@message", message), ("@meal", meal),
                ("@count", trip.Passengers), ("@seat", string.Join(",", seats)), ("@type", trip.TripType),
                ("@contact", contact), ("@email", email)).ExecuteNonQuery();
            return pnr;
        }
        finally
        {
            Db.Command(conn, "SELECT RELEASE_LOCK('booking')").ExecuteScalar();
        }
    }
}
