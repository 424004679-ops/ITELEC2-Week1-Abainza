namespace Week3_Prototype
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDashboardTitle = new Label();
            btnManageStudents = new Button();
            btnViewReports = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = Color.FromArgb(118, 81, 168);
            lblDashboardTitle.Location = new Point(69, 30);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(654, 54);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "STUDENT RECORDS DASHBOARD";
            // 
            // btnManageStudents
            // 
            btnManageStudents.BackColor = Color.FromArgb(118, 81, 168);
            btnManageStudents.FlatStyle = FlatStyle.Flat;
            btnManageStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageStudents.ForeColor = Color.White;
            btnManageStudents.Location = new Point(260, 121);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new Size(230, 50);
            btnManageStudents.TabIndex = 1;
            btnManageStudents.Text = "Manage Students";
            btnManageStudents.UseVisualStyleBackColor = false;
            btnManageStudents.Click += btnManageStudents_Click;
            // 
            // btnViewReports
            // 
            btnViewReports.BackColor = Color.FromArgb(233, 164, 206);
            btnViewReports.FlatStyle = FlatStyle.Flat;
            btnViewReports.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewReports.ForeColor = Color.White;
            btnViewReports.Location = new Point(260, 193);
            btnViewReports.Name = "btnViewReports";
            btnViewReports.Size = new Size(230, 50);
            btnViewReports.TabIndex = 2;
            btnViewReports.Text = "View Reports";
            btnViewReports.UseVisualStyleBackColor = false;
            btnViewReports.Click += btnViewReports_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(210, 120, 175);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(260, 267);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(230, 50);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogout);
            Controls.Add(btnViewReports);
            Controls.Add(btnManageStudents);
            Controls.Add(lblDashboardTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Dashboard";
            Load += DashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDashboardTitle;
        private Button btnManageStudents;
        private Button btnViewReports;
        private Button btnLogout;
    }
}