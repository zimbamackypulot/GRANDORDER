using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace Airline
{
    public partial class Sector : Form
    {
        string connectionString = Db.ConnectionString;
        MySqlConnection conn;
        private bool sectorIdGenerated = false;
        private bool isUpdateMode = false;
        private List<string> selectedDays = new List<string>();
        private List<string> domesticDestinations = new List<string>
        {
            "Manila", "Cebu","Baguio", "Davao", "Maconacon", "El Nido", "Batanes",
            "Siargao", "Boracay", "San Vicente", "Clark", "Bohol", "Laoag", "Tuguegarao",
            "Puerto Princesa", "Kalibo", "Roxas", "Legazpi", "Butuan", "Tagaytay"
        };




        public Sector()
        {
            InitializeComponent();
            InitializeDataGridView();
            LoadInitialData();
            conn = new MySqlConnection(connectionString);
            // Make SectorID readonly
            PopulateOriginAndDestination(); // 👈 Add this
            Modern.Apply(this);
        }



        private void InitializeDataGridView()
        {
            dgvSectors.ColumnCount = 8;
            dgvSectors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSectors.AllowUserToAddRows = false;
            dgvSectors.ReadOnly = true;
            dgvSectors.Columns[0].Name = "SectorID";
            dgvSectors.Columns[1].Name = "Source";
            dgvSectors.Columns[2].Name = "Destination";
            dgvSectors.Columns[3].Name = "Weekday";
            dgvSectors.Columns[4].Name = "FirstClassFare";
            dgvSectors.Columns[5].Name = "BusinessClassFare";
            dgvSectors.Columns[6].Name = "EconomyClassFare";
            dgvSectors.Columns[7].Name = "PremiumClassFare";
            string[] headers = { "SectorID", "Source", "Destination", "OperatingDays", "FirstClassFare", "BusinessClassFare", "EconomyClassFare", "PremiumClassFare" };
            for (int i = 0; i < headers.Length; i++) dgvSectors.Columns[i].HeaderText = headers[i];
        }

        private void LoadInitialData()
        {
            dgvSectors.Rows.Clear();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM sector";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvSectors.Rows.Add(
                            reader["SectorID"].ToString(),
                            reader["Source"].ToString(),
                            reader["Destination"].ToString(),
                            reader["Weekday"].ToString(),
                            reader["FirstClassFare"].ToString(),
                            reader["BusinessClassFare"].ToString(),
                            reader["EconomyClassFare"].ToString(),
                            reader["PremiumClassFare"].ToString()
                        );
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            // Only call here
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (
      string.IsNullOrWhiteSpace(cmbOrigin.Text) ||
      string.IsNullOrWhiteSpace(cmbDestination.Text) ||
      string.IsNullOrWhiteSpace(txtOperatingDays.Text) ||
      string.IsNullOrWhiteSpace(txtFirstClassFare.Text) ||
      string.IsNullOrWhiteSpace(txtBusinessClassFare.Text) ||
      string.IsNullOrWhiteSpace(txtEconomyClassFare.Text) ||
      string.IsNullOrWhiteSpace(txtPremiumClassFare.Text)
      
  )
            {
                MessageBox.Show("Please complete all the required information before saving.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // ❌ Don't continue with save
            }

            try
            {
                // Only generate a new SectorID if the field is empty (new entry)
                if (string.IsNullOrWhiteSpace(txtSectorID.Text))
                {
                    string newSectorID = GenerateNextSectorID();
                    txtSectorID.Text = newSectorID;
                }

                conn.Open();
                string query = "INSERT INTO sector (SectorID, Source, Destination, Weekday, FirstClassFare, BusinessClassFare, EconomyClassFare, PremiumClassFare) " +
                               "VALUES (@id, @source, @dest, @day, @first, @business, @economy, @premium)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtSectorID.Text);
                cmd.Parameters.AddWithValue("@source", cmbOrigin.SelectedItem?.ToString());
                cmd.Parameters.AddWithValue("@dest", cmbDestination.SelectedItem?.ToString());
                cmd.Parameters.AddWithValue("@day", txtOperatingDays.Text);
                cmd.Parameters.AddWithValue("@first", txtFirstClassFare.Text);
                cmd.Parameters.AddWithValue("@business", txtBusinessClassFare.Text);
                cmd.Parameters.AddWithValue("@economy", txtEconomyClassFare.Text);
                cmd.Parameters.AddWithValue("@premium", txtPremiumClassFare.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Sector saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnLoad.PerformClick(); // Refresh the grid to show new entry
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Save error: " + ex.Message);
                conn.Close();
            }


        }




        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSectors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete the selected sector?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;

            // Get the selected SectorID from the DataGridView
            string selectedSectorID = dgvSectors.SelectedRows[0].Cells["SectorID"].Value.ToString();

            try
            {
                conn.Open();
                string query = "DELETE FROM sector WHERE SectorID = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", selectedSectorID);
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Sector deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLoad.PerformClick(); // Refresh the DataGridView
                    ClearFields(); // Optional
                }
                else
                {
                    MessageBox.Show("No sector found with the selected ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Delete error: " + ex.Message);
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (
       cmbOrigin.SelectedItem == null ||
       cmbDestination.SelectedItem == null ||
       string.IsNullOrWhiteSpace(txtOperatingDays.Text) ||
       string.IsNullOrWhiteSpace(txtFirstClassFare.Text) ||
       string.IsNullOrWhiteSpace(txtBusinessClassFare.Text) ||
       string.IsNullOrWhiteSpace(txtEconomyClassFare.Text) ||
       string.IsNullOrWhiteSpace(txtPremiumClassFare.Text))
            {
                MessageBox.Show("Please complete all the required information before saving.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                string query = @"UPDATE sector 
                         SET Source=@source, Destination=@dest, Weekday=@day, 
                             FirstClassFare=@first, BusinessClassFare=@business, 
                             EconomyClassFare=@economy, PremiumClassFare=@premium 
                         WHERE SectorID=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtSectorID.Text.Trim());
                cmd.Parameters.AddWithValue("@source", cmbOrigin.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@dest", cmbDestination.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@day", txtOperatingDays.Text.Trim());  // ✅ TextBox version
                cmd.Parameters.AddWithValue("@first", txtFirstClassFare.Text.Trim());
                cmd.Parameters.AddWithValue("@business", txtBusinessClassFare.Text.Trim());
                cmd.Parameters.AddWithValue("@economy", txtEconomyClassFare.Text.Trim());
                cmd.Parameters.AddWithValue("@premium", txtPremiumClassFare.Text.Trim());

                int rowsAffected = cmd.ExecuteNonQuery();
                MessageBox.Show(rowsAffected > 0 ? "Sector updated successfully." : "No matching SectorID found.", "Update Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Update error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }



        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadInitialData(); // Reuse the same method to refresh
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            string searchID = txtSectorID.Text.Trim();
            foreach (DataGridViewRow row in dgvSectors.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == searchID)
                {
                    cmbOrigin.SelectedItem = row.Cells[1].Value.ToString();
                    cmbDestination.SelectedItem = row.Cells[2].Value.ToString();
                    txtOperatingDays.Text = row.Cells[3].Value.ToString();
                    txtOperatingDays.Visible = !string.IsNullOrEmpty(txtOperatingDays.Text);
                    txtFirstClassFare.Text = row.Cells[4].Value.ToString();
                    txtBusinessClassFare.Text = row.Cells[5].Value.ToString();
                    txtEconomyClassFare.Text = row.Cells[6].Value.ToString();
                    txtPremiumClassFare.Text = row.Cells[7].Value.ToString();
                    MessageBox.Show("Sector found!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            MessageBox.Show("No sector found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }




        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }



        private void Sector_Load(object sender, EventArgs e)
        {
            string selectedDay = cmbWeekdayDisplay.SelectedItem?.ToString();  // 1. Save the current selection

            cmbWeekdayDisplay.BeginUpdate();
            cmbWeekdayDisplay.Items.Clear();
            cmbWeekdayDisplay.Items.AddRange(new string[]
            {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
            cmbWeekdayDisplay.EndUpdate();

            if (!string.IsNullOrEmpty(selectedDay) && cmbWeekdayDisplay.Items.Contains(selectedDay))
            {
                cmbWeekdayDisplay.SelectedItem = selectedDay; // 2. Restore the selection
            }



            // ✅ Start with destination empty/disabled
            cmbDestination.Enabled = true;

        }







        private void ClearFields()
        {
            txtSectorID.Clear();
            cmbOrigin.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;
            cmbWeekdayDisplay.SelectedIndex = -1;
            txtFirstClassFare.Clear();
            txtBusinessClassFare.Clear();
            txtEconomyClassFare.Clear();
            txtPremiumClassFare.Clear();
            txtOperatingDays.Clear();
            isUpdateMode = false;
        }

        private string GenerateNextSectorID()
        {
            string nextID = "S001"; // Default for an empty table

            try
            {
                conn.Open();
                string query = "SELECT SectorID FROM sector ORDER BY SectorID DESC LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastID = result.ToString();
                    int number = int.Parse(lastID.Substring(1)) + 1;
                    nextID = "S" + number.ToString("D3");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating Sector ID: " + ex.Message);
            }
            finally
            {
                conn.Close();
                isUpdateMode = false;
            }

            return nextID;

        }

        private void cmbOrigin_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedOrigin = cmbOrigin.SelectedItem?.ToString();
            string selectedDestination = cmbDestination.SelectedItem?.ToString();

            // Temporarily remove handler to avoid recursion
            cmbDestination.SelectedIndexChanged -= cmbDestination_SelectedIndexChanged;

            cmbDestination.BeginUpdate();
            cmbDestination.Items.Clear();
            foreach (string location in domesticDestinations)
            {
                if (location != selectedOrigin)
                    cmbDestination.Items.Add(location);
            }
            cmbDestination.EndUpdate();

            if (!string.IsNullOrEmpty(selectedDestination) && selectedDestination != selectedOrigin)
                cmbDestination.SelectedItem = selectedDestination;

            // Reattach the handler
            cmbDestination.SelectedIndexChanged += cmbDestination_SelectedIndexChanged;
        }

        private void cmbDestination_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedOrigin = cmbOrigin.SelectedItem?.ToString();
            string selectedDestination = cmbDestination.SelectedItem?.ToString();

            cmbOrigin.SelectedIndexChanged -= cmbOrigin_SelectedIndexChanged;

            cmbOrigin.BeginUpdate();
            cmbOrigin.Items.Clear();
            foreach (string location in domesticDestinations)
            {
                if (location != selectedDestination)
                    cmbOrigin.Items.Add(location);
            }
            cmbOrigin.EndUpdate();

            if (!string.IsNullOrEmpty(selectedOrigin) && selectedOrigin != selectedDestination)
                cmbOrigin.SelectedItem = selectedOrigin;

            cmbOrigin.SelectedIndexChanged += cmbOrigin_SelectedIndexChanged;
        }

        private void cmbWeekdayDisplay_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbWeekdayDisplay.SelectedItem != null)
            {
                string selectedDay = cmbWeekdayDisplay.SelectedItem.ToString();
                // You can also update a label, textbox, etc. with this value

            }

            // Define the correct day order
            List<string> dayOrder = new List<string>
    {
        "Monday", "Tuesday", "Wednesday", "Thursday",
        "Friday", "Saturday", "Sunday"
    };

            // Get the currently selected days from the textbox
            List<string> selectedDays = txtOperatingDays.Text
                .Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            // Toggle the selected day
            if (cmbWeekdayDisplay.SelectedItem != null)
            {
                string selectedDay = cmbWeekdayDisplay.SelectedItem.ToString();

                // Toggle the selected day
                if (selectedDays.Contains(selectedDay))
                    selectedDays.Remove(selectedDay);
                else
                    selectedDays.Add(selectedDay);

                // Sort the list
                selectedDays = selectedDays
                    .OrderBy(d => dayOrder.IndexOf(d))
                    .ToList();

                // Update the textbox
                txtOperatingDays.Text = string.Join(", ", selectedDays);

                // Sort the list in chronological order
                selectedDays = selectedDays
                .OrderBy(d => dayOrder.IndexOf(d))
                .ToList();

                // Update the textbox
                txtOperatingDays.Text = string.Join(", ", selectedDays);

                // Show/hide textbox based on selection
                txtOperatingDays.Visible = selectedDays.Count > 0;

                // Reset ComboBox selection
                cmbWeekdayDisplay.SelectedIndex = -1;

            }
        }

        private void txtFirstClassFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBusinessClassFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEconomyClassFare_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPremiumClassFare_TextChanged(object sender, EventArgs e)
        {

        }



        private void dgvSectors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSectors.Rows[e.RowIndex];

                isUpdateMode = true; // ✅ Set it here before controls get filled

                txtSectorID.Text = row.Cells[0].Value.ToString();
                cmbOrigin.Text = row.Cells[1].Value.ToString();
                cmbDestination.Text = row.Cells[2].Value.ToString();
                txtOperatingDays.Text = row.Cells[3].Value.ToString();
                txtFirstClassFare.Text = row.Cells[4].Value.ToString();
                txtBusinessClassFare.Text = row.Cells[5].Value.ToString();
                txtEconomyClassFare.Text = row.Cells[6].Value.ToString();
                txtPremiumClassFare.Text = row.Cells[7].Value.ToString();
                txtOperatingDays.Visible = true;

                // Optional: Load selectedDays from the operating days string
                selectedDays = txtOperatingDays.Text.Split(',').Select(d => d.Trim()).ToList();
            }
        }

        private void txtSectorID_TextChanged(object sender, EventArgs e)
        {

        }

        private void PopulateOriginAndDestination()
        {
            cmbOrigin.Items.Clear();
            cmbDestination.Items.Clear();

            cmbOrigin.Items.AddRange(domesticDestinations.ToArray());
            cmbDestination.Items.AddRange(domesticDestinations.ToArray());
        }


    }




}
        

      
    
