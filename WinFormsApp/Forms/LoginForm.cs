using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp.Models;
using WinFormsApp.Repositories;
using WinFormsApp.Utils;
using BCrypt.Net;

namespace WinFormsApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo;

        public LoginForm()
        {
            InitializeComponent();
            _userRepo = new UserRepository();
            btnLogin.Click += BtnLogin_Click;


            this.Resize += LoginForm_Resize;
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            pnlLogin.Location = new Point(
                (this.ClientSize.Width - pnlLogin.Width) / 2,
                (this.ClientSize.Height - pnlLogin.Height) / 2
            );
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Basic empty check
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Username validation: letters only, 3-50 characters
            if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[A-Za-z]{3,50}$"))
            {
                MessageBox.Show("Username must be 3–50 letters only (no numbers or symbols).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _userRepo.GetAll().Find(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            // If user not found, create new user
            if (user == null)
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                user = new User
                {
                    Username = username,
                    PasswordHash = hashedPassword,
                    Role = "User"
                };
                _userRepo.Insert(user);

                user = _userRepo.GetAll().Find(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            }

            // Verify password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!isPasswordValid)
            {
                MessageBox.Show("Invalid password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Set session
            Session.UserId = user.Id;
            Session.Username = user.Username;
            Session.Role = user.Role;

            this.Hide();
            var dashboard = new DashboardForm();
            dashboard.Show();
        }
    }
}
