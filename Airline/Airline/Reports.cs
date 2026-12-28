using System.Text;
using MySql.Data.MySqlClient;

namespace Airline
{
    /// <summary>Numbers for the admin dashboard and the spreadsheet export.</summary>
    internal static class Reports
    {
        public static (string Caption, string Value)[] Summary()
        {
            try
            {
                using var conn = new MySqlConnection(Db.ConnectionString);
                conn.Open();
                string One(string sql) => new MySqlCommand(sql, conn).ExecuteScalar()?.ToString() ?? "-";
                return
                [
                    ("TOTAL BOOKINGS", One("SELECT COUNT(*) FROM reservation")),
                    ("PENDING", One("SELECT COUNT(*) FROM reservation WHERE BookingStatus = 'Pending'")),
                    ("CONFIRMED", One("SELECT COUNT(*) FROM reservation WHERE BookingStatus = 'Confirmed'")),
                    ("BOOKING VALUE (PHP)", One("SELECT FORMAT(COALESCE(SUM(Fare), 0), 0) FROM reservation WHERE BookingStatus <> 'Cancelled'")),
                    ("TOP ROUTE", One("SELECT CONCAT(`From`, ' → ', `To`) FROM reservation WHERE BookingStatus <> 'Cancelled' " +
                                      "GROUP BY `From`, `To` ORDER BY COUNT(*) DESC LIMIT 1")),
                ];
            }
            catch (MySqlException)
            {
                return [("BOOKINGS", "unavailable")];
            }
        }

        public static void Export()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel / CSV file (*.csv)|*.csv",
                FileName = $"reservations-{DateTime.Today:yyyy-MM-dd}.csv"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                int rows = Write(dialog.FileName);
                MessageBox.Show($"Saved {rows} reservation(s) to\n{dialog.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message);
            }
        }

        public static int Write(string path)
        {
            using var conn = new MySqlConnection(Db.ConnectionString);
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT PNR, FirstName, LastName, Contact, `From`, `To`, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS TravelDate, " +
                "Class, Passenger, Seat, Fare, Promo, BookingStatus FROM reservation ORDER BY reservation.TravelDate", conn);
            using var reader = cmd.ExecuteReader();

            var csv = new StringBuilder();
            csv.AppendLine(string.Join(",", Enumerable.Range(0, reader.FieldCount).Select(i => Cell(reader.GetName(i)))));
            int count = 0;
            while (reader.Read())
            {
                csv.AppendLine(string.Join(",", Enumerable.Range(0, reader.FieldCount).Select(i => Cell(reader.GetValue(i).ToString()!))));
                count++;
            }
            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(true));
            return count;
        }

        private static string Cell(string value)
        {
            // Stop spreadsheet programs from running typed text as a formula.
            if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
