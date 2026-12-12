
using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    internal class UserRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4DB;Trusted_Connection=True;TrustServerCertificate=True;";

        private byte[] GenerateHash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        public bool CreateUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = GenerateHash(password, salt);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query =
                    @"INSERT INTO dbo.Users (Username, Salt, Hash)
                      VALUES (@username, @salt, @hash)";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@username", SqlDbType.NVarChar, 50
                    ).Value = username;

                    command.Parameters.Add(
                        "@salt", SqlDbType.VarBinary, 16
                    ).Value = salt;

                    command.Parameters.Add(
                        "@hash", SqlDbType.VarBinary, 32
                    ).Value = hash;

                    connection.Open();
                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool VerifyLogin(string username, string password)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query =
                    @"SELECT Salt, Hash
                      FROM dbo.Users
                      WHERE Username = @username";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@username", SqlDbType.NVarChar, 50
                    ).Value = username;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        byte[] salt = (byte[])reader["Salt"];
                        byte[] storedHash = (byte[])reader["Hash"];

                        byte[] enteredHash =
                            GenerateHash(password, salt);

                        return CryptographicOperations.FixedTimeEquals(
                            enteredHash,
                            storedHash
                        );
                    }
                }
            }
        }
    }
}
