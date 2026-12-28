using System.Diagnostics.Eventing.Reader;
using MySql.Data.MySqlClient;

namespace Airline
{
    public partial class chkPassword : Form
    {
        string connectionString = Db.ConnectionString;
        private string userEmail;
        private string userContact;
        public chkPassword()
        {
            InitializeComponent();
            Modern.Apply(this);
        }

        public string GetUserEmail() => userEmail;
        public string GetUserContact() => userContact;



        private void Form1_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(128, 169, 169, 169);
            panel1.Visible = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.Trim();
            string password = txt_password.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter email or password", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var account = Accounts.Find(username);
                if (account == null || !Passwords.Verify(password, account.PasswordHash))
                {
                    MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_password.Clear();
                    txt_password.Focus();
                    return;
                }
                if (!Passwords.IsHashed(account.PasswordHash)) Accounts.SetPassword(account.Id, password);

                Form next;
                if (account.Role == "ADMIN")
                {
                    next = new Home();
                }
                else
                {
                    User.SetUserInfo(account.Email, account.Contact);
                    next = new User();
                }
                next.Show();
                this.Hide();
                txt_username.Clear();
                txt_password.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        public void ForgotPassword()
        {
            using var dialog = new ForgotPasswordDialog(txt_username.Text.Trim());
            dialog.ShowDialog(this);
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
    

