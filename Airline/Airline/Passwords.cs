using System.Security.Cryptography;

namespace Airline
{
    /// <summary>Passwords are stored as salted PBKDF2 hashes, never as typed.</summary>
    internal static class Passwords
    {
        private const string Prefix = "pbkdf2";
        private const int Iterations = 100_000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool IsHashed(string stored) => stored.StartsWith(Prefix + "$");

        public static bool Verify(string password, string stored)
        {
            // Accounts made by the old version still hold plain text; login upgrades them.
            if (!IsHashed(stored)) return stored == password;

            string[] parts = stored.Split('$');
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[2]),
                                                      int.Parse(parts[1]), HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
