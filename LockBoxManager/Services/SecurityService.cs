using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace LockBoxManager.Services
{
    public static class SecurityService
    {
        private const int KeySize = 256;
        private const int Iterations = 10000;

        public static string Encrypt(string plainText, string masterPassword, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            using (var deriveBytes = new Rfc2898DeriveBytes(masterPassword, saltBytes, Iterations))
            {
                byte[] key = deriveBytes.GetBytes(KeySize / 8);
                byte[] iv = deriveBytes.GetBytes(16);

                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;

                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(plainBytes, 0, plainBytes.Length);
                            cs.FlushFinalBlock();
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        public static string Decrypt(string cipherText, string masterPassword, string salt)
        {
            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);

                using (var deriveBytes = new Rfc2898DeriveBytes(masterPassword, saltBytes, Iterations))
                {
                    byte[] key = deriveBytes.GetBytes(KeySize / 8);
                    byte[] iv = deriveBytes.GetBytes(16);

                    using (var aes = Aes.Create())
                    {
                        aes.Key = key;
                        aes.IV = iv;

                        using (var ms = new MemoryStream())
                        {
                            using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                            {
                                cs.Write(cipherBytes, 0, cipherBytes.Length);
                                cs.FlushFinalBlock();
                            }
                            return Encoding.UTF8.GetString(ms.ToArray());
                        }
                    }
                }
            }
            catch
            {
                return null; // Decryption failed (wrong password)
            }
        }

        public static string GenerateSalt()
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }
    }
}
