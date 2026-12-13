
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
            AppIcon.Apply(this);
        }

        public Form1(int userID, string fullName, string role)
        {
            InitializeComponent();
            AppIcon.Apply(this);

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

        private void btnSetDressedChickenStock_Click(object sender, EventArgs e)
        {
            if (!string.Equals(
                LoggedInRole,
                "Administrator",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only administrators can manage products.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using ProductStockForm productStockForm = new ProductStockForm();
            Hide();
            productStockForm.ShowDialog(this);
            if (!IsDisposed)
            {
                Show();
                Activate();
            }
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            if (!string.Equals(
                LoggedInRole,
                "Administrator",
                StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Only administrators can view orders.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using AdminViewOrder orderForm = new AdminViewOrder();
            Hide();
            orderForm.ShowDialog(this);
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
