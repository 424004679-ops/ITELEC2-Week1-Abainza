
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new();

        private TextBox txtUsername = new();
        private TextBox txtPassword = new();
        private TextBox txtConfirmPassword = new();

        public string SignedInUsername { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();
            BuildLoginInterface();
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
        }

        private void BuildLoginInterface()
        {
            Controls.Clear();

            AutoScaleMode = AutoScaleMode.None;

            Text = "Student Records - Login";
            ClientSize = new Size(500, 520);
            MinimumSize = new Size(500, 520);
            MaximumSize = new Size(500, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            Label lblTitle = new Label
            {
                Text = "STUDENT RECORDS",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(118, 81, 168),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 25),
                Size = new Size(440, 55),
                AutoSize = false
            };

            Label lblSubtitle = new Label
            {
                Text = "Login to your account",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 82),
                Size = new Size(440, 35),
                AutoSize = false
            };

            Label lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(65, 135),
                Size = new Size(370, 30),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtUsername = new TextBox
            {
                Location = new Point(65, 165),
                Size = new Size(370, 38),
                Font = new Font("Segoe UI", 11F),
                MaxLength = 50
            };

            Label lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(65, 215),
                Size = new Size(370, 30),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtPassword = new TextBox
            {
                Location = new Point(65, 245),
                Size = new Size(370, 38),
                Font = new Font("Segoe UI", 11F),
                MaxLength = 200,
                UseSystemPasswordChar = true
            };

            Label lblConfirmPassword = new Label
            {
                Text = "Confirm Password (for new account)",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(65, 295),
                Size = new Size(370, 30),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtConfirmPassword = new TextBox
            {
                Location = new Point(65, 325),
                Size = new Size(370, 38),
                Font = new Font("Segoe UI", 11F),
                MaxLength = 200,
                UseSystemPasswordChar = true
            };

            Button btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(65, 405),
                Size = new Size(165, 50),
                BackColor = Color.FromArgb(118, 81, 168),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                UseVisualStyleBackColor = false,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(100, 65, 150);
            btnLogin.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(85, 55, 130);

            Button btnCreateAccount = new Button
            {
                Text = "CREATE ACCOUNT",
                Location = new Point(250, 405),
                Size = new Size(185, 50),
                BackColor = Color.FromArgb(233, 164, 206),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                UseVisualStyleBackColor = false,
                Padding = new Padding(0),
                Margin = new Padding(0),
                AutoSize = false
            };

            btnCreateAccount.FlatAppearance.BorderSize = 0;
            btnCreateAccount.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(220, 145, 190);
            btnCreateAccount.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(205, 125, 175);

            btnLogin.Click += BtnLogin_Click;
            btnCreateAccount.Click += BtnCreateAccount_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnCreateAccount);

            AcceptButton = btnLogin;
        }

        private void BtnCreateAccount_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show(
                    "Please complete all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                bool created = userRepository.CreateUser(username, password);

                if (!created)
                {
                    MessageBox.Show(
                        "Unable to create account. Please try again.",
                        "Account Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                MessageBox.Show(
                    "Account created successfully! You can now log in.",
                    "Account Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtUsername.Focus();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Unable to create account. The username might already exist.",
                    "Account Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred while creating the account.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                bool isValid = userRepository.VerifyLogin(username, password);

                if (isValid)
                {
                    SignedInUsername = username;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log(
                        "WARNING",
                        $"Failed login for username: {username}"
                    );

                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to log in. Please try again later.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
