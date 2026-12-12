
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class ReportsForm : Form
    {
        private readonly string signedInUsername;

        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4DB;Trusted_Connection=True;TrustServerCertificate=True;";

        public ReportsForm(string username)
        {
            InitializeComponent();

            signedInUsername = username;
        }

        private void lblReportsTitle_Click(object? sender, EventArgs e)
        {
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            DashboardForm dashboard =
                new DashboardForm(signedInUsername);

            dashboard.Show();
            this.Hide();
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
        }

        private string EscapeCSV(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void btnExportCSV_Click(object? sender, EventArgs e)
        {
            try
            {
                string documentsFolder =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments);

                string filePath = Path.Combine(
                    documentsFolder,
                    "StudentRecordsReport.csv");

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "SELECT StudentId, FullName, Course, YearLevel FROM dbo.Students";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    using (StreamWriter writer =
                        new StreamWriter(filePath, false, Encoding.UTF8))
                    {
                        writer.WriteLine(
                            "Student ID,Full Name,Course,Year Level");

                        while (reader.Read())
                        {
                            string fullName =
                                reader["FullName"].ToString() ?? "";

                            string course =
                                reader["Course"].ToString() ?? "";

                            writer.WriteLine(
                                $"{reader["StudentId"]}," +
                                $"{EscapeCSV(fullName)}," +
                                $"{EscapeCSV(course)}," +
                                $"{reader["YearLevel"]}");
                        }
                    }
                }

                MessageBox.Show(
                    "Student report exported successfully!\n\n" +
                    "Saved in:\n" + filePath,
                    "Export Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(
                    "Access denied. Please check folder permissions.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                MessageBox.Show(
                    "Unable to save the report. Please close the CSV file if it is open.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to retrieve student records. Please check the database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while exporting the report.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
