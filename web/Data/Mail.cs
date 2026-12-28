using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace Web.Data;

/// <summary>One-time 6-digit codes sent through Gmail: 10 minutes, five tries.</summary>
public static class Codes
{
    /// <summary>Emails a code and returns the token that identifies this request.</summary>
    public static async Task<string> Send(string email, string purpose, string payload)
    {
        var recent = Db.Rows("SELECT COUNT(*) AS Hour, COALESCE(SUM(Created > UTC_TIMESTAMP() - INTERVAL 60 SECOND), 0) AS Minute " +
                             "FROM email_codes WHERE Email = @e AND Created > UTC_TIMESTAMP() - INTERVAL 1 HOUR", ("@e", email))[0];
        if (recent["Minute"] != "0") throw new InvalidOperationException("Please wait a minute before asking for another code.");
        if (int.Parse(recent["Hour"]) >= 5) throw new InvalidOperationException("Too many codes for this email. Try again in an hour.");

        string code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        await Mail(email, "Your Grand Order Airline code",
            $"Your code is: {code}\n\nIt expires in 10 minutes. If you did not ask for it, ignore this email.");

        Db.Run("DELETE FROM email_codes WHERE Created < UTC_TIMESTAMP() - INTERVAL 1 DAY");
        Db.Run("INSERT INTO email_codes (Token, Email, Purpose, CodeHash, Payload, Created) VALUES (@t, @e, @p, @h, @d, UTC_TIMESTAMP())",
            ("@t", token), ("@e", email), ("@p", purpose), ("@h", Hash(code)), ("@d", payload));
        return token;
    }

    /// <summary>Returns the email and payload when the code is right, otherwise null.</summary>
    public static (string Email, string Payload)? Check(string token, string purpose, string code)
    {
        // Count the try first, so parallel requests cannot get extra guesses.
        int counted = Db.Run("UPDATE email_codes SET Tries = Tries + 1 WHERE Token = @t AND Purpose = @p AND Tries < 5 " +
                             "AND Created > UTC_TIMESTAMP() - INTERVAL 10 MINUTE", ("@t", token), ("@p", purpose));
        if (counted == 0) return null;

        var row = Db.Rows("SELECT Email, CodeHash, Payload FROM email_codes WHERE Token = @t", ("@t", token)).FirstOrDefault();
        if (row == null || row["CodeHash"] != Hash((code ?? "").Trim())) return null;

        Db.Run("DELETE FROM email_codes WHERE Email = @e AND Purpose = @p", ("@e", row["Email"]), ("@p", purpose));
        return (row["Email"], row["Payload"]);
    }

    private static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));

    /// <summary>Sends a notice about a booking. A mail problem never undoes the booking.</summary>
    public static async Task<bool> Notify(string to, string subject, string body)
    {
        if (string.IsNullOrEmpty(to) || !to.Contains('@')) return false;
        try
        {
            await Mail(to, subject, body);
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Booking email not sent: " + ex.Message);
            return false;
        }
    }

    private static async Task Mail(string to, string subject, string body)
    {
        string user = Environment.GetEnvironmentVariable("GMAIL_USER");
        string password = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD")?.Replace(" ", "");
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            throw new InvalidOperationException("Email sending is not set up on the server yet.");

        using var client = new SmtpClient(Environment.GetEnvironmentVariable("SMTP_HOST") ?? "smtp.gmail.com",
                                          int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT") ?? "587"))
        {
            EnableSsl = Environment.GetEnvironmentVariable("SMTP_SSL") != "false",
            Credentials = new NetworkCredential(user, password)
        };
        using var message = new MailMessage(new MailAddress(user, "Grand Order Airline"), new MailAddress(to))
        {
            Subject = subject,
            Body = body
        };
        try
        {
            await client.SendMailAsync(message).WaitAsync(TimeSpan.FromSeconds(20));
        }
        catch (Exception ex) when (ex is SmtpException or TimeoutException)
        {
            Console.Error.WriteLine(ex);
            throw new InvalidOperationException("The email could not be sent. Please try again later.");
        }
    }
}
