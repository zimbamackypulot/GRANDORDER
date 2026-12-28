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
    public partial class Aircraft : Form
    {
        string connectionString = Db.ConnectionString;

        MySqlConnection conn;
        public Aircraft()
        {
            InitializeComponent();
            LoadAircraftData();
            conn = new MySqlConnection(connectionString);
            Modern.Apply(this);
        }

        private void LoadAircraftData()
        {
            dgvAirlines.Rows.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM aircraft";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvAirlines.Rows.Add(
                            reader["AircraftTypeID"].ToString(),
                            reader["AirlineName"].ToString(),
                            reader["FirstClassSeats"].ToString(),
                            reader["BusinessClassSeats"].ToString(),
                            reader["EconomyClassSeats"].ToString(),
                            reader["PremiumClassSeats"].ToString()
                        );
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error loading aircraft data: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            txtAircraftID.Clear(); // no need to auto-generate
            cmbAirlineName.SelectedIndex = -1;
            txtFirstClass.Clear();
            txtBusinessClass.Clear();
            txtEconomyClass.Clear();
            txtPremiumClass.Clear();
        }



        private void Aircraft_Load(object sender, EventArgs e)
        {

            LoadAircraftData();

            cmbAirlineName.Items.Clear();
            cmbAirlineName.Items.AddRange(new string[] {
        "Philippine Airlines",
        "Cebu Pacific Air",
        "Sky Pasada",
        "AirSWIFT",
        "Air Juan"
    });

            // Optional: Set default selection
            cmbAirlineName.SelectedIndex = -1;
        }







        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the AircraftTypeID based on selected Airline
                string aircraftID = GetAircraftTypeID(cmbAirlineName.Text);

                if (string.IsNullOrEmpty(aircraftID))
                {
                    MessageBox.Show("Invalid airline selected.");
                    return;
                }

                conn.Open();
                string query = "INSERT INTO aircraft (AircraftTypeID, AirlineName, FirstClassSeats, BusinessClassSeats, EconomyClassSeats, PremiumClassSeats) " +
                               "VALUES (@id, @name, @first, @business, @economy, @premium)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", aircraftID);
                cmd.Parameters.AddWithValue("@name", cmbAirlineName.Text);
                cmd.Parameters.AddWithValue("@first", txtFirstClass.Text);
                cmd.Parameters.AddWithValue("@business", txtBusinessClass.Text);
                cmd.Parameters.AddWithValue("@economy", txtEconomyClass.Text);
                cmd.Parameters.AddWithValue("@premium", txtPremiumClass.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record saved successfully.");
                LoadAircraftData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
                conn.Close();
            }
        }








        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadAircraftData();
        }




        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string query = "UPDATE aircraft SET AirlineName=@name, FirstClassSeats=@first, BusinessClassSeats=@business, " +
                               "EconomyClassSeats=@economy, PremiumClassSeats=@premium WHERE AircraftTypeID=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtAircraftID.Text);
                cmd.Parameters.AddWithValue("@name", cmbAirlineName.Text);
                cmd.Parameters.AddWithValue("@first", txtFirstClass.Text);
                cmd.Parameters.AddWithValue("@business", txtBusinessClass.Text);
                cmd.Parameters.AddWithValue("@economy", txtEconomyClass.Text);
                cmd.Parameters.AddWithValue("@premium", txtPremiumClass.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Record updated successfully.");
                LoadAircraftData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
                conn.Close();
            }
        }




        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAircraftID.Text))
            {
                MessageBox.Show("Please enter Aircraft ID to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
                return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM aircraft WHERE AircraftTypeID=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtAircraftID.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Aircraft deleted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("No matching record found to delete.");
                        }
                    }
                }

                LoadAircraftData(); // Refresh the DataGridView
                ClearFields();      // Clear input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }




        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string searchID = txtAircraftID.Text.Trim();
            foreach (DataGridViewRow row in dgvAirlines.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == searchID)
                {
                    cmbAirlineName.Text = row.Cells[1].Value.ToString();
                    txtFirstClass.Text = row.Cells[2].Value.ToString();
                    txtBusinessClass.Text = row.Cells[3].Value.ToString();
                    txtEconomyClass.Text = row.Cells[4].Value.ToString();
                    txtPremiumClass.Text = row.Cells[5].Value.ToString();
                    MessageBox.Show("Record found!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            MessageBox.Show("No record found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvAirlines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAirlines.Rows[e.RowIndex].Cells[0].Value == null) return;

            var cells = dgvAirlines.Rows[e.RowIndex].Cells;
            cmbAirlineName.Text = cells[1].Value?.ToString();
            txtAircraftID.Text = cells[0].Value?.ToString();
            txtFirstClass.Text = cells[2].Value?.ToString();
            txtBusinessClass.Text = cells[3].Value?.ToString();
            txtEconomyClass.Text = cells[4].Value?.ToString();
            txtPremiumClass.Text = cells[5].Value?.ToString();
        }

        private string GetAircraftTypeID(string airlineName)
        {
            switch (airlineName)
            {
                case "Philippine Airlines":
                    return "DH8D";
                case "Cebu Pacific Air":
                    return "A320";
                case "Sky Pasada":
                    return "L410";
                case "AirSWIFT":
                    return "AT43";
                case "Air Juan":
                    return "C208";
                default:
                    return null;
            }
        }

        private void cmbAirlineName_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbAirlineName.Text)
            {
                case "Philippine Airlines":
                    txtAircraftID.Text = "DH8D";
                    break;
                case "Cebu Pacific Air":
                    txtAircraftID.Text = "A320";
                    break;
                case "Sky Pasada":
                    txtAircraftID.Text = "L410";
                    break;
                case "AirSWIFT":
                    txtAircraftID.Text = "AT43";
                    break;
                case "Air Juan":
                    txtAircraftID.Text = "C208";
                    break;
                default:
                    txtAircraftID.Clear(); // Clear if no match
                    break;
            }
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
    

