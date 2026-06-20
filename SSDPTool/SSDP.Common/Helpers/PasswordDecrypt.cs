using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Helpers
{
    public static class PasswordDecrypt
    {
        public static string DecryptPassword(string password)
        {
            string key = "tR7nR6wZHGjYMCuV"; // 16, 24, or 32 bytes for AES128, AES192, or AES256
            string iv = "initializationVc"; // 16 bytes IV for AES

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);
                aesAlg.Padding = PaddingMode.PKCS7;

                // Convert the base64 encoded encrypted text to bytes
                byte[] encryptedBytes = Convert.FromBase64String(password.Replace("@plus@", "+"));

                // Decryption
                using (ICryptoTransform decryptor = aesAlg.CreateDecryptor())
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    password = Encoding.UTF8.GetString(decryptedBytes);

                }
            }
            return password;
        }
    }
}
