/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        21-MAR-2023         Initial.

    Dinesh Kumar M                      24-Dec-2024         Modified Hex Converts method for Encryption and Added Logs for Encrypt, Decrypt Errors.

    BharatiSenthil Kumar.C,             31-Jan-2025         Implement Appsettings Encryption.
    Dinesh Kumar M

--------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace DAL_ADS.AES_Service
{
    public class AESEncrypt : IDisposable
    {
        Aes aes;
        ICryptoTransform encryptor;
        ICryptoTransform decryptor;
        byte[]? encryptedData;
        string? decryptedData;
        string token;
        private bool disposedValue;

        /// <summary>
        /// Method <c>GenerateRandomKey</c> Generates 32 Byte AES Random Key and returns as Base64EncodedString.
        /// </summary>
        /// <returns>
        /// 32 Byte AES Random Key as Base64EncodedString
        /// </returns>
        public static string GenerateRandomKey()
        {
            using (Aes aesAlgorithm = Aes.Create())
            {
                aesAlgorithm.KeySize = 256;
                aesAlgorithm.GenerateKey();

                string keyBase64 = Convert.ToBase64String(aesAlgorithm.Key);
                return keyBase64;
            }
        }

        public AESEncrypt(string ENCRYPTION_KEY, string Token)
        {
            if (!string.IsNullOrEmpty(ENCRYPTION_KEY) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                aes = Aes.Create();
                aes.Key = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[0]);
                aes.IV = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[1]);
                encryptor = aes.CreateEncryptor();
                decryptor = aes.CreateDecryptor();
            }
            else
                throw new ArgumentException("Encryption key Or Token cannot be empty or null.");
        }

        public string ToEnc(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter sw = new StreamWriter(cs))
                            {
                                sw.Write(inputString);
                            }
                        }
                        encryptedData = ms.ToArray();
                    }

                    // Convert the encrypted byte array to a hex string
                    String encryptedValue = Convert.ToHexString(encryptedData);
                    // Regular expression to match hex characters
                    string pattern = @"^[0-9A-Fa-f]+$";
                    bool isHex = Regex.IsMatch(encryptedValue, pattern);

                    if (!isHex)
                    {
                        throw new Exception("UNAUTHORIZED : Includes characters that are not valid in hexadecimal during encryption. Plain value : " + inputString + " , Encrypted value : " + encryptedValue);
                    }
                    return encryptedValue;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLogForDec(ex, token, inputString);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }


        /// <summary>
        /// Method <c>EncToBase64</c> Encrypts the given string and returns as Base64EncodedString.
        /// </summary>
        /// <returns>
        /// Base64EncodedString
        /// </returns>
        public string EncToBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    MemoryStream ms = new MemoryStream();
                    CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(inputString);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                throw new Exception("UNAUTHORIZED", ex);
            }

        }

        public string ToDec(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromHexString(inputString);
                    using (MemoryStream ms = new MemoryStream(cipher))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                decryptedData = sr.ReadToEnd();
                            }
                        }
                    }
                    return decryptedData;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLogForDec(ex, token, inputString);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }


        /// <summary>
        /// Method <c>DecFromBase64</c> Decrypts the given Base64EncodedString string and retuns as string.
        /// (<paramref name="inputString"/>).
        /// </summary>
        /// <param name="inputString">
        /// Encrypted Text as Base64EncodedString
        /// </param>
        public string DecFromBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromBase64String(inputString);
                    MemoryStream ms = new MemoryStream(cipher);
                    CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        decryptedData = sr.ReadToEnd();
                    }
                    return decryptedData;
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (aes != null)
                    {
                        aes.Dispose();
                    }
                }
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public static string getEncryptKey(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
        public static (string browserPublicKey, string apiPrivateKey) getPIIKeys(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return (StaticValues.browserPublicKey.FirstOrDefault(x => x.Key == token).Value, StaticValues.apiPrivateKey.FirstOrDefault(x => x.Key == token).Value);
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
    }
}
