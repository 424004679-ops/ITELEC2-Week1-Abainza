
namespace Week3_Prototype;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblName = new Label();
        txtName = new TextBox();
        btnAdd = new Button();
        lstQueue = new ListBox();
        btnRemove = new Button();
        lblStatus = new Label();

        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
        lblTitle.Location = new Point(150, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(250, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Item Management";

        // lblName
        lblName.AutoSize = true;
        lblName.Location = new Point(30, 75);
        lblName.Name = "lblName";
        lblName.Size = new Size(100, 25);
        lblName.TabIndex = 1;
        lblName.Text = "Enter Item:";

        // txtName
        txtName.Location = new Point(30, 105);
        txtName.Name = "txtName";
        txtName.Size = new Size(300, 27);
        txtName.TabIndex = 2;

        // btnAdd
        btnAdd.Location = new Point(350, 103);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(100, 30);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;

        // lstQueue
        lstQueue.FormattingEnabled = true;
        lstQueue.ItemHeight = 20;
        lstQueue.Location = new Point(30, 155);
        lstQueue.Name = "lstQueue";
        lstQueue.Size = new Size(420, 124);
        lstQueue.TabIndex = 4;

        // btnRemove
        btnRemove.Location = new Point(30, 300);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(150, 30);
        btnRemove.TabIndex = 5;
        btnRemove.Text = "Remove";
        btnRemove.UseVisualStyleBackColor = true;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(30, 350);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(200, 25);
        lblStatus.TabIndex = 6;
        lblStatus.Text = "Ready";

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 400);
        Controls.Add(lblTitle);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(btnAdd);
        Controls.Add(lstQueue);
        Controls.Add(btnRemove);
        Controls.Add(lblStatus);
        Name = "Form1";
        Text = "Item Management";
        StartPosition = FormStartPosition.CenterScreen;

        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private Button btnAdd;
    private ListBox lstQueue;
    private Button btnRemove;
    private Label lblStatus;
}
