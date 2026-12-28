using MySql.Data.MySqlClient;

namespace Airline
{
    internal static class Accounts
    {
        public record Account(int Id, string Email, string Contact, string PasswordHash, string Role);

        public static Account? Find(string email)
        {
            using var conn = Open();
            using var cmd = new MySqlCommand(
                "SELECT UserID, Email, ContactNumber, PasswordHash, Role FROM users WHERE Email = @email", conn);
            cmd.Parameters.AddWithValue("@email", email);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            return new Account(Convert.ToInt32(reader["UserID"]), reader["Email"].ToString()!,
                               reader["ContactNumber"].ToString()!, reader["PasswordHash"].ToString()!,
                               reader["Role"].ToString()!);
        }

        public static void SetPassword(int id, string password)
        {
            using var conn = Open();
            using var cmd = new MySqlCommand(
                "UPDATE users SET PasswordHash = @hash, ConfirmPasswordHash = NULL WHERE UserID = @id", conn);
            cmd.Parameters.AddWithValue("@hash", Passwords.Hash(password));
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static bool IsEmail(string text) =>
            System.Net.Mail.MailAddress.TryCreate(text, out var address) && address.Address == text && address.Host.Contains('.');

        // Gmail addresses are 6 to 30 letters, numbers and single dots before @gmail.com.
        public static bool IsGmail(string text) =>
            System.Text.RegularExpressions.Regex.IsMatch(text, @"^(?=[^@]{6,30}@)[a-z0-9]+(\.[a-z0-9]+)*@gmail\.com$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        private static MySqlConnection Open()
        {
            var conn = new MySqlConnection(Db.ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
