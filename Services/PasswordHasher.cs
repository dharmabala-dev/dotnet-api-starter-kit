using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace ApiStarterX.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string plain)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            var subkey = KeyDerivation.Pbkdf2(plain, salt, KeyDerivationPrf.HMACSHA256, 10000, 32);
            var outputBytes = new byte[49];
            Buffer.BlockCopy(salt, 0, outputBytes, 1, 16);
            Buffer.BlockCopy(subkey, 0, outputBytes, 17, 32);
            return Convert.ToBase64String(outputBytes);
        }

        public bool Verify(string plain, string hash)
        {
            try
            {
                var bytes = Convert.FromBase64String(hash);
                var salt = new byte[16];
                Buffer.BlockCopy(bytes, 1, salt, 0, 16);
                var expectedSubkey = new byte[32];
                Buffer.BlockCopy(bytes, 17, expectedSubkey, 0, 32);
                var actualSubkey = KeyDerivation.Pbkdf2(plain, salt, KeyDerivationPrf.HMACSHA256, 10000, 32);
                return CryptographicOperations.FixedTimeEquals(actualSubkey, expectedSubkey);
            }
            catch
            {
                return false;
            }
        }
    }
}
