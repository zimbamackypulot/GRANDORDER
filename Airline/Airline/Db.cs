using MySql.Data.MySqlClient;

namespace Airline
{
    internal static class Db
    {
        private const string Default = "server=localhost;port=3306;user id=root;password=;database=airline;";

        // To use another server, put a connection string in db.txt next to the .exe.
        public static readonly string ConnectionString = Load();

        private static string Load()
        {
            string file = Path.Combine(AppContext.BaseDirectory, "db.txt");
            if (File.Exists(file))
            {
                string? line = File.ReadLines(file)
                    .Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length > 0 && !l.StartsWith('#'));
                if (line != null) return line;
            }
            return Default;
        }

        /// <summary>Creates the database, tables and sample data on first run.</summary>
        public static void EnsureSchema()
        {
            var builder = new MySqlConnectionStringBuilder(ConnectionString);
            string database = builder.Database;
            builder.Database = "";

            using var conn = new MySqlConnection(builder.ConnectionString);
            conn.Open();

            using (var check = new MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @db " +
                "AND table_name IN ('users','aircraft','sector','promos','reservation')", conn))
            {
                check.Parameters.AddWithValue("@db", database);
                if (Convert.ToInt32(check.ExecuteScalar()) == 5)
                {
                    EnsureAccounts(conn, database);
                    return;
                }
            }

            using var stream = typeof(Db).Assembly.GetManifestResourceStream("Airline.database.sql")!;
            using var reader = new StreamReader(stream);
            string sql = reader.ReadToEnd()
                .Replace("CREATE DATABASE IF NOT EXISTS airline", $"CREATE DATABASE IF NOT EXISTS `{database}`")
                .Replace("USE airline;", $"USE `{database}`;");

            new MySqlScript(conn, sql).Execute();
            EnsureAccounts(conn, database, newDatabase: true);
        }

        // Adds the Role column to older databases and creates the starter accounts.
        private static void EnsureAccounts(MySqlConnection conn, string database, bool newDatabase = false)
        {
            conn.ChangeDatabase(database);

            using (var column = new MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = @db AND table_name = 'users' AND column_name = 'Role'", conn))
            {
                column.Parameters.AddWithValue("@db", database);
                if (Convert.ToInt32(column.ExecuteScalar()) == 0)
                {
                    new MySqlCommand("ALTER TABLE users ADD Role VARCHAR(10) NOT NULL DEFAULT 'USER'", conn).ExecuteNonQuery();
                    newDatabase = true;
                }
            }

            using (var owner = new MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = @db AND table_name = 'reservation' AND column_name = 'UserEmail'", conn))
            {
                owner.Parameters.AddWithValue("@db", database);
                if (Convert.ToInt32(owner.ExecuteScalar()) == 0)
                    new MySqlCommand("ALTER TABLE reservation ADD UserEmail VARCHAR(150) NULL", conn).ExecuteNonQuery();
            }

            if (Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM users WHERE Role = 'ADMIN'", conn).ExecuteScalar()) == 0)
                AddAccount(conn, "Administrator", "admin", "pass", "ADMIN");
            if (newDatabase)
                AddAccount(conn, "Demo Customer", "user", "123", "USER");
        }

        private static void AddAccount(MySqlConnection conn, string name, string login, string password, string role)
        {
            using var cmd = new MySqlCommand(
                "INSERT IGNORE INTO users (FullName, ContactNumber, PasswordHash, Email, Role) VALUES (@name, @login, @hash, @login, @role)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@hash", Passwords.Hash(password));
            cmd.Parameters.AddWithValue("@role", role);
            cmd.ExecuteNonQuery();
        }
    }
}
