
using System.Xml.Linq;

namespace Week3_Prototype;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        Text = "Item Management";
        StartPosition = FormStartPosition.CenterScreen;

        btnAdd.Click += BtnAdd_Click;
        btnRemove.Click += BtnRemove_Click;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        string item = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(item))
        {
            MessageBox.Show(
                "Please enter an item.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            txtName.Focus();
            return;
        }

        lstQueue.Items.Add(item);
        txtName.Clear();
        lblStatus.Text = "Item added successfully.";
        txtName.Focus();
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedIndex == -1)
        {
            MessageBox.Show(
                "Please select an item to remove.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        DialogResult result = MessageBox.Show(
            "Are you sure you want to remove this item?",
            "Confirm Removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result == DialogResult.Yes)
        {
            lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
            lblStatus.Text = "Item removed successfully.";
        }
    }
}
