using System.Data;
using MySql.Data.MySqlClient;

namespace Airline
{
    /// <summary>The signed-in customer's bookings: view the ticket or cancel.</summary>
    internal class MyBookings : Form
    {
        private readonly DataGridView grid = new() { Name = "dgvBookings" };
        private readonly string email = User.GetUserEmail() ?? "";
        private readonly string contact = User.GetUserContact() ?? "";

        // Older bookings have no owner saved, so those are matched by contact number.
        private const string Mine = "(UserEmail = @email OR (UserEmail IS NULL AND Contact = @contact AND @contact <> ''))";

        public MyBookings()
        {
            Name = "MyBookings";
            Text = "Grand Order Airline - My Bookings";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Back;
            Font = Theme.Font();

            var ui = new Modern.Builder(new Dictionary<string, Control>());
            ui.Header(this, "My Bookings", "Select a booking to view its ticket or cancel it");
            var card = ui.Card(this, 24, 96, 1052, 440);
            Theme.Style(grid);
            ui.Put(card, grid, 16, 16, 1020, 408);

            Add(ui, "btnViewTicket", "View Ticket", Theme.Kind.Primary, 24, ViewTicket);
            Add(ui, "btnCancelBooking", "Cancel Booking", Theme.Kind.Danger, 208, Cancel);
            Add(ui, "btnRefresh", "Refresh", Theme.Kind.Secondary, 392, LoadBookings);
            Add(ui, "btnCloseBookings", "Close", Theme.Kind.Secondary, 900, Close);

            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ViewTicket(); };
            Load += (s, e) =>
            {
                Responsive.Attach(this);
                LoadBookings();
            };
        }

        private void Add(Modern.Builder ui, string name, string text, Theme.Kind kind, int x, Action click)
        {
            var button = new Button { Name = name, Text = text };
            Theme.Style(button, kind);
            button.Click += (s, e) => click();
            ui.Put(this, button, x, 554, 172, 44);
        }

        private string? Selected => grid.CurrentRow?.Cells["PNR"].Value?.ToString();

        private MySqlCommand Command(MySqlConnection conn, string sql)
        {
            var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@contact", contact);
            return cmd;
        }

        private void LoadBookings()
        {
            try
            {
                using var conn = new MySqlConnection(Db.ConnectionString);
                using var cmd = Command(conn,
                    "SELECT PNR, `From`, `To`, DATE_FORMAT(TravelDate, '%Y-%m-%d') AS TravelDate, Class, Seat, Fare, BookingStatus AS Status " +
                    $"FROM reservation WHERE {Mine} ORDER BY reservation.TravelDate DESC");
                var table = new DataTable();
                new MySqlDataAdapter(cmd).Fill(table);
                grid.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message);
            }
        }

        private void ViewTicket()
        {
            if (Selected is not { } pnr) { MessageBox.Show("Select a booking first."); return; }
            new TicketPrint(pnr).ShowDialog(this);
        }

        private void Cancel()
        {
            if (Selected is not { } pnr) { MessageBox.Show("Select a booking first."); return; }
            if (MessageBox.Show($"Cancel booking {pnr}? This cannot be undone.", "Cancel Booking",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var conn = new MySqlConnection(Db.ConnectionString);
                conn.Open();
                using var cmd = Command(conn,
                    "UPDATE reservation SET BookingStatus = 'Cancelled' " +
                    $"WHERE PNR = @pnr AND BookingStatus <> 'Cancelled' AND TravelDate >= CURDATE() AND {Mine}");
                cmd.Parameters.AddWithValue("@pnr", pnr);
                MessageBox.Show(cmd.ExecuteNonQuery() > 0
                    ? "Booking cancelled. Its seats are free again."
                    : "This booking is already cancelled or the flight date has passed.");
                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling: " + ex.Message);
            }
        }
    }
}
