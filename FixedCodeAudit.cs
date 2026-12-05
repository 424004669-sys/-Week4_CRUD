
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class FixedCodeAudit
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4_Audit_DB;Integrated Security=True;TrustServerCertificate=True;";

        // FIX 1: Use typed SQL parameters
        public int TestApostrophe()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            string query = @"INSERT INTO dbo.Students
                (FullName, Course, YearLevel)
                VALUES (@FullName, @Course, @YearLevel)";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@FullName",
                SqlDbType.NVarChar, 100).Value = "O'Brien";

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = "BSIT";

            cmd.Parameters.Add("@YearLevel",
                SqlDbType.Int).Value = 1;

            return cmd.ExecuteNonQuery();
        }

        // FIX 2: Validate numeric input
        public string TestNonNumeric()
        {
            string input = "abc";

            if (!int.TryParse(input, out int year))
            {
                return "Invalid input. Please enter a numeric year level.";
            }

            return "Valid numeric input.";
        }

        // FIX 3: Validate allowed year range
        public string TestOutOfRange()
        {
            int year = 9;

            if (year < 1 || year > 4)
            {
                return "Year level must be between 1 and 4.";
            }

            return "Valid year level.";
        }

        // FIX 4: Update only the selected ID
        public int TestSafeUpdate()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            string query = @"UPDATE dbo.Students
                SET Course = @Course
                WHERE StudentId = @StudentId";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = "BSCS";

            cmd.Parameters.Add("@StudentId",
                SqlDbType.Int).Value = 1;

            return cmd.ExecuteNonQuery();
        }
    }
}
