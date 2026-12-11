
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
                    "Only administrators can update product stock.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Set available stock to 20 for every active Dressed Chicken product, including meat parts and Giblets?",
                "Confirm Dressed Chicken Stock Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                int affectedProducts = new ProductService().SetDressedChickenAvailableStockToTwenty();
                MessageBox.Show(
                    affectedProducts == 0
                        ? "No active Dressed Chicken products were found."
                        : "Available stock set to 20 for " + affectedProducts + " Dressed Chicken product(s).",
                    "Dressed Chicken Stock Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update Giblets stock: " + ex.Message,
                    "Stock Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
