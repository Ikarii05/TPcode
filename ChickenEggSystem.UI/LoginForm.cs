using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChickenEggSystem.BLL;

namespace ChickenEggSystem.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                UserService userService = new UserService();

                DataTable user = userService.LoginUser(
                    txtUsername.Text,
                    txtPassword.Text
                );

                if (user.Rows.Count > 0)
                {
                    string fullName =
                        user.Rows[0]["FullName"].ToString();

                    string role =
                        user.Rows[0]["RoleName"].ToString();

                    MessageBox.Show(
                        "Welcome, " + fullName +
                        "!\nRole: " + role,
                        "Login Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.Hide();
                    int userID = Convert.ToInt32(user.Rows[0]["UserID"]);

                    Form dashboard = string.Equals(
                        role?.Trim(),
                        "Administrator",
                        StringComparison.OrdinalIgnoreCase)
                        ? new Form1(userID, fullName, role)
                        : new ProductDashboardForm();

                    dashboard.ShowDialog();

                    if (!IsDisposed)
                    {
                        txtPassword.Clear();
                        Show();
                        Activate();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Invalid login or your account is still pending approval.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.FormClosed += (sender, args) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                }
            };

            registrationForm.Show();
            Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
