
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class LoginForm : Form
    {
        private readonly AuthRepository auth = new();

        private TextBox txtUsername = new();
        private TextBox txtPassword = new();
        private Button btnLogin = new();

        private bool setupMode;

        public string SignedInUser { get; private set; } = "";

        private readonly Color purple =
            Color.FromArgb(120, 99, 156);

        private readonly Color darkPurple =
            Color.FromArgb(73, 54, 95);

        private readonly Color lavender =
            Color.FromArgb(232, 223, 242);

        public LoginForm()
        {
            setupMode = !auth.HasUsers();
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Student Management - Login";
            ClientSize = new Size(420, 460);
            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BackColor = Color.FromArgb(247, 245, 249);
            Font = new Font("Segoe UI", 10);

            Panel header = new Panel
            {
                BackColor = lavender,
                Location = new Point(0, 0),
                Size = new Size(420, 145)
            };

            Label title = new Label
            {
                Text = setupMode ? "Create Account" : "Welcome Back",
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                ForeColor = darkPurple,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 30, 420, 50)
            };

            Label subtitle = new Label
            {
                Text = "Student Management System",
                ForeColor = purple,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 85, 420, 30)
            };

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            Controls.Add(header);

            Label lblUsername = new Label
            {
                Text = "Username",
                ForeColor = darkPurple,
                Bounds = new Rectangle(35, 170, 350, 25)
            };

            txtUsername.SetBounds(35, 200, 350, 32);
            txtUsername.MaxLength = 50;

            Label lblPassword = new Label
            {
                Text = "Password",
                ForeColor = darkPurple,
                Bounds = new Rectangle(35, 245, 350, 25)
            };

            txtPassword.SetBounds(35, 275, 350, 32);
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Text = setupMode ? "Create Account" : "Sign In";
            btnLogin.SetBounds(35, 335, 350, 45);
            btnLogin.BackColor = purple;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += LoginClick;

            Label footer = new Label
            {
                Text = "Student Management System | v" +
                       Application.ProductVersion,
                ForeColor = purple,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 400, 420, 30)
            };

            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(footer);

            AcceptButton = btnLogin;
        }

        private void LoginClick(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.");
                return;
            }

            try
            {
                if (setupMode)
                {
                    if (password.Length < 12)
                    {
                        MessageBox.Show(
                            "Password must contain at least 12 characters.");
                        return;
                    }

                    if (auth.HasUsers())
                    {
                        MessageBox.Show(
                            "An account already exists. Restart the application.");
                        Close();
                        return;
                    }

                    if (auth.CreateUser(username, password))
                    {
                        AppLogger.Log("INFO", "Initial account created.");

                        MessageBox.Show(
                            "Account created successfully. Please restart and sign in.");

                        Close();
                    }

                    return;
                }

                if (auth.Authenticate(username, password))
                {
                    SignedInUser = username;

                    AppLogger.Log("INFO",
                        $"Successful login: {username}");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log("WARNING",
                        $"Failed login: {username}");

                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException)
            {
                AppLogger.Log("ERROR", "Authentication database error.");

                MessageBox.Show(
                    "Unable to access the database. Please check your connection.");
            }
        }
    }
}
