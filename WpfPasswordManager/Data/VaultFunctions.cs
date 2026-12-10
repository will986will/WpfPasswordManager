using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using WpfPasswordManager.Model;
using WpfPasswordManager.Services;

namespace WpfPasswordManager.Data
{
    public class VaultFunctions
    {
        private readonly DatabaseService _database;
        private readonly byte[] _key;

        public VaultFunctions(
            DatabaseService database,
            byte[] key)
        {
            _database = database;
            _key = key;
        }

        public async Task<VaultMetadata?> CheckForMasterPassword()
        {
            await using var connection =
                _database.CreateConnection();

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
                return null;

            var payload = new EncryptedData
            {
                Ciphertext = (byte[])reader["EncryptedPassword"],
                Nonce = (byte[])reader["Nonce"],
                Tag = (byte[])reader["AuthTag"]
            };
            
            return new VaultMetadata
            {
                Id = 1,
                SchemaVersion = (int)reader["SchemaVersion"],
                KdfAlgorithm = (string)reader["KdfAlgorithm"],
                KdfSalt = (byte[])reader["KdfSalt"],
                KdfIterations = (int)reader["KdfIterations"],
                VerificationNonce = (byte[])reader["VerificationNonce"],
                VerificationCiphertext = (byte[])reader["VerificationCiphertext"],
                VerificationTag = (byte[])reader["VerificationTag"]
            };
        }

        public async Task<long> AddCredentialAsync(
            CredentialData credential)
        {
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(
                credential);

            var encrypted = EncryptionService.Encrypt(
                json, _key);

            CryptographicOperations.ZeroMemory(json);

            string now = DateTimeOffset.UtcNow.ToString("O");

            await using var connection =
                _database.CreateConnection();

            await connection.OpenAsync();

            await using var command = connection.CreateCommand();

            command.CommandText = """
            INSERT INTO Credentials
                (EncryptedData, Nonce, AuthTag,
                 CreatedAt, UpdatedAt)
            VALUES
                ($data, $nonce, $tag, $created, $updated);

            SELECT last_insert_rowid();
            """;

            command.Parameters.AddWithValue(
                "$data", encrypted.Ciphertext);

            command.Parameters.AddWithValue(
                "$nonce", encrypted.Nonce);

            command.Parameters.AddWithValue(
                "$tag", encrypted.Tag);

            command.Parameters.AddWithValue(
                "$created", now);

            command.Parameters.AddWithValue(
                "$updated", now);

            long id = (long)await command.ExecuteScalarAsync()!;

            return id;
        }
        
        public async Task<CredentialData?> GetCredentialAsync(long credentialId)
        {
            await using var connection =
                _database.CreateConnection();

            await connection.OpenAsync();

            await using var command = connection.CreateCommand();

            command.CommandText = """
            SELECT EncryptedData, Nonce, AuthTag
            FROM Credentials
            WHERE CredentialId = $id;
            """;

            command.Parameters.AddWithValue("$id", credentialId);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var payload = new EncryptedData
            {
                Ciphertext = (byte[])reader["EncryptedData"],
                Nonce = (byte[])reader["Nonce"],
                Tag = (byte[])reader["AuthTag"]
            };

            byte[] plaintext = EncryptionService.Decrypt(payload, _key);

            try
            {
                return JsonSerializer.Deserialize<CredentialData>(
                    plaintext);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plaintext);
            }
        }
    }

}
