using System.Diagnostics.Eventing.Reader;
using MySql.Data.MySqlClient;

namespace Airline
{
    public partial class chkPassword : Form
    {
        string connectionString = "server=localhost;user id=root;password=;database=airline";
        private string userEmail;
        private string userContact;
        public chkPassword()
        {
            InitializeComponent();

        }

        public string GetUserEmail() => userEmail;
        public string GetUserContact() => userContact;



        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;
            cmbRole.Items.Add("ADMIN");
            cmbRole.Items.Add("USER");
            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.Trim();
            string password = txt_password.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter email or password", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Hardcoded login
            if (username == "admin" && password == "pass" && role == "ADMIN")
            {
                Home home  = new Home();
                home.Show();
                this.Hide();
                txt_username.Clear();
                txt_password.Clear();
                return;
            }
            else if (username == "user" && password == "123" && role == "USER")
            {
                User user = new User();
                user.Show();
                this.Hide();
                return;
            }

            // MySQL Database Check
            if (role == "USER")
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT * FROM users WHERE Email = @username AND PasswordHash = @password";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        MySqlDataReader dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {
                            MessageBox.Show("Login successful (DB)!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            string email = dr["Email"].ToString();
                            string contact = dr["ContactNumber"].ToString();

                            // Set static user info in the User form
                            User.SetUserInfo(email, contact); // No need for constructor, using the static method

                            // Show the User form and hide the Login form
                            User userForm = new User(); // Using the default constructor
                            userForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid login username/role or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txt_password.UseSystemPasswordChar = !chkShowPassword.Checked;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txt_username.Clear();
            txt_password.Clear();
        }

        private void txt_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCreateNewAccount_Click(object sender, EventArgs e)
        {
            Sign_Up sign_up = new Sign_Up();
            sign_up.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
    

