using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Airline
{
    public partial class dgvReservationMonitoring : Form
    {
        private string selectedPNR = ""; // store selected record’s ID
        string connectionString = Db.ConnectionString;
        private List<string> domesticDestinations = new List<string>
        {
            "Manila", "Cebu","Baguio", "Davao", "Maconacon", "El Nido", "Batanes",
            "Siargao", "Boracay", "San Vicente", "Clark", "Bohol", "Laoag", "Tuguegarao",
            "Puerto Princesa", "Kalibo", "Roxas", "Legazpi", "Butuan", "Tagaytay"
        };
        public dgvReservationMonitoring()
        {
            InitializeComponent();
            dgvMonitoring.ReadOnly = true;
            dgvMonitoring.AllowUserToAddRows = false;
            dgvMonitoring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            cmbStatusUpdate.Enabled = true;
            btnUpdate.Enabled = true;
            selectedPNR = "";

            this.Load += ReservationMonitoring_Load; // ← Needed if not done in Designerd);
            var timer = new System.Windows.Forms.Timer { Interval = 10_000 };
            timer.Tick += (s, e) => AutoRefresh(timer);
            timer.Start();
            Disposed += (s, e) => timer.Dispose();
            Modern.Apply(this);
        }

        private bool filtered;

        private void AutoRefresh(System.Windows.Forms.Timer timer)
        {
            if (!Visible || filtered) return;
            string keep = selectedPNR;
            int top = dgvMonitoring.FirstDisplayedScrollingRowIndex;
            if (!LoadReservationData()) { timer.Stop(); return; }

            // keep the chosen row and scroll position
            foreach (DataGridViewRow row in dgvMonitoring.Rows)
            {
                if (row.Cells["PNR"].Value?.ToString() == keep) dgvMonitoring.CurrentCell = row.Cells["PNR"];
            }
            if (top >= 0 && top < dgvMonitoring.Rows.Count) dgvMonitoring.FirstDisplayedScrollingRowIndex = top;
        }

        private bool LoadReservationData()
        {
            filtered = false;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT PNR, FirstName, LastName, Contact, Class, TripType,
                               `From`, `To`, TravelDate, ReturnDate, Fare, Message, MealPreference,
                               Passenger, Seat, Promo, BookingStatus
                        FROM reservation;";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvMonitoring.AutoGenerateColumns = true; // Let it generate based on query result
                    dgvMonitoring.DataSource = dt;
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data:\n" + ex.Message);
                    return false;
                }
            }
        }

        private void LoadOriginOptions()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT DISTINCT `From` FROM reservation WHERE `From` IS NOT NULL";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbOrigin.Items.Clear();
                        while (reader.Read())
                        {
                            cmbOrigin.Items.Add(reader["From"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading origins: " + ex.Message);
                }
            }
        }



        private void dgvMonitoring_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReservationData();
        }

        private void ReservationMonitoring_Load(object sender, EventArgs e)
        {

            // Filter by date only when the box is ticked.
            dtFlightDate.ShowCheckBox = true;
            dtFlightDate.Checked = false;

            cmbTripType.Items.Clear();
            cmbTripType.Items.AddRange(new string[] { "One Way", "Round Trip" });

            cmbPreferredClass.Items.Clear();
            cmbPreferredClass.Items.AddRange(new string[] { "Economy", "Premium", "Business", "First" });

            cmbStatusUpdate.Items.Clear();
            cmbStatusUpdate.Items.AddRange(new string[] { "Pending", "Confirmed", "Cancelled" });

            cmbFilterStatus.Items.Clear(); // ← Add this
            cmbFilterStatus.Items.AddRange(new string[] { "Pending", "Confirmed", "Cancelled" });

            // 🛠 Populate origin and destination combo boxes
            cmbOrigin.Items.Clear();
            cmbDestination.Items.Clear();

            foreach (string destination in domesticDestinations)
            {
                cmbOrigin.Items.Add(destination);
                cmbDestination.Items.Add(destination);
            }

            // Reset selections
            cmbOrigin.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;


            LoadReservationData();

        }

        private void dgvMonitoring_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMonitoring.Rows[e.RowIndex];
                selectedPNR = row.Cells["PNR"].Value.ToString();

                string currentStatus = row.Cells["BookingStatus"].Value.ToString();
                cmbStatusUpdate.SelectedItem = currentStatus;
          
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }






        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbOrigin_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedOrigin = cmbOrigin.SelectedItem?.ToString();

            string? keep = cmbDestination.SelectedItem?.ToString();
            cmbDestination.SelectedIndexChanged -= cmbDestination_SelectedIndexChanged;
            cmbDestination.Items.Clear();

            foreach (string location in domesticDestinations)
            {
                if (location != selectedOrigin)
                    cmbDestination.Items.Add(location);
            }

            cmbDestination.SelectedIndex = keep == null ? -1 : cmbDestination.Items.IndexOf(keep);
            cmbDestination.SelectedIndexChanged += cmbDestination_SelectedIndexChanged;
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDestination = cmbDestination.SelectedItem?.ToString();

            string? keep = cmbOrigin.SelectedItem?.ToString();
            cmbOrigin.SelectedIndexChanged -= cmbOrigin_SelectedIndexChanged;
            cmbOrigin.Items.Clear();

            foreach (string location in domesticDestinations)
            {
                if (location != selectedDestination)
                    cmbOrigin.Items.Add(location);
            }

            cmbOrigin.SelectedIndex = keep == null ? -1 : cmbOrigin.Items.IndexOf(keep);
            cmbOrigin.SelectedIndexChanged += cmbOrigin_SelectedIndexChanged;
        }

        private void cmbTravelType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPNR))
            {
                MessageBox.Show("Please select a reservation row first.");
                return;
            }

            string? newStatus = cmbStatusUpdate.SelectedItem?.ToString();
            if (newStatus == null)
            {
                MessageBox.Show("Please choose a status first.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE reservation SET BookingStatus = @status WHERE PNR = @pnr";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@pnr", selectedPNR);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking status updated successfully!");
                            LoadReservationData(); // Refresh grid
                        }
                        else
                        {
                            MessageBox.Show("Update failed. Please check the PNR.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating status: " + ex.Message);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbTripType.SelectedIndex = -1;
            cmbPreferredClass.SelectedIndex = -1;
            cmbOrigin.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;

            cmbFilterStatus.SelectedIndex = -1;
            dtFlightDate.Checked = false;

            LoadReservationData(); // Reload unfiltered data
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string tripType = cmbTripType.SelectedItem?.ToString() ?? string.Empty;
            string preferredClass = cmbPreferredClass.SelectedItem?.ToString() ?? string.Empty;
            string flightDate = dtFlightDate.Checked ? dtFlightDate.Value.ToString("yyyy-MM-dd") : string.Empty;
            string bookingStatus = cmbFilterStatus.SelectedItem?.ToString() ?? string.Empty;
            string nameKeyword = txtSearch.Text.Trim();
            string origin = cmbOrigin.Text.Trim();
            string destination = cmbDestination.Text.Trim();

            List<string> conditions = new List<string>();
            List<MySqlParameter> parameters = new List<MySqlParameter>();

            if (!string.IsNullOrEmpty(keyword))
            {
                string keywordCondition = @"
            (PNR LIKE @kw OR FirstName LIKE @kw OR LastName LIKE @kw OR Contact LIKE @kw)";
                conditions.Add(keywordCondition);
                parameters.Add(new MySqlParameter("@kw", "%" + keyword + "%"));
            }

            if (!string.IsNullOrEmpty(tripType))
            {
                conditions.Add("TripType = @tripType");
                parameters.Add(new MySqlParameter("@tripType", tripType));
            }

            if (!string.IsNullOrEmpty(preferredClass))
            {
                conditions.Add("Class = @preferredClass");
                parameters.Add(new MySqlParameter("@preferredClass", preferredClass));
            }

            if (!string.IsNullOrEmpty(flightDate))
            {
                conditions.Add("TravelDate = @flightDate");
                parameters.Add(new MySqlParameter("@flightDate", flightDate));
            }

            if (!string.IsNullOrEmpty(bookingStatus))
            {
                conditions.Add("BookingStatus = @bookingStatus");
                parameters.Add(new MySqlParameter("@bookingStatus", bookingStatus));
            }

            if (!string.IsNullOrEmpty(origin))
            {
                conditions.Add("`From` = @origin");
                parameters.Add(new MySqlParameter("@origin", origin));
            }

            if (!string.IsNullOrEmpty(destination))
            {
                conditions.Add("`To` = @destination");
                parameters.Add(new MySqlParameter("@destination", destination));
            }

            string query = @"
        SELECT 
            PNR, FirstName, LastName, Contact, Class, TripType,
            `From`, `To`, TravelDate, ReturnDate, Fare, Message,
            MealPreference, Passenger, Seat, Promo, BookingStatus
        FROM reservation";

            if (conditions.Count > 0)
            {
                query += " WHERE " + string.Join(" AND ", conditions);
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        filtered = true;
                        dgvMonitoring.DataSource = dt;

                        MessageBox.Show("Results: " + dt.Rows.Count);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error applying search/filters:\n" + ex.Message);
                }
            }
        }

        private void cmbStatusUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
