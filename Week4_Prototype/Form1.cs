
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_Prototype
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4DB;Trusted_Connection=True;TrustServerCertificate=True;";

        private int selectedStudentId = 0;

        public Form1()
        {
            InitializeComponent();
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT StudentId, FullName, Course, YearLevel FROM Students";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvStudents.DataSource = table;
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to load student records. Please check the database connection.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCourse.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text))
            {
                MessageBox.Show("Please complete all fields.");
                return false;
            }

            if (txtName.Text.Trim().Length > 100 ||
                txtCourse.Text.Trim().Length > 20)
            {
                MessageBox.Show("Name must not exceed 100 characters and Course must not exceed 20 characters.");
                return false;
            }

            if (!int.TryParse(txtYear.Text.Trim(), out int year) ||
                year < 1 || year > 4)
            {
                MessageBox.Show("Year Level must be a number from 1 to 4.");
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Students (FullName, Course, YearLevel) VALUES (@name, @course, @year)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                        command.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = txtCourse.Text.Trim();
                        command.Parameters.Add("@year", SqlDbType.Int).Value = int.Parse(txtYear.Text.Trim());

                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        MessageBox.Show(result > 0 ? "Student added successfully!" : "No record was added.");
                    }
                }

                LoadStudents();
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to add student. Please check the database.");
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student from the grid first.");
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Students SET FullName=@name, Course=@course, YearLevel=@year WHERE StudentId=@id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                        command.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = txtCourse.Text.Trim();
                        command.Parameters.Add("@year", SqlDbType.Int).Value = int.Parse(txtYear.Text.Trim());
                        command.Parameters.Add("@id", SqlDbType.Int).Value = selectedStudentId;

                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        MessageBox.Show(result > 0 ? "Student updated successfully!" : "No record was updated.");
                    }
                }

                LoadStudents();
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to update student. Please check the database.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student from the grid first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Students WHERE StudentId=@id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = selectedStudentId;

                        connection.Open();
                        int result = command.ExecuteNonQuery();

                        MessageBox.Show(result > 0 ? "Student deleted successfully!" : "No record was deleted.");
                    }
                }

                LoadStudents();
                ClearFields();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to delete student. Please check the database.");
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            selectedStudentId = Convert.ToInt32(row.Cells["StudentId"].Value);
            txtName.Text = row.Cells["FullName"].Value.ToString();
            txtCourse.Text = row.Cells["Course"].Value.ToString();
            txtYear.Text = row.Cells["YearLevel"].Value.ToString();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtCourse.Clear();
            txtYear.Clear();
            selectedStudentId = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void lblCourse_Click(object sender, EventArgs e)
        {
        }

        private void txtCourse_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtYear_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
