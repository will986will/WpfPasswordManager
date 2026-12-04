using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using WpfPasswordManager.Model;

namespace WpfPasswordManager.Services
{
    public class EncryptionService
    {
        private const int KeySize = 32;   // 256-bit key
        private const int NonceSize = 12;
        private const int TagSize = 16;

        public static byte[] DeriveKey(
            string masterPassword,
            byte[] salt,
            int iterations = 600_000)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                masterPassword,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                KeySize);
        }

        public static EncryptedData Encrypt(
            byte[] plaintext,
            byte[] key)
        {
            byte[] nonce = RandomNumberGenerator.GetBytes(
                NonceSize);

            byte[] ciphertext = new byte[plaintext.Length];
            byte[] tag = new byte[TagSize];

            using var aes = new AesGcm(key, TagSize);

            aes.Encrypt(
                nonce,
                plaintext,
                ciphertext,
                tag);

            return new EncryptedData
            {
                Ciphertext = ciphertext,
                Nonce = nonce,
                Tag = tag
            };
        }

        public static byte[] Decrypt(
            EncryptedData payload,
            byte[] key)
        {
            byte[] plaintext = new byte[
                payload.Ciphertext.Length];

            using var aes = new AesGcm(key, TagSize);

            aes.Decrypt(
                payload.Nonce,
                payload.Ciphertext,
                payload.Tag,
                plaintext);

            return plaintext;
        }
    }
}
