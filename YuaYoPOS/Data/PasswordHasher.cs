using System;
using System.Security.Cryptography;

namespace YuaYoPOS.Data
{
    public static class PasswordHasher
    {
        public const int Iterations = 600000;
        public static string Hash(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return BitConverter.ToString(kdf.GetBytes(32)).Replace("-", "");
        }
        public static string NewSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "");
        }
        public static byte[] DecodeHex(string hex)
        {
            if (hex == null || hex.Length % 2 != 0) throw new FormatException();
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
        public static bool Verify(string password, string salt, string expected, int iterations)
        {
            if (iterations < 120000 || iterations > 2000000 || salt == null || salt.Length != 32 || expected == null || expected.Length != 64) return false;
            try
            {
                byte[] a = DecodeHex(Hash(password, DecodeHex(salt), iterations)), b = DecodeHex(expected);
                int difference = 0;
                for (int i = 0; i < a.Length; i++) difference |= a[i] ^ b[i];
                return difference == 0;
            }
            catch (FormatException) { return false; }
            catch (OverflowException) { return false; }
        }
    }
}
