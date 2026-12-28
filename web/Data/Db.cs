using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using MySql.Data.MySqlClient;

namespace Web.Data;

/// <summary>MySQL access. The connection string comes from the DB_CONNECTION environment variable.</summary>
public static class Db
{
    private static readonly SemaphoreSlim gate = new(1, 1);
    private static bool ready;

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("DB_CONNECTION")
        ?? throw new InvalidOperationException("The DB_CONNECTION environment variable is not set.");

    /// <summary>Opens a connection, creating the tables the first time.</summary>
    public static MySqlConnection Open()
    {
        EnsureSchema();
        var conn = new MySqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static MySqlCommand Command(MySqlConnection conn, string sql, params (string Name, object Value)[] args)
    {
        var cmd = new MySqlCommand(sql, conn);
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static List<Dictionary<string, string>> Rows(string sql, params (string, object)[] args)
    {
        using var conn = Open();
        using var reader = Command(conn, sql, args).ExecuteReader();
        var rows = new List<Dictionary<string, string>>();
        while (reader.Read())
            rows.Add(Enumerable.Range(0, reader.FieldCount)
                .ToDictionary(reader.GetName, i => reader.IsDBNull(i) ? "" : reader.GetValue(i).ToString()));
        return rows;
    }

    public static int Run(string sql, params (string, object)[] args)
    {
        using var conn = Open();
        return Command(conn, sql, args).ExecuteNonQuery();
    }

    private static void EnsureSchema()
    {
        if (ready) return;
        gate.Wait();
        try
        {
            if (ready) return;

            var builder = new MySqlConnectionStringBuilder(ConnectionString);
            string database = builder.Database;
            using var conn = new MySqlConnection(ConnectionString);
            conn.Open();

            using var check = Command(conn,
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @db " +
                "AND table_name IN ('users','aircraft','sector','promos','reservation')", ("@db", database));
            if (Convert.ToInt32(check.ExecuteScalar()) < 5)
            {
                using var stream = typeof(Db).Assembly.GetManifestResourceStream("database.sql");
                // Hosted databases are already created, so run everything in the one we were given.
                string sql = string.Join('\n', new StreamReader(stream).ReadToEnd().Split('\n')
                    .Where(l => !l.StartsWith("CREATE DATABASE") && !l.StartsWith("USE ")));
                new MySqlScript(conn, sql).Execute();
            }

            // Tables only the web version needs: it keeps nothing on the server between requests.
            Command(conn, "CREATE TABLE IF NOT EXISTS email_codes (Token CHAR(32) PRIMARY KEY, Email VARCHAR(150) NOT NULL, " +
                          "Purpose VARCHAR(10) NOT NULL, CodeHash CHAR(64) NOT NULL, Payload TEXT, Tries INT NOT NULL DEFAULT 0, " +
                          "Created DATETIME NOT NULL)").ExecuteNonQuery();
            Command(conn, "CREATE TABLE IF NOT EXISTS web_keys (Id INT AUTO_INCREMENT PRIMARY KEY, Xml TEXT NOT NULL)").ExecuteNonQuery();

            Command(conn, "CREATE TABLE IF NOT EXISTS login_fails (Id INT AUTO_INCREMENT PRIMARY KEY, Email VARCHAR(150) NOT NULL, " +
                          "Ip VARCHAR(45) NOT NULL, Created DATETIME NOT NULL, KEY (Email))").ExecuteNonQuery();

            using var column = Command(conn,
                "SELECT COUNT(*) FROM information_schema.columns WHERE table_schema = @db " +
                "AND table_name = 'reservation' AND column_name = 'CheckedIn'", ("@db", database));
            if (Convert.ToInt32(column.ExecuteScalar()) == 0)
                Command(conn, "ALTER TABLE reservation ADD COLUMN CheckedIn DATETIME NULL").ExecuteNonQuery();
            ready = true;
        }
        finally
        {
            gate.Release();
        }
    }
}

/// <summary>Keeps the cookie encryption keys in the database, so logins survive restarts.</summary>
public class DbKeys : IXmlRepository
{
    public IReadOnlyCollection<XElement> GetAllElements() =>
        Db.Rows("SELECT Xml FROM web_keys").Select(r => XElement.Parse(r["Xml"])).ToList();

    public void StoreElement(XElement element, string friendlyName) =>
        Db.Run("INSERT INTO web_keys (Xml) VALUES (@xml)", ("@xml", element.ToString(SaveOptions.DisableFormatting)));
}
