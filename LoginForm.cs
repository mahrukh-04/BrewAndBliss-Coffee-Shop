using System;
using System.Drawing;
using System.Windows.Forms;

namespace BrewAndBliss
{
    public partial class LoginForm : Form
    {
        private TextBox usernameBox;
        private TextBox passwordBox;

        private readonly Color cream = Color.FromArgb(245, 240, 229);
        private readonly Color brown = Color.FromArgb(81, 49, 38);
        private readonly Color caramel = Color.FromArgb(168, 137, 104);

        public LoginForm()
        {
            InitializeComponent();
            BuildLoginUI();
        }

        private void BuildLoginUI()
        {
            Text = "Brew & Bliss | Admin Login";
            Size = new Size(650, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = cream;

            Label heading = new Label
            {
                Text = "BREW & BLISS",
                Font = new Font("Georgia", 25, FontStyle.Bold),
                ForeColor = brown,
                Location = new Point(100, 35),
                Size = new Size(430, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label subtitle = new Label
            {
                Text = "Your daily dose of happiness",
                Font = new Font("Segoe UI", 12),
                ForeColor = caramel,
                Location = new Point(100, 85),
                Size = new Size(430, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label welcome = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Georgia", 17, FontStyle.Bold),
                ForeColor = brown,
                Location = new Point(100, 145),
                Size = new Size(430, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label staff = new Label
            {
                Text = "Admin Login",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                Location = new Point(100, 180),
                Size = new Size(430, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label usernameLabel = new Label
            {
                Text = "Username",
                Location = new Point(45, 235),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = brown
            };

            usernameBox = new TextBox
            {
                Location = new Point(45, 265),
                Size = new Size(540, 35),
                Font = new Font("Segoe UI", 12),
                PlaceholderText = "Enter your username"
            };

            Label passwordLabel = new Label
            {
                Text = "Password",
                Location = new Point(45, 320),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = brown
            };

            passwordBox = new TextBox
            {
                Location = new Point(45, 350),
                Size = new Size(540, 35),
                Font = new Font("Segoe UI", 12),
                UseSystemPasswordChar = true,
                PlaceholderText = "Enter your password"
            };

            Button loginButton = new Button
            {
                Text = "LOGIN",
                Location = new Point(45, 410),
                Size = new Size(540, 50),
                BackColor = brown,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            Controls.AddRange(new Control[]
            {
                heading, subtitle, welcome, staff,
                usernameLabel, usernameBox,
                passwordLabel, passwordBox,
                loginButton
            });

            AcceptButton = loginButton;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (usernameBox.Text.Trim() == "admin" &&
                passwordBox.Text == "1234")
            {
                Form1 mainForm = new Form1();

                mainForm.FormClosed += (s, args) => Show();

                Hide();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show(
                    "Incorrect username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                passwordBox.Clear();
                passwordBox.Focus();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
