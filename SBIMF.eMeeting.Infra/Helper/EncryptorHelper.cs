using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper
{
    public class EncryptorHelper
    {
        private const string DefaultPassphrase = "J&!S!%}^<a@^*)R-m";

        public static string EncryptString(string plainText, string passPhrase = DefaultPassphrase)
        {
            using var aes = CreateAesProvider(Encoding.Default.GetBytes(passPhrase));
            byte[] sourceBytes = Encoding.ASCII.GetBytes(plainText);

            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(sourceBytes, 0, sourceBytes.Length);
            cs.FlushFinalBlock();

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string DecryptString(string encryptedBase64, string passPhrase = DefaultPassphrase)
        {
            using var aes = CreateAesProvider(Encoding.Default.GetBytes(passPhrase));
            byte[] encryptedBytes = Convert.FromBase64String(encryptedBase64);

            using var ms = new MemoryStream(encryptedBytes);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            return new StreamReader(cs).ReadToEnd();
        }

        private static Aes CreateAesProvider(byte[] key)
        {
            var aes = Aes.Create(); // replaces AesCryptoServiceProvider
            aes.BlockSize = 128;
            aes.KeySize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.IV = new byte[16]; // all zeros, as in original code
            aes.Key = GetKey(key, aes);
            return aes;
        }

        private static byte[] GetKey(byte[] suggestedKey, SymmetricAlgorithm algorithm)
        {
            List<byte> keyList = new();
            for (int i = 0; i < algorithm.LegalKeySizes[0].MinSize; i += 8)
            {
                keyList.Add(suggestedKey[(i / 8) % suggestedKey.Length]);
            }
            return keyList.ToArray();
        }



    }
}
