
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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlForm = new Panel();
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
        btnBackDashboard = new Button();
        pnlHeader.SuspendLayout();
        pnlForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(118, 81, 168);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(900, 125);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(195, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(528, 48);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Student Records Management";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Click += lblTitle_Click;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(245, 225, 250);
        lblSubtitle.Location = new Point(20, 67);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(860, 25);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Manage student information and records";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Color.White;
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
        pnlForm.Location = new Point(35, 150);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(830, 190);
        pnlForm.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblName.ForeColor = Color.FromArgb(75, 55, 90);
        lblName.Location = new Point(25, 18);
        lblName.Name = "lblName";
        lblName.Size = new Size(137, 28);
        lblName.TabIndex = 0;
        lblName.Text = "Student Name";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 11F);
        txtName.Location = new Point(25, 45);
        txtName.Name = "txtName";
        txtName.Size = new Size(240, 37);
        txtName.TabIndex = 1;
        // 
        // lblCourse
        // 
        lblCourse.AutoSize = true;
        lblCourse.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblCourse.ForeColor = Color.FromArgb(75, 55, 90);
        lblCourse.Location = new Point(295, 18);
        lblCourse.Name = "lblCourse";
        lblCourse.Size = new Size(72, 28);
        lblCourse.TabIndex = 2;
        lblCourse.Text = "Course";
        // 
        // txtCourse
        // 
        txtCourse.BorderStyle = BorderStyle.FixedSingle;
        txtCourse.Font = new Font("Segoe UI", 11F);
        txtCourse.Location = new Point(295, 45);
        txtCourse.Name = "txtCourse";
        txtCourse.Size = new Size(240, 37);
        txtCourse.TabIndex = 3;
        // 
        // lblYear
        // 
        lblYear.AutoSize = true;
        lblYear.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblYear.ForeColor = Color.FromArgb(75, 55, 90);
        lblYear.Location = new Point(565, 18);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(97, 28);
        lblYear.TabIndex = 4;
        lblYear.Text = "Year Level";
        // 
        // txtYear
        // 
        txtYear.BorderStyle = BorderStyle.FixedSingle;
        txtYear.Font = new Font("Segoe UI", 11F);
        txtYear.Location = new Point(565, 45);
        txtYear.Name = "txtYear";
        txtYear.Size = new Size(240, 37);
        txtYear.TabIndex = 5;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(118, 81, 168);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(25, 115);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(180, 42);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "Add Student";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click_1;
        // 
        // btnView
        // 
        btnView.BackColor = Color.FromArgb(155, 102, 143);
        btnView.FlatAppearance.BorderSize = 0;
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(220, 115);
        btnView.Name = "btnView";
        btnView.Size = new Size(180, 42);
        btnView.TabIndex = 7;
        btnView.Text = "View All";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(233, 164, 206);
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnUpdate.ForeColor = Color.FromArgb(75, 45, 75);
        btnUpdate.Location = new Point(415, 115);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(180, 42);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(190, 105, 155);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(610, 115);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(195, 42);
        btnDelete.TabIndex = 9;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        // 
        // dgvStudents
        // 
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.AllowUserToDeleteRows = false;
        dgvStudents.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 243, 250);
        dgvStudents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.BackgroundColor = Color.White;
        dgvStudents.BorderStyle = BorderStyle.None;
        dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(118, 81, 168);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(118, 81, 168);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvStudents.ColumnHeadersHeight = 45;
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(55, 45, 65);
        dataGridViewCellStyle3.Padding = new Padding(8, 2, 8, 2);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(233, 164, 206);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(55, 35, 65);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvStudents.DefaultCellStyle = dataGridViewCellStyle3;
        dgvStudents.EnableHeadersVisualStyles = false;
        dgvStudents.Location = new Point(35, 365);
        dgvStudents.MultiSelect = false;
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.RowHeadersVisible = false;
        dgvStudents.RowHeadersWidth = 62;
        dgvStudents.RowTemplate.Height = 42;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.Size = new Size(830, 285);
        dgvStudents.TabIndex = 10;
        // 
        // btnBackDashboard
        // 
        btnBackDashboard.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnBackDashboard.BackColor = Color.FromArgb(118, 81, 168);
        btnBackDashboard.FlatStyle = FlatStyle.Flat;
        btnBackDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnBackDashboard.ForeColor = Color.White;
        btnBackDashboard.Location = new Point(635, 656);
        btnBackDashboard.Name = "btnBackDashboard";
        btnBackDashboard.Size = new Size(230, 45);
        btnBackDashboard.TabIndex = 11;
        btnBackDashboard.Text = "Back to Dashboard";
        btnBackDashboard.UseVisualStyleBackColor = false;
        btnBackDashboard.Click += btnBackDashboard_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(11F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 239, 248);
        ClientSize = new Size(900, 700);
        Controls.Add(btnBackDashboard);
        Controls.Add(pnlHeader);
        Controls.Add(pnlForm);
        Controls.Add(dgvStudents);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Records Management";
        Load += Form1_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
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
    private Button btnBackDashboard;
}
