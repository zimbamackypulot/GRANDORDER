using System.Security.Cryptography;

namespace Airline
{
    /// <summary>A one-time 6-digit code: valid for 10 minutes and five tries.</summary>
    internal class EmailCode(string email, string purpose)
    {
        private string code = "";
        private DateTime expires;
        private DateTime sent;
        private int tries;

        public async Task Send()
        {
            int wait = 60 - (int)(DateTime.UtcNow - sent).TotalSeconds;
            if (wait > 0) throw new InvalidOperationException($"Please wait {wait} seconds before asking for another code.");

            string next = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            await Mailer.Send(email, $"Your {purpose} code",
                $"Your Grand Order Airline {purpose} code is: {next}\n\n" +
                "It expires in 10 minutes. If you did not ask for it, you can ignore this email.");

            code = next;
            sent = DateTime.UtcNow;
            expires = sent.AddMinutes(10);
            tries = 0;
        }

        /// <summary>Returns null when the code is right, otherwise what is wrong.</summary>
        public string? Check(string entered)
        {
            if (code.Length == 0) return "Ask for a code first.";
            if (DateTime.UtcNow > expires) return "That code has expired. Ask for a new one.";
            if (tries >= 5) return "Too many wrong tries. Ask for a new code.";
            if (entered.Trim() != code)
            {
                tries++;
                return "Wrong code. Please check your email.";
            }
            code = ""; // one use only
            return null;
        }
    }
}
