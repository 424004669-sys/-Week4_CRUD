
using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class AuthRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4_CRUD_DB;Integrated Security=True;TrustServerCertificate=True;";

        public bool HasUsers()
        {
            using var con = new SqlConnection(connectionString);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Users", con);

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool CreateUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32);

            using var con = new SqlConnection(connectionString);

            string query = @"INSERT INTO dbo.Users
                (Username, Salt, Hash)
                VALUES (@Username, @Salt, @Hash)";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Username",
                SqlDbType.NVarChar, 50).Value = username;

            cmd.Parameters.Add("@Salt",
                SqlDbType.VarBinary, 16).Value = salt;

            cmd.Parameters.Add("@Hash",
                SqlDbType.VarBinary, 32).Value = hash;

            con.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        public bool Authenticate(string username, string password)
        {
            using var con = new SqlConnection(connectionString);

            string query = @"SELECT Salt, Hash
                FROM dbo.Users
                WHERE Username = @Username";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Username",
                SqlDbType.NVarChar, 50).Value = username;

            con.Open();

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return false;

            byte[] salt = (byte[])reader["Salt"];
            byte[] storedHash = (byte[])reader["Hash"];

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                storedHash, enteredHash);
        }
    }
}
