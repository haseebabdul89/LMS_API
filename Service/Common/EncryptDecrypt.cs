using System.Security.Cryptography;
using System.Text;
using static Service.Enum.ConfigurationEnums;

namespace Service.Common
{
    public class EncryptDecrypt
    {

        static readonly char[] padding = { '=' };
        public static string ComputeHash(string plainText, HashName hashName)
        {
            string salt = "^'d@|fAtEV!dW@BM6m8)(jlo9jnjk:zpCQyQ4j?eS6'WN/d0S@|fk&3B.YvEn'It^F{I[zyvP%W4a5#|";
            if (!string.IsNullOrEmpty(plainText))
            {
                byte[] plainTextBytes = ASCIIEncoding.ASCII.GetBytes(plainText);
                byte[] plainTextWithSaltBytes = null;
                byte[] saltBytes;
                if (!string.IsNullOrEmpty(salt))
                {
                    saltBytes = ASCIIEncoding.ASCII.GetBytes(salt);
                    plainTextWithSaltBytes =
                        new byte[plainTextBytes.Length + saltBytes.Length];
                }
                else
                {
                    int minSaltSize = 4;
                    int maxSaltSize = 8;
                    Random random = new Random();
                    int saltSize = random.Next(minSaltSize, maxSaltSize);
                    saltBytes = new byte[saltSize];
                    RNGCryptoServiceProvider rngCryptoServiceProvider =
                                new RNGCryptoServiceProvider();
                    rngCryptoServiceProvider.GetNonZeroBytes(saltBytes);
                }
                for (int i = 0; i < plainTextBytes.Length; i++)
                {
                    plainTextWithSaltBytes[i] = plainTextBytes[i];
                }
                for (int i = 0; i < saltBytes.Length; i++)
                {
                    plainTextWithSaltBytes[plainTextBytes.Length + i] =
                                        saltBytes[i];
                }
                HashAlgorithm hash = null;
                switch (hashName)
                {
                    case HashName.SHA1:
                        hash = new SHA1Managed();
                        break;
                    case HashName.SHA256:
                        hash = new SHA256Managed();
                        break;
                    case HashName.SHA384:
                        hash = new SHA384Managed();
                        break;
                    case HashName.SHA512:
                        hash = new SHA512Managed();
                        break;
                    case HashName.MD5:
                        hash = new MD5CryptoServiceProvider();
                        break;
                }
                byte[] hashBytes = hash.ComputeHash(plainTextWithSaltBytes);
                byte[] hashWithSaltBytes =
                    new byte[hashBytes.Length + saltBytes.Length];
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    hashWithSaltBytes[i] = hashBytes[i];
                }
                for (int i = 0; i < saltBytes.Length; i++)
                {
                    hashWithSaltBytes[hashBytes.Length + i] = saltBytes[i];
                }
                string hashValue = Convert.ToBase64String(hashWithSaltBytes);
                return hashValue;
            }
            return string.Empty;
        }

        public static string EncryptString(string plainText)
        {
            {
                byte[] iv = new byte[16];
                byte[] array;
                string key = "WN/d0S@|fk&3B.YvEn'It^F{I[zyvP#|";
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key);
                    aes.IV = iv;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.Mode = CipherMode.CBC;

                    ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                            {
                                streamWriter.Write(plainText);
                            }

                            array = memoryStream.ToArray();
                        }
                    }
                    string returnValue = System.Convert.ToBase64String(array).TrimEnd(padding).Replace('+', '-').Replace('/', '_');
                    return returnValue;





                }

            }


        }
        public static string DecryptString(string cipherText)
        {
            byte[] iv = new byte[16];
            string inputstring = cipherText.Replace('_', '/').Replace('-', '+'); switch (cipherText.Length % 4)
            {
                case 2: inputstring += "=="; break;
                case 3: inputstring += "="; break;
            }
            byte[] buffer = Convert.FromBase64String(inputstring);
            string key = "WN/d0S@|fk&3B.YvEn'It^F{I[zyvP#|";

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}
