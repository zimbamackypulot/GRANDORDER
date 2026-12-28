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
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static Airline.ManagePromos_Form;
using static Airline.Passenger;


namespace Airline
{
    public partial class Reserve : Form
    {
        string connectionString = Db.ConnectionString;
        private Passenger.PassengerInfo lastPassengerInfo = new Passenger.PassengerInfo { TotalAdults = 1 };
        private string selectedClass = "";
        private Dictionary<string, Reservation> reservations = new Dictionary<string, Reservation>();
        private int pnrCounter = 1;
        private Reservation currentReservation;
        private string currentPNR;
        private List<string> domesticLocations = new List<string> 
        {
           "Manila", "Cebu","Baguio", "Davao", "Maconacon", "El Nido", "Batanes",
            "Siargao", "Boracay", "San Vicente", "Clark", "Bohol", "Laoag", "Tuguegarao",
            "Puerto Princesa", "Kalibo", "Roxas", "Legazpi", "Butuan", "Tagaytay"
        };
        private bool seatSelected = false;
        private CheckSeat checkSeatForm;
        private string selectedSeatsString = "";
        private List<string> selectedSeats = new List<string>();
        private string userEmail;
        private string userContact;
        decimal originalFare = 0;




        public Reserve(string email, string contact)
        {
            InitializeComponent();
            Load += Reserve_Load;
            GeneratePNR();
            LoadFareFromDatabase();
            userEmail = email; // Store the email and contact
            userContact = contact;




            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            Modern.Apply(this);
        }

        private string GeneratePNR()
        {
            int newPNRNumber = 1;

            try
            {
                using (MySqlConnection con = new MySqlConnection(this.connectionString))
                {
                    con.Open();
                    string query = "SELECT MAX(CAST(SUBSTRING(PNR, 2) AS UNSIGNED)) FROM reservation";
                    MySqlCommand cmd = new MySqlCommand(query, con);

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        newPNRNumber = Convert.ToInt32(result) + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PNR: " + ex.Message);
            }

            return "P" + newPNRNumber.ToString("D4");
        }

        private void SetClassSelection(Button selectedButton, string className)
        {
            foreach (Button btn in new Button[] { btneconomy, btnPremium, btnBusiness, btnFirst })
            {
                btn.Enabled = true;
                Theme.Choose(btn, false);
            }

            // miss na kita, kaso umuwi ka na
            Theme.Choose(selectedButton, true);

            if (selectedClass != className) ClearSeats(); // seats belong to one class
            selectedClass = className;

            LoadFareFromDatabase();
        }







        private void LoadFareFromDatabase()
        {
            string from = cmbFrom.Text.Trim();
            string to = cmbTo.Text.Trim();

            originalFare = 0;
            txtFare.Clear();

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to) || string.IsNullOrEmpty(selectedClass))
                return;

            try
            {
                using (MySqlConnection con = new MySqlConnection(this.connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM Sector WHERE Source = @from AND Destination = @to";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@from", from);
                    cmd.Parameters.AddWithValue("@to", to);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string fareColumn = selectedClass + "ClassFare";
                            string fare = reader[fareColumn]?.ToString();

                            if (!string.IsNullOrEmpty(fare) && decimal.TryParse(fare, out decimal fetchedFareFromDB))
                            {
                                originalFare = fetchedFareFromDB; // ✅ Store original base fare
                                UpdateFare();
                            }
                            else
                            {
                                txtFare.Text = "Fare not available";
                            }
                        }
                        else
                        {
                            txtFare.Text = "Fare not available";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching fare: " + ex.Message);
            }
        }

        private int PassengerCount =>
            lastPassengerInfo.TotalAdults + lastPassengerInfo.TotalChildren + lastPassengerInfo.TotalInfants;

        // Total = base fare x passengers, minus the selected promo.
        private void UpdateFare()
        {
            if (originalFare <= 0) return;

            decimal total = originalFare * PassengerCount;
            if (cmbPromos.SelectedIndex >= 0 && cmbPromos.SelectedItem is DataRowView promo)
                total -= total * Convert.ToDecimal(promo["discount"]) / 100;

            txtFare.Text = total.ToString("0.00");
        }

        private void ClearSeats()
        {
            selectedSeats = new List<string>();
            seatSelected = false;
        }

