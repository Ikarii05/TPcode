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
    public partial class UserProfileForm : Form
    {
        private readonly int userID;
        private readonly UserService userService = new UserService();
        private bool isEditing = false;

        public bool OpenNewAddressRequested { get; private set; }

        public UserProfileForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            SetFieldsEditable(false);
        }

        private void lblFirstNameUserProfile_Click(object sender, EventArgs e)
        {

        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                SetFieldsEditable(true);
                btnEdit.Text = "Save Changes";
                isEditing = true;
                return;
            }

            try
            {
                userService.SaveCustomerProfile(
                    userID,
                    textBox2.Text,
                    textBox8.Text,
                    textBox1.Text,
                    textBox4.Text,
                    textBox7.Text,
                    textBox5.Text,
                    textBox6.Text,
                    textBox9.Text,
                    textBox10.Text,
                    textBox11.Text,
                    txtPostalCode.Text);

                LoadProfile();
                btnEdit.Text = "Edit Profile";
                isEditing = false;

                MessageBox.Show(
                    "Profile saved successfully.",
                    "Profile Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save your profile: " + ex.Message,
                    "Profile Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void SetFieldsEditable(bool editable)
        {
            textBox1.ReadOnly = !editable; // Last Name
            textBox2.ReadOnly = !editable; // First Name
            textBox4.ReadOnly = !editable; // Contact Number
            textBox5.ReadOnly = !editable; // Address
            textBox6.ReadOnly = !editable; // Region
            textBox7.ReadOnly = !editable; // Email
            textBox8.ReadOnly = !editable; // Middle Name
            textBox9.ReadOnly = !editable; // Province
            textBox10.ReadOnly = !editable; // Municipality
            textBox11.ReadOnly = !editable; // Barangay
            txtPostalCode.ReadOnly = !editable; // Postal Code

            textBox3.ReadOnly = true; // Username stays locked
        }

        private void UserProfileForm_Load_1(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void LoadProfile()
        {
            DataTable profile = userService.GetCustomerProfile(userID);
            if (profile.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No registration profile was found for this account.",
                    "Profile Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DataRow row = profile.Rows[0];
            string[] nameParts = (Convert.ToString(row["FullName"]) ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            textBox2.Text = row["FirstName"] == DBNull.Value
                ? (nameParts.Length > 0 ? nameParts[0] : string.Empty)
                : Convert.ToString(row["FirstName"]) ?? string.Empty;
            textBox1.Text = row["LastName"] == DBNull.Value
                ? (nameParts.Length > 1 ? nameParts[^1] : string.Empty)
                : Convert.ToString(row["LastName"]) ?? string.Empty;
            textBox8.Text = row["MiddleName"] == DBNull.Value
                ? (nameParts.Length > 2 ? string.Join(" ", nameParts[1..^1]) : string.Empty)
                : Convert.ToString(row["MiddleName"]) ?? string.Empty;
            textBox3.Text = Convert.ToString(row["Username"]);
            textBox4.Text = Convert.ToString(row["ContactNumber"]);
            textBox5.Text = Convert.ToString(row["Street"]);
            textBox6.Text = Convert.ToString(row["Region"]);
            textBox7.Text = Convert.ToString(row["Email"]);
            textBox9.Text = Convert.ToString(row["Province"]);
            textBox10.Text = Convert.ToString(row["Municipality"]);
            textBox11.Text = Convert.ToString(row["Barangay"]);
            txtPostalCode.Text = Convert.ToString(row["PostalCode"]);
            lblUserNamePanelUserProfile.Text = textBox3.Text;

            string savedPaymentMethod = userService.GetCustomerPaymentMethod(userID);
            cmbPaymentmethod.SelectedItem = cmbPaymentmethod.Items
                .Cast<object>()
                .FirstOrDefault(item => string.Equals(
                    Convert.ToString(item),
                    savedPaymentMethod,
                    StringComparison.OrdinalIgnoreCase));

            SetFieldsEditable(false);

            if (row["CustomerID"] == DBNull.Value)
            {
                MessageBox.Show(
                    "This account has no saved customer registration record. Its contact and address details were not stored, so they cannot be auto-filled.",
                    "Registration Details Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else if (row["AddressID"] == DBNull.Value)
            {
                MessageBox.Show(
                    "No saved address was found for this account, so the address fields cannot be auto-filled.",
                    "Address Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            if (cmbPaymentmethod.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a payment method.",
                    "Payment Method Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                userService.SaveCustomerPaymentMethod(
                    userID,
                    Convert.ToString(cmbPaymentmethod.SelectedItem) ?? string.Empty);
                MessageBox.Show(
                    "Payment method saved for this account.",
                    "Payment Method Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the payment method: " + ex.Message,
                    "Payment Method Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnNewAddress_Click(object sender, EventArgs e)
        {
            OpenNewAddressRequested = true;
            Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form? dashboard = Owner;
            Close();
            dashboard?.Close();
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            using UserOrderHistoryForm orderHistoryForm = new UserOrderHistoryForm(userID);
            orderHistoryForm.ShowDialog(this);
        }

        private void btnBackUserProfile_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
    

