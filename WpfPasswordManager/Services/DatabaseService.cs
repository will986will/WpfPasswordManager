using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;

namespace WpfPasswordManager.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string databasePath)
        {
            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath,
                ForeignKeys = true
            }.ToString();
        }

        public SqliteConnection CreateConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        public async Task InitialiseAsync()
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync();

            var sql = """
            CREATE TABLE IF NOT EXISTS MasterPassword (
                Id INTEGER PRIMARY KEY CHECK (Id = 1),
                EncryptedPassword BLOB NOT NULL,
                Nonce BLOB NOT NULL,
                AuthTag BLOB NOT NULL
            );

            CREATE TABLE IF NOT EXISTS VaultMetadata (
                Id INTEGER PRIMARY KEY CHECK (Id = 1),
                SchemaVersion INTEGER NOT NULL,
                KdfAlgorithm TEXT NOT NULL,
                KdfSalt BLOB NOT NULL,
                KdfIterations INTEGER NOT NULL,
                VerificationNonce BLOB NOT NULL,
                VerificationCiphertext BLOB NOT NULL,
                VerificationTag BLOB NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Credentials (
                CredentialId INTEGER PRIMARY KEY,
                Website TEXT NOT NULL,
                EncryptedData BLOB NOT NULL,
                Nonce BLOB NOT NULL,
                AuthTag BLOB NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS PasswordHistory (
                HistoryId INTEGER PRIMARY KEY,
                CredentialId INTEGER NOT NULL,
                EncryptedPassword BLOB NOT NULL,
                Nonce BLOB NOT NULL,
                AuthTag BLOB NOT NULL,
                ChangedAt TEXT NOT NULL,

                FOREIGN KEY (CredentialId)
                    REFERENCES Credentials(CredentialId)
                    ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS
                IX_PasswordHistory_CredentialId
            ON PasswordHistory(CredentialId);
            """;

            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            await command.ExecuteNonQueryAsync();
        }
    }
}
