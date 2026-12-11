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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            UserService userService = new UserService();

            string result = userService.RegisterUser(
                txtFullName.Text,
                txtUsername.Text,
                txtPassword.Text,
                txtConfirmPassword.Text
            );

            MessageBox.Show(
                result,
                "Registration",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            if (result.StartsWith("Registration successful!"))
            {
                txtFullName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtFullName.Focus();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

            foreach (Form form in Application.OpenForms)
            {
                if (form is LoginForm)
                {
                    form.Show();
                    break;
                }
            }
        }
    }
}
