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
        private readonly Dictionary<Control, Rectangle> originalProfileBounds = new();
        private bool isEditing = false;

        public bool OpenNewAddressRequested { get; private set; }
        public bool OpenOrderHistoryRequested { get; private set; }

        public UserProfileForm(int userID)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            this.userID = userID;
            SetFieldsEditable(false);
            if (Controls["AppFormContent"] is Control contentPanel)
            {
                foreach (Control control in contentPanel.Controls)
                    originalProfileBounds.Add(control, control.Bounds);

                LayoutProfileContents();
                contentPanel.SizeChanged += (_, _) => LayoutProfileContents();
            }
        }

        private void LayoutProfileContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel ||
                originalProfileBounds.Count == 0)
            {
                return;
            }

            const int horizontalMargin = 48;
            const int columnGap = 110;
            const int leftColumnStart = 26;
            const int rightColumnStart = 444;
            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;
            int layoutWidth = Math.Min(1120, contentWidth - horizontalMargin * 2);
            int columnWidth = (layoutWidth - columnGap) / 2;
            int layoutLeft = (contentWidth - layoutWidth) / 2;

            Rectangle originalBounds = Rectangle.Empty;
            foreach (Rectangle bounds in originalProfileBounds.Values)
                originalBounds = originalBounds.IsEmpty ? bounds : Rectangle.Union(originalBounds, bounds);
            int verticalOffset = Math.Max(0,
                (contentHeight - originalBounds.Height) / 2 - originalBounds.Top);

            foreach (KeyValuePair<Control, Rectangle> entry in originalProfileBounds)
            {
                Control control = entry.Key;
                Rectangle original = entry.Value;
                bool isRightColumn = original.Left >= 350;
                int columnStart = isRightColumn
                    ? layoutLeft + columnWidth + columnGap
                    : layoutLeft;
                int referenceStart = isRightColumn ? rightColumnStart : leftColumnStart;
                int left = columnStart + original.Left - referenceStart;
                int top = original.Top + verticalOffset;
                int width = original.Width;

                if (control == panel1)
                {
                    left = layoutLeft;
                    width = layoutWidth;
                }
                else if (control is TextBox or ComboBox)
                {
                    width = Math.Max(120, columnWidth - (original.Left - referenceStart) - 8);
                }

                control.Bounds = new Rectangle(left, top, width, original.Height);
            }

            btnBackUserProfile.Location = new Point(layoutLeft, btnBackUserProfile.Top);
            btnOrderHistory.Location = new Point(
                layoutLeft + (layoutWidth - btnOrderHistory.Width) / 2,
                btnOrderHistory.Top);
            button1.Location = new Point(
                layoutLeft + layoutWidth - button1.Width,
                button1.Top);
        }

        private void lblFirstNameUserProfile_Click(object sender, EventArgs e)
        {

        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void NumericProfileTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '\b' || sender is not TextBox textBox)
                return;

            int maxLength = textBox == textBox4 ? 11 : 4;
            if (textBox.TextLength >= maxLength && textBox.SelectionLength == 0)
                e.Handled = true;
        }

        private bool ValidateProfileContactDetails()
        {
            if (textBox4.Text.Length < 10 || textBox4.Text.Length > 11 ||
                !textBox4.Text.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Phone number must contain 10 or 11 digits.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            if (!textBox7.Text.Trim().EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Email address must end with @gmail.com.",
                    "Invalid Email Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox7.Focus();
                return false;
            }

            return true;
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

            if (!ValidateProfileContactDetails())
                return;

            try
            {
                userService.SaveCustomerPersonalInfo(
                    userID,
                    textBox2.Text,
                    textBox8.Text,
                    textBox1.Text,
                    textBox4.Text,
                    textBox7.Text,
                    textBox3.Text);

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
            textBox5.ReadOnly = true; // Address is managed separately
            textBox6.ReadOnly = true; // Region is managed separately
            textBox7.ReadOnly = !editable; // Email
            textBox8.ReadOnly = !editable; // Middle Name
            textBox9.ReadOnly = true; // Province is managed separately
            textBox10.ReadOnly = true; // Municipality is managed separately
            textBox11.ReadOnly = true; // Barangay is managed separately
            txtPostalCode.ReadOnly = true; // Postal code is managed separately

            textBox3.ReadOnly = !editable; // Username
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
            OpenOrderHistoryRequested = true;
            Close();
        }

        private void btnBackUserProfile_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
    

