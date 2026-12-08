
#nullable enable

namespace Week3_Prototype;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        pnlForm = new Panel();

        lblTitle = new Label();
        lblSubtitle = new Label();

        lblName = new Label();
        txtName = new TextBox();

        lblCourse = new Label();
        txtCourse = new TextBox();

        lblYear = new Label();
        txtYear = new TextBox();

        btnAdd = new Button();
        btnView = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();

        dgvStudents = new DataGridView();

        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        pnlHeader.SuspendLayout();
        pnlForm.SuspendLayout();
        SuspendLayout();

        // FORM
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 239, 248);
        ClientSize = new Size(900, 700);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Records Management";

        // HEADER
        pnlHeader.BackColor = Color.FromArgb(118, 81, 168);
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(900, 125);

        // TITLE
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(860, 45);
        lblTitle.Text = "Student Records Management";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // SUBTITLE
        lblSubtitle.AutoSize = false;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(245, 225, 250);
        lblSubtitle.Location = new Point(20, 67);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(860, 25);
        lblSubtitle.Text = "Manage student information and records";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

        // INPUT PANEL
        pnlForm.BackColor = Color.White;
        pnlForm.Location = new Point(35, 150);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(830, 190);

        // NAME
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(75, 55, 90);
        lblName.Location = new Point(25, 18);
        lblName.Name = "lblName";
        lblName.Text = "Student Name";

        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 11F);
        txtName.Location = new Point(25, 45);
        txtName.Name = "txtName";
        txtName.Size = new Size(240, 32);

        // COURSE
        lblCourse.AutoSize = true;
        lblCourse.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCourse.ForeColor = Color.FromArgb(75, 55, 90);
        lblCourse.Location = new Point(295, 18);
        lblCourse.Name = "lblCourse";
        lblCourse.Text = "Course";

        txtCourse.BorderStyle = BorderStyle.FixedSingle;
        txtCourse.Font = new Font("Segoe UI", 11F);
        txtCourse.Location = new Point(295, 45);
        txtCourse.Name = "txtCourse";
        txtCourse.Size = new Size(240, 32);

        // YEAR
        lblYear.AutoSize = true;
        lblYear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblYear.ForeColor = Color.FromArgb(75, 55, 90);
        lblYear.Location = new Point(565, 18);
        lblYear.Name = "lblYear";
        lblYear.Text = "Year Level";

        txtYear.BorderStyle = BorderStyle.FixedSingle;
        txtYear.Font = new Font("Segoe UI", 11F);
        txtYear.Location = new Point(565, 45);
        txtYear.Name = "txtYear";
        txtYear.Size = new Size(240, 32);

        // ADD BUTTON
        btnAdd.BackColor = Color.FromArgb(118, 81, 168);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(25, 115);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(180, 42);
        btnAdd.Text = "Add Student";
        btnAdd.UseVisualStyleBackColor = false;

        // VIEW BUTTON
        btnView.BackColor = Color.FromArgb(155, 102, 143);
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.FlatAppearance.BorderSize = 0;
        btnView.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(220, 115);
        btnView.Name = "btnView";
        btnView.Size = new Size(180, 42);
        btnView.Text = "View All";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;

        // UPDATE BUTTON
        btnUpdate.BackColor = Color.FromArgb(233, 164, 206);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnUpdate.ForeColor = Color.FromArgb(75, 45, 75);
        btnUpdate.Location = new Point(415, 115);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(180, 42);
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        // DELETE BUTTON
        btnDelete.BackColor = Color.FromArgb(190, 105, 155);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(610, 115);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(195, 42);
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;

        // ADD INPUT CONTROLS
        pnlForm.Controls.Add(lblName);
        pnlForm.Controls.Add(txtName);
        pnlForm.Controls.Add(lblCourse);
        pnlForm.Controls.Add(txtCourse);
        pnlForm.Controls.Add(lblYear);
        pnlForm.Controls.Add(txtYear);
        pnlForm.Controls.Add(btnAdd);
        pnlForm.Controls.Add(btnView);
        pnlForm.Controls.Add(btnUpdate);
        pnlForm.Controls.Add(btnDelete);

        // DATAGRIDVIEW
        dgvStudents.BackgroundColor = Color.White;
        dgvStudents.BorderStyle = BorderStyle.None;
        dgvStudents.CellBorderStyle =
            DataGridViewCellBorderStyle.SingleHorizontal;
        dgvStudents.ColumnHeadersBorderStyle =
            DataGridViewHeaderBorderStyle.None;
        dgvStudents.ColumnHeadersHeight = 45;
        dgvStudents.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvStudents.EnableHeadersVisualStyles = false;
        dgvStudents.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.Location = new Point(35, 365);
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.RowTemplate.Height = 42;
        dgvStudents.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.MultiSelect = false;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AllowUserToResizeRows = false;
        dgvStudents.Size = new Size(830, 285);
        dgvStudents.TabIndex = 10;

        // GRID HEADER STYLE
        dgvStudents.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(118, 81, 168);
        dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvStudents.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10F, FontStyle.Bold);
        dgvStudents.ColumnHeadersDefaultCellStyle.SelectionBackColor =
            Color.FromArgb(118, 81, 168);
        dgvStudents.ColumnHeadersDefaultCellStyle.SelectionForeColor =
            Color.White;

        // GRID CELL STYLE
        dgvStudents.DefaultCellStyle.BackColor = Color.White;
        dgvStudents.DefaultCellStyle.ForeColor =
            Color.FromArgb(55, 45, 65);
        dgvStudents.DefaultCellStyle.Font =
            new Font("Segoe UI", 10F);
        dgvStudents.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(233, 164, 206);
        dgvStudents.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(55, 35, 65);
        dgvStudents.DefaultCellStyle.Padding =
            new Padding(8, 2, 8, 2);

        dgvStudents.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(250, 243, 250);

        // ADD TO FORM
        Controls.Add(pnlHeader);
        Controls.Add(pnlForm);
        Controls.Add(dgvStudents);

        Load += Form1_Load;

        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader = null!;
    private Panel pnlForm = null!;

    private Label lblTitle = null!;
    private Label lblSubtitle = null!;

    private Label lblName = null!;
    private TextBox txtName = null!;

    private Label lblCourse = null!;
    private TextBox txtCourse = null!;

    private Label lblYear = null!;
    private TextBox txtYear = null!;

    private Button btnAdd = null!;
    private Button btnView = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

    private DataGridView dgvStudents = null!;
}
