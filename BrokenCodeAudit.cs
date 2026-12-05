
using System;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class BrokenCodeAudit
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4_Audit_DB;Integrated Security=True;TrustServerCertificate=True;";

        // Defect 1: Apostrophe handling
        public void TestApostrophe()
        {
            string name = "O'Brien";

            using var con = new SqlConnection(connectionString);
            con.Open();

            string query = $"INSERT INTO Students " +
                $"(FullName, Course, YearLevel) " +
                $"VALUES ('{name}', 'BSIT', 1)";

            using var cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }

        // Defect 2: Nonnumeric input
        public void TestNonNumeric()
        {
            string input = "abc";
            int year = int.Parse(input);
        }

        // Defect 3: Out-of-range year
        public void TestOutOfRange()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            string query = "INSERT INTO Students " +
                "(FullName, Course, YearLevel) " +
                "VALUES ('Sample Student', 'BSIT', 9)";

            using var cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }

        // Defect 4: Missing WHERE clause
        public int TestUnsafeUpdate()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            string query = "UPDATE Students SET Course = 'BSCS'";

            using var cmd = new SqlCommand(query, con);
            return cmd.ExecuteNonQuery();
        }
    }
}
