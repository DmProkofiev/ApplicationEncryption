using Sodium;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationEncryption.ViewModel
{
    public static class CryptoService
    {
        public static async Task EncryptFileAsync(string inputPath, string outputPath, string password)
        {
            await Task.Run(() =>
            {
                try
                {
                    byte[] data = File.ReadAllBytes(inputPath);

                    int saltSize = 12;
                    int nonceSize = 24;

                    byte[] saltBytes = SodiumCore.GetRandomBytes(saltSize);
                    string saltString = Convert.ToBase64String(saltBytes);
                    byte[] nonce = SodiumCore.GetRandomBytes(nonceSize);

                    byte[] key = PasswordHash.ArgonHashBinary(
                        password: password,
                        salt: saltString,
                        limit: PasswordHash.StrengthArgon.Moderate,
                        outputLength: 32L
                    );

                    byte[] encrypted = SecretBox.Create(message: data, nonce: nonce, key: key);

                    using (var fs = new FileStream(outputPath, FileMode.Create))
                    {
                        fs.Write(saltBytes, 0, saltBytes.Length);  // 12 байт
                        fs.Write(nonce, 0, nonce.Length);          // 24 байта
                        fs.Write(encrypted, 0, encrypted.Length);  // зашифрованные данные
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка шифрования: {ex.Message}");
                }
            });
        }
        public static async Task DecryptFileAsync(string inputPath, string outputPath, string password)
        {
            await Task.Run(() =>
            {
                try
                {
                    byte[] fileData = File.ReadAllBytes(inputPath);

                    int[] possibleSaltSizes = { 12, 16 };
                    int nonceSize = 24;

                    foreach (int saltSize in possibleSaltSizes)
                    {
                        int headerSize = saltSize + nonceSize;

                        if (fileData.Length < headerSize)
                        {
                            continue; 
                        }

                        try
                        {
                            byte[] saltBytes = new byte[saltSize];
                            byte[] nonce = new byte[nonceSize];
                            byte[] encrypted = new byte[fileData.Length - headerSize];

                            Buffer.BlockCopy(fileData, 0, saltBytes, 0, saltSize);
                            Buffer.BlockCopy(fileData, saltSize, nonce, 0, nonceSize);
                            Buffer.BlockCopy(fileData, headerSize, encrypted, 0, encrypted.Length);

                            string saltString = Convert.ToBase64String(saltBytes);

                            byte[] key = PasswordHash.ArgonHashBinary(
                                password: password,
                                salt: saltString,
                                limit: PasswordHash.StrengthArgon.Moderate,
                                outputLength: 32L
                            );

                            byte[] decrypted = SecretBox.Open(encrypted, nonce, key);

                            if (decrypted != null && decrypted.Length > 0)
                            {
                                File.WriteAllBytes(outputPath, decrypted);
                                return; 
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    throw new Exception("Не удалось дешифровать файл. Проверьте пароль и формат файла.");
                }
                catch (Exception ex)
                {
                    throw new Exception($"Ошибка дешифрования: {ex.Message}");
                }
            });
        }
    }

}
