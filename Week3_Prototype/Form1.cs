
#nullable enable

using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype;

public partial class Form1 : Form
{
    private readonly StudentRepository repository = new();
    private readonly string signedInUsername;
    private int selectedStudentId = 0;

    private readonly string settingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Week3_Prototype"
    );

    private string CourseSettingsFile =>
        Path.Combine(settingsFolder, "last_course.txt");

    public Form1(string username)
    {
        InitializeComponent();

        signedInUsername = username;

        Text = "Student Records Management";
        StartPosition = FormStartPosition.CenterScreen;

        btnAdd.Click += BtnAdd_Click;
        btnDelete.Click += btnDelete_Click;
        dgvStudents.CellClick += dgvStudents_CellClick;
        FormClosing += Form1_FormClosing;

        LoadCourseSetting();
        LoadStudents();
    }

    private void LoadCourseSetting()
    {
        try
        {
            if (File.Exists(CourseSettingsFile))
            {
                txtCourse.Text = File.ReadAllText(CourseSettingsFile);
            }
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(
                "Access denied while reading the saved course setting.",
                "File Access Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (IOException)
        {
            MessageBox.Show(
                "Unable to read the saved course setting.",
                "File Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void SaveCourseSetting()
    {
        try
        {
            Directory.CreateDirectory(settingsFolder);

            File.WriteAllText(
                CourseSettingsFile,
                txtCourse.Text.Trim()
            );
        }
        catch (UnauthorizedAccessException)
        {
            AppLogger.Log(
                "ERROR",
                $"Failed to save course setting. Username: {signedInUsername}"
            );

            MessageBox.Show(
                "Access denied. The course setting could not be saved.",
                "File Access Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (IOException)
        {
            AppLogger.Log(
                "ERROR",
                $"Failed to save course setting. Username: {signedInUsername}"
            );

            MessageBox.Show(
                "Unable to save the course setting. Please try again.",
                "File Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        SaveCourseSetting();
    }

    private void LoadStudents()
    {
        try
        {
            dgvStudents.DataSource = repository.GetAllStudents();
        }
        catch (SqlException)
        {
            MessageBox.Show(
                "Unable to load student records. Please check the database connection.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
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
            MessageBox.Show(
                "Name must not exceed 100 characters and Course must not exceed 20 characters."
            );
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

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateInputs())
            return;

        try
        {
            repository.AddStudent(
                txtName.Text.Trim(),
                txtCourse.Text.Trim(),
                int.Parse(txtYear.Text.Trim())
            );

            SaveCourseSetting();

            MessageBox.Show("Student added successfully!");
            LoadStudents();
            ClearFields();
        }
        catch (SqlException)
        {
            AppLogger.Log(
                "ERROR",
                $"Failed to add student record. Username: {signedInUsername}"
            );

            MessageBox.Show(
                "Unable to add student. Please check the database."
            );
        }
    }

    private void btnView_Click(object? sender, EventArgs e)
    {
        LoadStudents();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (selectedStudentId == 0)
        {
            MessageBox.Show("Please select a student from the table first.");
            return;
        }

        if (!ValidateInputs())
            return;

        try
        {
            repository.UpdateStudent(
                selectedStudentId,
                txtName.Text.Trim(),
                txtCourse.Text.Trim(),
                int.Parse(txtYear.Text.Trim())
            );

            SaveCourseSetting();

            MessageBox.Show("Student updated successfully!");
            LoadStudents();
            ClearFields();
        }
        catch (SqlException)
        {
            AppLogger.Log(
                "ERROR",
                $"Failed to update student record. Username: {signedInUsername}"
            );

            MessageBox.Show(
                "Unable to update student. Please check the database."
            );
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (selectedStudentId == 0)
        {
            MessageBox.Show("Please select a student from the table first.");
            return;
        }

        DialogResult confirm = MessageBox.Show(
            "Are you sure you want to delete this student?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            repository.DeleteStudent(selectedStudentId);

            MessageBox.Show("Student deleted successfully!");
            LoadStudents();
            ClearFields();
        }
        catch (SqlException)
        {
            AppLogger.Log(
                "ERROR",
                $"Failed to delete student record. Username: {signedInUsername}"
            );

            MessageBox.Show(
                "Unable to delete student. Please check the database."
            );
        }
    }

    private void dgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

        if (row.Cells["StudentId"].Value == null)
            return;

        selectedStudentId = Convert.ToInt32(row.Cells["StudentId"].Value);
        txtName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
        txtCourse.Text = row.Cells["Course"].Value?.ToString() ?? "";
        txtYear.Text = row.Cells["YearLevel"].Value?.ToString() ?? "";
    }

    private void ClearFields()
    {
        txtName.Clear();
        txtCourse.Clear();
        txtYear.Clear();
        selectedStudentId = 0;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
    }

    private void txtCourse_TextChanged(object? sender, EventArgs e)
    {
    }

    private void txtName_TextChanged(object? sender, EventArgs e)
    {
    }

    private void btnBackDashboard_Click(object? sender, EventArgs e)
    {
        SaveCourseSetting();

        DashboardForm dashboard = new DashboardForm(signedInUsername);
        dashboard.Show();
        this.Hide();
    }

    private void lblTitle_Click(object? sender, EventArgs e)
    {
    }

    private void btnAdd_Click_1(object? sender, EventArgs e)
    {
    }
}
