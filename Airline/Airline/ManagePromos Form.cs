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
    public partial class ManagePromos_Form : Form
    {
        private string connectionString = "server=localhost;user id=root;password=;database=airline;";
        public ManagePromos_Form()
        {
            InitializeComponent();
            LoadPromoData();
        }




        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        public class Promo
        {
            public string PromoName { get; set; }
            public string PromoCode { get; set; }
            public int Discount { get; set; }
        }

        public void LoadPromoData()
        {
            dgvPromos.Rows.Clear();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM promos";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvPromos.Rows.Add(
                            reader["promo_name"].ToString(),

                            reader["discount"].ToString() + "%"
                        );
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPromos.CurrentRow != null && dgvPromos.CurrentRow.Index >= 0)
            {
                string promoNameToDelete = dgvPromos.CurrentRow.Cells[0].Value.ToString(); // First column is promo_name

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM promos WHERE promo_name = @name";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@name", promoNameToDelete);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Promo deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Promo not found or already deleted.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        LoadPromoData();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error deleting promo: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a promo to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPromoName.Text) ||
              string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                MessageBox.Show("Please complete all fields before adding.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDiscount.Text, out int discountValue))
            {
                MessageBox.Show("Discount must be a number.", "Invalid Discount", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO promos (promo_name, discount) VALUES (@name, @discount)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", txtPromoName.Text);

                    cmd.Parameters.AddWithValue("@discount", discountValue);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Promo added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadPromoData();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error adding promo: " + ex.Message);
                }
            }
        }

        public void ClearFields()
        {
            txtPromoName.Clear();

            txtDiscount.Clear();
        }

        private void ManagePromos_Form_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;
        }

        private void txtPromoName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // I-stop yung pag-type kung hindi number
            }
        }

        private void dgvPromos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPromoName.Clear();
            txtDiscount.Clear();
        }
    }
}

