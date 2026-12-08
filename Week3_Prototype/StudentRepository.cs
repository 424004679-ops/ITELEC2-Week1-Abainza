
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    internal class StudentRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4DB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DataTable GetAllStudents()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT StudentId, FullName, Course, YearLevel FROM Students";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public void AddStudent(string name, string course, int year)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Students (FullName, Course, YearLevel) VALUES (@name, @course, @year)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                    command.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@year", SqlDbType.Int).Value = year;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateStudent(int id, string name, string course, int year)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Students SET FullName=@name, Course=@course, YearLevel=@year WHERE StudentId=@id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
                    command.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = course;
                    command.Parameters.Add("@year", SqlDbType.Int).Value = year;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteStudent(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId=@id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}

