
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ChickenEggSystem.BLL;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.UI
{
    public partial class CheckoutForm : Form
    {
        private readonly int userID;
        private readonly long? productID;
        private readonly int productQuantity;
        private readonly ShoppingCartRepository shoppingCartRepository =
            new ShoppingCartRepository();
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly UserService userService = new UserService();
        private decimal deliveryFee;
        private bool customerInformationAvailable;

        public CheckoutForm(int userID, long? productID = null, int productQuantity = 1)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            ConfigureDeliveryAddressLayout();
            if (Controls["AppFormContent"] is Control contentPanel)
            {
                contentPanel.SizeChanged += (_, _) => LayoutCheckoutContents();
                LayoutCheckoutContents();
            }

            this.userID = userID;
            this.productID = productID;
            this.productQuantity = productQuantity;
            dgvOrderSummary.ReadOnly = true;
            dgvOrderSummary.AllowUserToAddRows = false;
            dgvOrderSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            customerInformationAvailable = LoadCustomerInformation();
            LoadPaymentMethods();
            bool hasItems = LoadOrderSummary();
            button2.Enabled = customerInformationAvailable && hasItems;
        }

        private void LayoutCheckoutContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            const int horizontalMargin = 48;
            int contentWidth = contentPanel.ClientSize.Width;
            int left = horizontalMargin;
            int right = Math.Max(left + 650, contentWidth - horizontalMargin);
            int layoutWidth = right - left;
            int detailsLeft = left + 145;
            int detailsWidth = Math.Max(220, right - detailsLeft);

            label1.Location = new Point(left, 18);
            label2.Location = new Point(left, 39);
            label3.Location = new Point(left, 70);
            label4.Location = new Point(left + 10, 85);
            label5.Location = new Point(left + 10, 100);
            label6.Location = new Point(left + 10, 115);
            lblCustomerNameCheckout.Location = new Point(detailsLeft, 85);
            lblContactNumberCheckout.Location = new Point(detailsLeft, 100);
            txtDeliveryAddress.Location = new Point(detailsLeft, 115);
            txtDeliveryAddress.Size = new Size(detailsWidth, txtDeliveryAddress.Height);

            label7.Location = new Point(left, 145);
            dgvOrderSummary.Location = new Point(left + 2, 166);
            dgvOrderSummary.Size = new Size(layoutWidth - 4, 130);

            label11.Location = new Point(left + 6, 304);
            cmbPaymentMethod.Location = new Point(left + 10, 326);
            label8.Location = new Point(left + 10, 358);
            label10.Location = new Point(left + 10, 375);
            label13.Location = new Point(left + 10, 392);

            lblSubTotal.AutoSize = false;
            lblDeliveryFeeValue.AutoSize = false;
            lblTotal.AutoSize = false;
            lblSubTotal.TextAlign = ContentAlignment.MiddleRight;
            lblDeliveryFeeValue.TextAlign = ContentAlignment.MiddleRight;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            lblSubTotal.Location = new Point(right - 150, 354);
            lblDeliveryFeeValue.Location = new Point(right - 125, 373);
            lblTotal.Location = new Point(right - 125, 394);
            label12.Location = new Point(right - 148, 373);
            label15.Location = new Point(right - 148, 394);
            lblSubTotal.Size = new Size(125, 24);
            lblDeliveryFeeValue.Size = new Size(100, 24);
            lblTotal.Size = new Size(100, 24);

            button1.Size = new Size(170, 52);
            button2.Size = new Size(190, 52);
            int buttonTop = Math.Max(432, contentPanel.ClientSize.Height - button1.Height - 24);
            button1.Location = new Point(left + 10, buttonTop);
            button2.Location = new Point(right - button2.Width - 10, buttonTop);
        }

        private void ConfigureDeliveryAddressLayout()
        {
            label6.Text = "Delivery address:";
            txtDeliveryAddress.Multiline = true;
            txtDeliveryAddress.ScrollBars = ScrollBars.Vertical;
        }

        private bool LoadCustomerInformation()
        {
            try
            {
                using SqlConnection connection = DatabaseConnection.GetConnection();
                connection.Open();

                const string query = @"
                    SELECT TOP (1)
                        C.FullName,
                        COALESCE(NULLIF(A.ContactNumber, ''), C.ContactNumber) AS ContactNumber,
                        A.Street,
                        A.Barangay,
                        A.Municipality,
                        A.Province,
                        A.PostalCode
                    FROM dbo.Customers AS C
                    LEFT JOIN dbo.CustomerAddresses AS A
                        ON C.CustomerID = A.CustomerID
                    WHERE C.UserID = @UserID
                    ORDER BY A.IsDefault DESC, A.AddressID DESC;";

                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", userID);
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show(
                        "Customer information was not found. Please complete your profile.",
                        "Customer Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                lblCustomerNameCheckout.Text = ReadColumn(reader, "FullName");
                lblContactNumberCheckout.Text = ReadColumn(reader, "ContactNumber");
                string province = ReadColumn(reader, "Province");
                txtDeliveryAddress.Text = string.Join(", ", new[]
                {
                    ReadColumn(reader, "Street"),
                    ReadColumn(reader, "Barangay"),
                    ReadColumn(reader, "Municipality"),
                    province,
                    ReadColumn(reader, "PostalCode")
                });

                if (string.IsNullOrWhiteSpace(txtDeliveryAddress.Text) ||
                    string.IsNullOrWhiteSpace(province) ||
                    string.IsNullOrWhiteSpace(lblContactNumberCheckout.Text))
                {
                    MessageBox.Show(
                        "Complete your contact number and delivery address in your profile before checkout.",
                        "Customer Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                try
                {
                    deliveryFee = GetDeliveryFee(province);
                    lblDeliveryFeeValue.Text = deliveryFee.ToString("0.00");
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Delivery Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customer information: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private bool LoadOrderSummary()
        {
            try
            {
                DataTable items = shoppingCartRepository.GetItems(
                    userID,
                    productID,
                    productQuantity);
                dgvOrderSummary.DataSource = items;
                if (dgvOrderSummary.Columns.Contains("ProductID"))
                    dgvOrderSummary.Columns["ProductID"].Visible = false;

                decimal subtotal = 0m;
                foreach (DataRow item in items.Rows)
                    subtotal += Convert.ToDecimal(item["LineTotal"]);

                lblSubTotal.Text = subtotal.ToString("0.00");
                lblTotal.Text = (subtotal + deliveryFee).ToString("0.00");
                if (items.Rows.Count == 0)
                {
                    MessageBox.Show(
                        productID.HasValue
                            ? "This product is unavailable or out of stock."
                            : "Your cart is empty.",
                        "Checkout Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the checkout summary: " + ex.Message,
                    "Checkout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        // LOAD PAYMENT METHODS
        private void LoadPaymentMethods()
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.AddRange(new object[]
            {
                "Cash",
                "GCash",
                "Bank Transfer",
                "Card"
            });

            try
            {
                string savedPaymentMethod = userService.GetCustomerPaymentMethod(userID).Trim();
                if (string.IsNullOrWhiteSpace(savedPaymentMethod))
                {
                    cmbPaymentMethod.SelectedIndex = -1;
                    return;
                }

                int savedMethodIndex = -1;
                for (int i = 0; i < cmbPaymentMethod.Items.Count; i++)
                {
                    if (string.Equals(
                        Convert.ToString(cmbPaymentMethod.Items[i]),
                        savedPaymentMethod,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        savedMethodIndex = i;
                        break;
                    }
                }

                if (savedMethodIndex < 0)
                {
                    cmbPaymentMethod.Items.Add(savedPaymentMethod);
                    savedMethodIndex = cmbPaymentMethod.Items.Count - 1;
                }

                cmbPaymentMethod.SelectedIndex = savedMethodIndex;
            }
            catch (Exception ex)
            {
                cmbPaymentMethod.SelectedIndex = -1;
                MessageBox.Show(
                    "Could not load your saved payment method: " + ex.Message,
                    "Payment Method",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // GET SELECTED PAYMENT METHOD
        private string? GetSelectedPaymentMethod()
        {
            if (cmbPaymentMethod.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a payment method.",
                    "Payment Method",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }

            return cmbPaymentMethod.SelectedItem?.ToString();
        }

        private decimal GetDeliveryFee(string province)
        {
            if (string.IsNullOrWhiteSpace(province))
                throw new InvalidOperationException("Please select a province.");

            string selectedProvince = province.Trim();

            Dictionary<string, decimal> rates =
                new Dictionary<string, decimal>(
                    StringComparer.OrdinalIgnoreCase)
            {
                { "Aklan", 50m },
                { "Antique", 100m },
                { "Capiz", 120m },
                { "Iloilo", 150m },
                { "Guimaras", 180m },
                { "Negros Occidental", 220m },
                { "Negros Oriental", 280m },
                { "Cebu", 300m },
                { "Bohol", 300m },
                { "Siquijor", 300m },
                { "Masbate", 300m },
                { "Romblon", 300m },
                { "Biliran", 320m },
                { "Leyte", 320m },
                { "Eastern Samar", 350m },
                { "Northern Samar", 350m },
                { "Samar", 350m },
                { "Southern Leyte", 350m },
                { "Metro Manila", 350m }
            };

            if (rates.TryGetValue(selectedProvince, out decimal fee))
                return fee;

            throw new InvalidOperationException(
                "Delivery fee is not yet available for " + selectedProvince + ".");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string? paymentMethod = GetSelectedPaymentMethod();
            if (string.IsNullOrWhiteSpace(paymentMethod))
                return;

            string[] addressParts = txtDeliveryAddress.Text.Split(',');
            if (addressParts.Length < 4 ||
                string.IsNullOrWhiteSpace(addressParts[0]) ||
                string.IsNullOrWhiteSpace(addressParts[3]))
            {
                MessageBox.Show(
                    "Enter the full delivery address as street, barangay, municipality, province, and optional postal code, separated by commas.",
                    "Delivery Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtDeliveryAddress.Focus();
                return;
            }

            try
            {
                deliveryFee = GetDeliveryFee(addressParts[3].Trim());
                lblDeliveryFeeValue.Text = deliveryFee.ToString("0.00");
                lblTotal.Text = (Convert.ToDecimal(lblSubTotal.Text) + deliveryFee).ToString("0.00");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Delivery Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Place this order using " + paymentMethod + " for ₱" +
                lblTotal.Text + "?",
                "Confirm Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
                return;

            button2.Enabled = false;
            try
            {
                long orderID = orderRepository.PlaceOrder(
                    userID,
                    paymentMethod,
                    deliveryFee,
                    productID,
                    productQuantity,
                    txtDeliveryAddress.Text.Trim());
                MessageBox.Show(
                    "Your order was placed successfully. Order number: " + orderID,
                    "Order Placed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not place your order: " + ex.Message,
                    "Checkout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                button2.Enabled = customerInformationAvailable;
            }
        }

        private static string ReadColumn(SqlDataReader reader, string columnName) =>
            reader[columnName] == DBNull.Value
                ? string.Empty
                : Convert.ToString(reader[columnName]) ?? string.Empty;

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void CheckoutForm_Load(object sender, EventArgs e)
        {
        }

        private void lblSubTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