        // Seats already taken on the same route and date.
        private List<string> GetBookedSeats()
        {
            var booked = new List<string>();
            using var conn = new MySqlConnection(connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT Seat FROM reservation WHERE `From` = @from AND `To` = @to AND TravelDate = @date AND BookingStatus <> 'Cancelled'", conn);
            cmd.Parameters.AddWithValue("@from", cmbFrom.Text);
            cmd.Parameters.AddWithValue("@to", cmbTo.Text);
            cmd.Parameters.AddWithValue("@date", dtTravelDate.Value.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                booked.AddRange(reader["Seat"].ToString()!.Split(',', StringSplitOptions.RemoveEmptyEntries));
            return booked;
        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void btnEconomy_Click(object sender, EventArgs e)
        {
            SetClassSelection(btneconomy, "Economy");
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            SetClassSelection(btnFirst, "First");
        }

        private void btnPremium_Click(object sender, EventArgs e)
        {
            SetClassSelection(btnPremium, "Premium");
        }

        private void btnBusiness_Click(object sender, EventArgs e)
        {
            SetClassSelection(btnBusiness, "Business");
        }



        private void Reserve_Load(object sender, EventArgs e)
        {
            lblPNR.Text = GeneratePNR();
            LoadPromos();
            lblReturnDate.Visible = false;
            dtReturnDate.Visible = false;

            // Fill both From and To ComboBoxes with the same list
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            // Refill the combo boxes with domesticLocations
            cmbFrom.Items.AddRange(Cities("SELECT DISTINCT Source FROM sector ORDER BY Source"));

            // Reset selections
            cmbFrom.SelectedIndex = -1;
            cmbTo.SelectedIndex = -1;

            dtTravelDate.ValueChanged += (s, args) => ClearSeats();

            panel2.BackColor = Color.FromArgb(165, 255, 255, 255);
            panel2.Visible = true;
        }

        private void LoadPromos()
        {
            try
            {
                DataTable promoTable = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT promo_name, Discount FROM promos", conn);
                    adapter.Fill(promoTable);
                }
                cmbPromos.DataSource = promoTable;
                cmbPromos.DisplayMember = "promo_name";
                cmbPromos.ValueMember = "discount";

                cmbPromos.SelectedIndex = -1; // ✅ No default selection
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load promos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }










        private void btnOk_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string gender = cmbGender.Text;
            string returnDate = "";

            string from = cmbFrom.Text;
            string to = cmbTo.Text;
            string travelDate = dtTravelDate.Value.ToString("yyyy-MM-dd");
            string travelTime = dtReturnDate.Value.ToString("HH:mm:ss"); // Could be renamed to dtTravelTime for clarity                  
            string fare = txtFare.Text;
            string message = txtMessage.Text;
            string tripType = rdoRoundtrip.Checked ? "Round Trip" : "One Way";

            if (rdoRoundtrip.Checked)
            {
                returnDate = dtReturnDate.Value.ToString("yyyy-MM-dd");
            }





            if (firstName == "" || lastName == "" || gender == "" || from == "" || to == "" || from == to || selectedClass == "" || PassengerCount == 0)
            {
                MessageBox.Show("Please complete all required fields and ensure 'From' and 'To' are different.",
                                "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!seatSelected || selectedSeats.Count == 0)
            {
                MessageBox.Show("Please select at least one seat before confirming your reservation.",
                                "Missing Seats", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (originalFare <= 0)
            {
                MessageBox.Show("There is no flight for this route. Ask the admin to add it under Sector.", "No Fare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtTravelDate.Value.Date < DateTime.Today || (rdoRoundtrip.Checked && dtReturnDate.Value.Date < dtTravelDate.Value.Date))
            {
                MessageBox.Show("Travel date cannot be in the past, and the return date cannot be before it.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedSeats.Count != PassengerCount)
            {
                MessageBox.Show($"Please select {PassengerCount} seat(s), one for each passenger.", "Seats", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generate a fresh PNR in case another booking used the one shown
            currentPNR = GeneratePNR();
            lblPNR.Text = currentPNR;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    if (GetBookedSeats().Intersect(selectedSeats).Any())
                    {
                        MessageBox.Show("One of your seats was just taken. Please choose again.");
                        ClearSeats();
                        return;
                    }

                    conn.Open();

                    string query = @"INSERT INTO reservation 
 (PNR, FirstName, LastName, Gender, `From`, `To`, TravelDate, ReturnDate, Class, Fare, Promo, Message, MealPreference, Passenger, Seat, TripType, Contact, BookingStatus, UserEmail)
 VALUES 
 (@PNR, @FirstName, @LastName, @Gender, @From, @To, @TravelDate, @ReturnDate, @Class, @Fare, @Promo, @Message, @MealPreference, @Passenger, @Seat, @TripType, @Contact, @BookingStatus, @UserEmail)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@PNR", currentPNR);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);

                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@From", from);
                    cmd.Parameters.AddWithValue("@To", to);
                    cmd.Parameters.AddWithValue("@TravelDate", travelDate);
                    cmd.Parameters.AddWithValue("@ReturnDate", string.IsNullOrEmpty(returnDate) ? (object)DBNull.Value : returnDate);
                    cmd.Parameters.AddWithValue("@Class", selectedClass);

                    // Parse Fare as decimal to avoid type issues
                    decimal fareValue = 0;
                    decimal.TryParse(fare, out fareValue);
                    cmd.Parameters.AddWithValue("@Fare", fareValue);

                    string selectedPromo = cmbPromos.Text;
                    cmd.Parameters.AddWithValue("@Promo", selectedPromo);

                    cmd.Parameters.AddWithValue("@Message", message);
                    cmd.Parameters.AddWithValue("@MealPreference", cbMeal.Text);
                    cmd.Parameters.AddWithValue("@Passenger", PassengerCount);
                    cmd.Parameters.AddWithValue("@Seat", selectedSeats != null ? string.Join(",", selectedSeats) : "");
                    cmd.Parameters.AddWithValue("@Contact", userContact);  // Make sure userContact is set
                    cmd.Parameters.AddWithValue("@TripType", tripType);
                    cmd.Parameters.AddWithValue("@UserEmail", User.GetUserEmail());
                    cmd.Parameters.AddWithValue("@BookingStatus", "Pending");




                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Reservation saved! Your PNR is: " + currentPNR, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string pnr = lblPNR.Text.Trim();

                TicketPrint print = new TicketPrint(pnr);
                print.ShowDialog();
                btnExit_Click(sender, e); // back to the user menu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving reservation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HighlightSelectedClass(string selectedClass)
        {
            // Reset all
            btneconomy.BackColor = btnPremium.BackColor = btnBusiness.BackColor = btnFirst.BackColor = SystemColors.Control;
            btneconomy.ForeColor = btnPremium.ForeColor = btnBusiness.ForeColor = btnFirst.ForeColor = Color.Black;

            switch (selectedClass?.Trim())
            {
                case "Economy":
                    btneconomy.BackColor = Color.Black;
                    btneconomy.ForeColor = Color.White;
                    break;
                case "Premium Economy":
                    btnPremium.BackColor = Color.Black;
                    btnPremium.ForeColor = Color.White;
                    break;
                case "Business":
                    btnBusiness.BackColor = Color.Black;
                    btnBusiness.ForeColor = Color.White;
                    break;
                case "First Class":
                    btnFirst.BackColor = Color.Black;
                    btnFirst.ForeColor = Color.White;
                    break;
                default:
                    MessageBox.Show($"Unknown class: {selectedClass}");
                    break;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();



            lblPNR.Text = GeneratePNR();
            txtFare.Clear();

            txtMessage.Clear();
            cmbGender.SelectedIndex = -1;
            cbMeal.SelectedIndex = -1;

            // Reset all comboboxes


            // Clear fields, including comboboxes
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();
            cmbFrom.Items.AddRange(Cities("SELECT DISTINCT Source FROM sector ORDER BY Source"));
            cmbPromos.SelectedIndex = -1;
            originalFare = 0;
            lastPassengerInfo = new Passenger.PassengerInfo { TotalAdults = 1 };
            ClearSeats();


            // Reset DateTimePickers
            dtTravelDate.Value = DateTime.Now;
            dtReturnDate.Value = DateTime.Now;

            // Reset class selection
            selectedClass = "";
            foreach (Button btn in new Button[] { btneconomy, btnPremium, btnBusiness, btnFirst })
            {
                Theme.Choose(btn, false);
            }

            // Reset currentReservation and currentPNR
            currentReservation = null;
            currentPNR = null;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Assuming you already have userEmail and userContact in Reserve form
            User.SetUserInfo(userEmail, userContact);

            // Now, simply show the User form
            User userForm = new User();
            userForm.Show();
            this.Hide();

        }

        private void btnPassenger_Click(object sender, EventArgs e)
        {
            Passenger passengerForm = new Passenger();

            // Set the form's numeric values to the last values (if any)
            passengerForm.SetPassengerValues(lastPassengerInfo);

            if (passengerForm.ShowDialog() == DialogResult.OK)
            {
                var newInfo = passengerForm.GetPassengerInfo();

                // Check if values actually changed
                if (newInfo.TotalAdults != lastPassengerInfo.TotalAdults ||
                    newInfo.TotalChildren != lastPassengerInfo.TotalChildren ||
                    newInfo.TotalInfants != lastPassengerInfo.TotalInfants)
                {
                    lastPassengerInfo = newInfo;

                    ClearSeats();
                    UpdateFare();

                    // Set green border if changed
                    btnPassenger.FlatStyle = FlatStyle.Flat;
                    btnPassenger.FlatAppearance.BorderSize = 2;
                    btnPassenger.FlatAppearance.BorderColor = Color.Green;
                }
            }
        }

        private void rdoRoundtrip_CheckedChanged(object sender, EventArgs e)
        {
            dtReturnDate.Visible = rdoRoundtrip.Checked;
            lblReturnDate.Visible = rdoRoundtrip.Checked;
        }

        private void rdoOneWay_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoOneWay.Checked)
            {
                lblReturnDate.Visible = false;
                dtReturnDate.Visible = false;
            }
        }



        /// <summary>City names from the routes table.</summary>
        private static object[] Cities(string sql, string from = "")
        {
            var cities = new List<object>();
            try
            {
                using var conn = new MySqlConnection(Db.ConnectionString);
                conn.Open();
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) cities.Add(reader.GetString(0));
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Could not load the flights: " + ex.Message);
            }
            return [.. cities];
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? selectedFrom = cmbFrom.SelectedItem?.ToString();
            originalFare = 0;
            txtFare.Clear();
            ClearSeats();

            // Only offer places that have a flight from the chosen city
            cmbTo.Items.Clear();
            if (selectedFrom != null)
                cmbTo.Items.AddRange(Cities("SELECT DISTINCT Destination FROM sector WHERE Source = @from ORDER BY Destination", selectedFrom));

            // Optional: reset cmbTo selection
            cmbTo.SelectedIndex = -1;
        }

        private void btnSeatAvailability_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedClass))
            {
                MessageBox.Show("Please select a travel class before proceeding to seat selection.", "Missing Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cmbFrom.Text) || string.IsNullOrEmpty(cmbTo.Text))
            {
                MessageBox.Show("Please choose From and To first.");
                return;
            }

            var seatForm = new CheckSeat(PassengerCount, selectedClass);
            try
            {
                seatForm.SetBookedSeats(GetBookedSeats());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading booked seats: " + ex.Message);
                return;
            }
            seatForm.SetPreSelectedSeats(selectedSeats); // Must be called BEFORE ShowDialog

            if (seatForm.ShowDialog() == DialogResult.OK)
            {
                selectedSeats = seatForm.SelectedSeatNames;

                // Optional: update seatSelected flag
                seatSelected = selectedSeats.Count > 0;

                MessageBox.Show("Selected seats: " + string.Join(", ", selectedSeats));
            }
        }



        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearSeats();
            LoadFareFromDatabase();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFare_TextChanged(object sender, EventArgs e)
        {

        }





        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void cmbPromos_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFare();
        }

        private void lblPNR_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }
    }
}






    public class Reservation
    {
        public string FirstName;
        public string LastName;
        public string Gender;
        public string Age;
        public string From;
        public string To;
        public string Class;
        public string SeatPreference;
        public string TravelType;
        public string ReturnDate;
        public string TravelTime;
        public string Password;
        public string Fare;
        public String Promo;
        public string Message;
        public string totalPassengerCount;


    }


    

