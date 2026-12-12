
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class DashboardForm : Form
    {
        private readonly string signedInUsername;

        public DashboardForm(string username)
        {
            InitializeComponent();

            signedInUsername = username;
            Text = $"Student Records Dashboard - {signedInUsername}";

            Label lblVersion = new Label
            {
                Name = "lblVersion",
                Text = "Version: 1.0.0",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.DimGray,
                Dock = DockStyle.Bottom,
                Height = 25,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 12, 0)
            };

            Controls.Add(lblVersion);
        }

        private void btnManageStudents_Click(object? sender, EventArgs e)
        {
            Form1 studentForm = new Form1(signedInUsername);
            studentForm.Show();
            this.Hide();
        }

        private void btnViewReports_Click(object? sender, EventArgs e)
        {
            ReportsForm reports = new ReportsForm(signedInUsername);
            reports.Show();
            this.Hide();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
        }
    }
}
