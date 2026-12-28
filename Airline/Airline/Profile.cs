using MySql.Data.MySqlClient;

namespace Airline
{
    /// <summary>Lets a customer update their details and password.</summary>
    internal class Profile : SmallDialog
    {
        public Profile() : base("My Profile", 560)
        {
            Name = "Profile";
            string email = User.GetUserEmail() ?? "";
            AddLabel("My Profile", 18, 34, 16f, true);
            AddLabel(email, 54, 22, 10f, false, Theme.Muted);
            var fullName = AddBox("txtName", "Full name", 82);
            var contact = AddBox("txtContact", "Contact number", 144);
            var save = AddButton("btnSaveProfile", "Save Details", Theme.Kind.Primary, 208);

            AddLabel("Change password", 268, 26, 12f, true);
            var current = AddBox("txtCurrent", "Current password", 300, secret: true);
            var next = AddBox("txtNew", "New password (6 characters or more)", 362, secret: true);
            var confirm = AddBox("txtConfirmNew", "Confirm new password", 424, secret: true);
            var change = AddButton("btnChange", "Change Password", Theme.Kind.Dark, 494);

            Load += (s, e) =>
            {
                try
                {
                    using var conn = Open();
                    using var cmd = new MySqlCommand("SELECT FullName, ContactNumber FROM users WHERE Email = @email", conn);
                    cmd.Parameters.AddWithValue("@email", email);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        fullName.Text = reader["FullName"].ToString();
                        contact.Text = reader["ContactNumber"].ToString();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
            };

            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(fullName.Text) || string.IsNullOrWhiteSpace(contact.Text))
                {
                    MessageBox.Show("Name and contact number are required.");
                    return;
                }
                try
                {
                    using var conn = Open();
                    // Claim older bookings first, so changing the number does not lose them.
                    using (var claim = new MySqlCommand(
                        "UPDATE reservation SET UserEmail = @email WHERE UserEmail IS NULL AND Contact = @old AND @old <> ''", conn))
                    {
                        claim.Parameters.AddWithValue("@email", email);
                        claim.Parameters.AddWithValue("@old", User.GetUserContact() ?? "");
                        claim.ExecuteNonQuery();
                    }
                    using var cmd = new MySqlCommand("UPDATE users SET FullName = @name, ContactNumber = @contact WHERE Email = @email", conn);
                    cmd.Parameters.AddWithValue("@name", fullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@contact", contact.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                    User.SetUserInfo(email, contact.Text.Trim());
                    MessageBox.Show("Your details were saved.");
                }
                catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
            };

            change.Click += (s, e) =>
            {
                try
                {
                    var account = Accounts.Find(email);
                    if (account == null || !Passwords.Verify(current.Text, account.PasswordHash))
                    {
                        MessageBox.Show("Current password is wrong.");
                        current.Clear();
                        return;
                    }
                    if (next.Text.Length < 6) { MessageBox.Show("The password needs at least 6 characters."); return; }
                    if (next.Text != confirm.Text) { MessageBox.Show("Passwords do not match."); confirm.Clear(); return; }

                    Accounts.SetPassword(account.Id, next.Text);
                    current.Clear();
                    next.Clear();
                    confirm.Clear();
                    MessageBox.Show("Password changed.");
                }
                catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
            };
        }

        private static MySqlConnection Open()
        {
            var conn = new MySqlConnection(Db.ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
