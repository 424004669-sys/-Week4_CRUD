
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class StudentRepository
    {
        private readonly string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=Week4_CRUD_DB;Integrated Security=True;TrustServerCertificate=True;";
        
        // CREATE - Add student
        public bool Add(Student student)
        {
            using var con = new SqlConnection(connectionString);

            string query = @"INSERT INTO dbo.Students
                (FullName, Course, YearLevel)
                VALUES (@FullName, @Course, @YearLevel)";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@FullName",
                SqlDbType.NVarChar, 100).Value = student.FullName;

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = student.Course;

            cmd.Parameters.Add("@YearLevel",
                SqlDbType.Int).Value = student.YearLevel;

            con.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // READ - Get all students
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using var con = new SqlConnection(connectionString);

            string query = @"SELECT StudentId, FullName,
                Course, YearLevel FROM dbo.Students
                ORDER BY StudentId";

            using var cmd = new SqlCommand(query, con);

            con.Open();

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Course = reader.GetString(2),
                    YearLevel = reader.GetInt32(3)
                });
            }

            return students;
        }

        // UPDATE - Update selected student
        public bool Update(Student student)
        {
            using var con = new SqlConnection(connectionString);

            string query = @"UPDATE dbo.Students
                SET FullName = @FullName,
                    Course = @Course,
                    YearLevel = @YearLevel
                WHERE StudentId = @StudentId";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@FullName",
                SqlDbType.NVarChar, 100).Value = student.FullName;

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = student.Course;

            cmd.Parameters.Add("@YearLevel",
                SqlDbType.Int).Value = student.YearLevel;

            cmd.Parameters.Add("@StudentId",
                SqlDbType.Int).Value = student.StudentId;

            con.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // DELETE - Delete selected student
        public bool Delete(int studentId)
        {
            using var con = new SqlConnection(connectionString);

            string query = @"DELETE FROM dbo.Students
                WHERE StudentId = @StudentId";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@StudentId",
                SqlDbType.Int).Value = studentId;

            con.Open();

            return cmd.ExecuteNonQuery() == 1;
        }
    }
}
