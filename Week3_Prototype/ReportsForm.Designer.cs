namespace Week3_Prototype
{
    partial class ReportsForm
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
            lblReportsTitle = new Label();
            btnExportCSV = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblReportsTitle
            // 
            lblReportsTitle.AutoSize = true;
            lblReportsTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReportsTitle.ForeColor = Color.FromArgb(118, 81, 168);
            lblReportsTitle.Location = new Point(198, 18);
            lblReportsTitle.Name = "lblReportsTitle";
            lblReportsTitle.Size = new Size(386, 54);
            lblReportsTitle.TabIndex = 0;
            lblReportsTitle.Text = "STUDENT REPORTS";
            lblReportsTitle.Click += lblReportsTitle_Click;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = Color.FromArgb(118, 81, 168);
            btnExportCSV.FlatStyle = FlatStyle.Flat;
            btnExportCSV.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportCSV.ForeColor = Color.White;
            btnExportCSV.Location = new Point(266, 129);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(230, 50);
            btnExportCSV.TabIndex = 1;
            btnExportCSV.Text = "Export CSV Report";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(233, 164, 206);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(266, 195);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(230, 50);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back to Dashboard";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnExportCSV);
            Controls.Add(lblReportsTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Reports";
            Load += ReportsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReportsTitle;
        private Button btnExportCSV;
        private Button btnBack;
    }
}