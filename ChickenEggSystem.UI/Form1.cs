
using System;
using System.Windows.Forms;
using ChickenEggSystem.BLL;

namespace ChickenEggSystem.UI
{
    public partial class Form1 : Form
    {
        public int LoggedInUserID { get; private set; }
        public string LoggedInFullName { get; private set; }
        public string LoggedInRole { get; private set; }
        public Form1()
        {
            InitializeComponent();
        }

        public Form1(int userID, string fullName, string role)
        {
            InitializeComponent();

            LoggedInUserID = userID;
            LoggedInFullName = fullName;
            LoggedInRole = role;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseTestService databaseTest = new DatabaseTestService();

            string result = databaseTest.TestConnection();

            MessageBox.Show(
                result,
                "Database Connection Test",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            DatabaseTestService databaseTest = new DatabaseTestService();

            string result = databaseTest.TestConnection();

            MessageBox.Show(
                result,
                "Database Connection Test",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            if (LoggedInRole != "Administrator")
            {
                MessageBox.Show(
                    "Access denied. Only Administrators can manage user accounts.",
                    "Unauthorized Access",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            AdminUserManagementForm adminForm =
                new AdminUserManagementForm(
                    LoggedInUserID,
                    LoggedInRole
                );
            this.Hide();

            adminForm.ShowDialog(this);
            if (!IsDisposed)
            {
                Show();
                Activate();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close(); 
        }
    }
}
