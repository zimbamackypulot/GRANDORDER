using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using MySql.Data.MySqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Airline
{
    public partial class Sign_Up : Form
    {
        string connectionString = "server=localhost;user id=root;password=;database=Airline";
        public Sign_Up()
        {
            InitializeComponent();
            InitializeForm();

        }

        private void InitializeForm()
        {
            txtPassword.Multiline = false;
            txtConfirmPassword.Multiline = false;

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // Add items to Gender ComboBox
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");


            // Add country codes to Contact No. ComboBox
            cmbContactCode.Items.Add("+63"); // Philippines
            cmbContactCode.Items.Add("+1");  // USA
            cmbContactCode.Items.Add("+44"); // UK
            cmbContactCode.Items.Add("+91"); // India
            cmbContactCode.Items.Add("+81"); // Japan

            cmbGender.SelectedIndex = -1;
            cmbContactCode.SelectedIndex = -1;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
          cmbGender.SelectedIndex == -1 ||
          cmbContactCode.SelectedIndex == -1 ||
          string.IsNullOrWhiteSpace(txtContactNo.Text) ||
          string.IsNullOrWhiteSpace(txtPassword.Text) ||
          string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
          string.IsNullOrWhiteSpace(txtEmail.Text))

            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save to MySQL Database
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (FullName, Gender, CountryCode, ContactNumber, PasswordHash, ConfirmPasswordHash, Email)
                                     VALUES (@FullName, @Gender, @CountryCode, @ContactNumber, @Password, @ConfirmPassword, @Email)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@CountryCode", cmbContactCode.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ContactNumber", txtContactNo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // In production, hash this!
                        cmd.Parameters.AddWithValue("@ConfirmPassword", txtConfirmPassword.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sign Up Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCancel_Click(sender, e); // Clear form after success
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            cmbGender.SelectedIndex = -1;
            cmbContactCode.SelectedIndex = -1;
            txtContactNo.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtEmail.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            chkPassword form1 = new chkPassword();
            form1.Show();
            this.Hide();
           
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void Sign_Up_Load(object sender, EventArgs e)
        {
            panel2.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel2.Visible = true;
        }
    }
}

