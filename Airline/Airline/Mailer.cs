using System.Net;
using System.Net.Mail;

namespace Airline
{
    /// <summary>Sends email using the account written in email.txt next to the .exe.</summary>
    internal static class Mailer
    {
        public static readonly string SettingsFile = Path.Combine(AppContext.BaseDirectory, "email.txt");

        private const string Template =
            "# Gmail account that SENDS the codes.\r\n" +
            "# Use an App Password, not your normal password:\r\n" +
            "#   1. Turn on 2-Step Verification in your Google Account.\r\n" +
            "#   2. Open https://myaccount.google.com/apppasswords and create one.\r\n" +
            "#   3. Fill in the two lines below, then save this file.\r\n" +
            "user=\r\n" +
            "password=\r\n";

        public static async Task Send(string to, string subject, string body)
        {
            var settings = Read();
            string user = settings.GetValueOrDefault("user", "");
            // Google shows app passwords in groups of four; the spaces are not part of it.
            string password = settings.GetValueOrDefault("password", "").Replace(" ", "");
            string host = settings.GetValueOrDefault("host", "smtp.gmail.com");
            int port = int.TryParse(settings.GetValueOrDefault("port"), out int p) ? p : 587;
            bool ssl = settings.GetValueOrDefault("ssl", "true") != "false";

            if (user.Length == 0 || password.Length == 0)
                throw new InvalidOperationException("Email sending is not set up yet.\n\nFill in this file:\n" + SettingsFile);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = ssl,
                Credentials = new NetworkCredential(user, password),
                Timeout = 20000
            };
            using var message = new MailMessage(new MailAddress(user, "Grand Order Airline"), new MailAddress(to))
            {
                Subject = subject,
                Body = body
            };
            await Task.Run(() => client.Send(message));
        }

        /// <summary>Creates the empty settings file so there is something to fill in.</summary>
        public static void EnsureSettingsFile()
        {
            try
            {
                if (!File.Exists(SettingsFile)) File.WriteAllText(SettingsFile, Template);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static Dictionary<string, string> Read()
        {
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(SettingsFile)) return settings;

            foreach (string line in File.ReadAllLines(SettingsFile))
            {
                int equals = line.IndexOf('=');
                if (equals > 0 && !line.TrimStart().StartsWith('#'))
                    settings[line[..equals].Trim()] = line[(equals + 1)..].Trim();
            }
            return settings;
        }
    }
}
