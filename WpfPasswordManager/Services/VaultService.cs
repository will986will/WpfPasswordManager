using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using WpfPasswordManager.Model;

namespace WpfPasswordManager.Services
{
    public class VaultService
    {
        private readonly DatabaseService _database;

        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int KdfIterations = 600_000;

        // Holds the vault encryption key while unlocked.
        private byte[]? _vaultKey;

        public bool IsUnlocked => _vaultKey != null;

        public VaultService(DatabaseService database)
        {
            _database = database;
        }

        // Only use this when passing the key to your
        // existing repository within the same application.
        internal byte[] GetVaultKey()
        {
            if (_vaultKey == null)
            {
                throw new InvalidOperationException("The vault is currently locked.");
            }

            return _vaultKey;
        }
        public async Task<bool> CheckForVault()
        {
            await using var connection =
                _database.CreateConnection();

            await connection.OpenAsync();

            await using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    SchemaVersion
                FROM VaultMetadata
                WHERE Id = 1;
                """;

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return false;
            }

            return true;
        }
        public async Task CreateVault(string masterPassword)
        {
            if (IsUnlocked)
            {
                throw new InvalidOperationException("The vault is already unlocked.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] vaultKey = RandomNumberGenerator.GetBytes(KeySize);

            byte[] passwordKey = EncryptionService.DeriveKey(
                masterPassword,
                salt,
                KdfIterations);

            try
            {
                // Encrypt the vault key using the password-derived key.
                EncryptedData encryptedKey = EncryptionService.Encrypt(vaultKey, passwordKey);

                await using var connection = _database.CreateConnection();
                await connection.OpenAsync();

                // Ensure a vault hasn't already been created.
                await using (var checkCommand = connection.CreateCommand())
                {
                    checkCommand.CommandText =
                        "SELECT COUNT(*) FROM VaultMetadata;";

                    long count = (long)(await checkCommand.ExecuteScalarAsync())!;

                    if (count > 0)
                        throw new InvalidOperationException(
                            "A vault has already been created.");
                }
                byte[] json = JsonSerializer.SerializeToUtf8Bytes(masterPassword);

                var encrypted = EncryptionService.Encrypt(json, vaultKey);

                CryptographicOperations.ZeroMemory(json);

                await using var command = connection.CreateCommand();

                command.CommandText = """
                    INSERT INTO VaultMetadata
                    (
                        Id,
                        SchemaVersion,
                        KdfAlgorithm,
                        KdfSalt,
                        KdfIterations,
                        VerificationNonce,
                        VerificationCiphertext,
                        VerificationTag
                    )
                    VALUES
                    (
                        1,
                        1,
                        'PBKDF2-SHA256',
                        $salt,
                        $iterations,
                        $nonce,
                        $ciphertext,
                        $tag
                    );
                    """;

                command.Parameters.AddWithValue("$salt", salt);
                command.Parameters.AddWithValue("$iterations", KdfIterations);
                command.Parameters.AddWithValue("$nonce", encryptedKey.Nonce);
                command.Parameters.AddWithValue("$ciphertext", encryptedKey.Ciphertext);
                command.Parameters.AddWithValue("$tag", encryptedKey.Tag);

                await command.ExecuteNonQueryAsync();

                // Keep the vault key in memory while unlocked.
                _vaultKey = vaultKey;
                vaultKey = [];
            }
            finally
            {
                CryptographicOperations.ZeroMemory(passwordKey);
                CryptographicOperations.ZeroMemory(vaultKey);
            }
        }
        public async Task<bool> UnlockVault(string masterPassword)
        {
            if (string.IsNullOrWhiteSpace(masterPassword))
            {
                return false;
            }

            if (IsUnlocked)
            {
                return true;
            }

            await using var connection = _database.CreateConnection();
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    KdfSalt,
                    KdfIterations,
                    VerificationNonce,
                    VerificationCiphertext,
                    VerificationTag
                FROM VaultMetadata
                WHERE Id = 1;
                """;

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                throw new InvalidOperationException(
                    "No vault has been created.");

            byte[] salt = (byte[])reader["KdfSalt"];
            int iterations = Convert.ToInt32(reader["KdfIterations"]);

            var encryptedKey = new EncryptedData
            {
                Nonce = (byte[])reader["VerificationNonce"],
                Ciphertext = (byte[])reader["VerificationCiphertext"],
                Tag = (byte[])reader["VerificationTag"]
            };

            byte[] passwordKey = EncryptionService.DeriveKey(masterPassword, salt, iterations);

            try
            {

                // A wrong password causes AES-GCM authentication to fail.
                byte[] decryptedKey = EncryptionService.Decrypt(encryptedKey, passwordKey);

                if (decryptedKey.Length != KeySize)
                {
                    CryptographicOperations.ZeroMemory(decryptedKey);
                    return false;
                }

                _vaultKey = decryptedKey;
                return true;
            }
            catch (CryptographicException)
            {
                // Incorrect master password, or corrupted metadata.
                return false;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(passwordKey);
            }
        }
        public void LockVault()
        {
            if (_vaultKey == null)
            {
                return;
            }

            CryptographicOperations.ZeroMemory(_vaultKey);
            _vaultKey = null;
        }
        public async Task ChangeMasterPasswordAsync(string newMasterPassword)
        {
            if (!IsUnlocked)
            {
                throw new InvalidOperationException("Unlock the vault before changing its password.");
            }

            if (string.IsNullOrWhiteSpace(newMasterPassword))
            {
                throw new ArgumentException("A new master password is required.");
            }

            byte[] newSalt =
                RandomNumberGenerator.GetBytes(SaltSize);

            byte[] newPasswordKey = EncryptionService.DeriveKey(
                newMasterPassword,
                newSalt,
                KdfIterations);

            try
            {
                // Re-encrypt the existing vault key.
                EncryptedData encryptedKey = EncryptionService.Encrypt(_vaultKey!, newPasswordKey);

                await using var connection = _database.CreateConnection();
                await connection.OpenAsync();

                await using var command = connection.CreateCommand();

                command.CommandText = """
                    UPDATE VaultMetadata
                    SET
                        KdfAlgorithm = 'PBKDF2-SHA256',
                        KdfSalt = $salt,
                        KdfIterations = $iterations,
                        VerificationNonce = $nonce,
                        VerificationCiphertext = $ciphertext,
                        VerificationTag = $tag
                    WHERE Id = 1;
                    """;

                command.Parameters.AddWithValue("$salt", newSalt);
                command.Parameters.AddWithValue("$iterations", KdfIterations);
                command.Parameters.AddWithValue("$nonce", encryptedKey.Nonce);
                command.Parameters.AddWithValue("$ciphertext", encryptedKey.Ciphertext);
                command.Parameters.AddWithValue("$tag", encryptedKey.Tag);

                int rowsUpdated = await command.ExecuteNonQueryAsync();

                if (rowsUpdated != 1)
                {
                    throw new InvalidOperationException("Could not update the vault password.");
                }
            }
            finally
            {
                CryptographicOperations.ZeroMemory(newPasswordKey);
            }
        }
    }
}
