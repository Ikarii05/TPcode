
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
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
        private decimal deliveryFee;
        private bool customerInformationAvailable;

        public CheckoutForm(int userID, long? productID = null, int productQuantity = 1)
        {
            InitializeComponent();
            AppIcon.Apply(this);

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
                string street = ReadColumn(reader, "Street");
                string barangay = ReadColumn(reader, "Barangay");
                string municipality = ReadColumn(reader, "Municipality");
                string province = ReadColumn(reader, "Province");
                string postalCode = ReadColumn(reader, "PostalCode");
                lblAddressCheckout.Text = string.Join(", ", new[]
                    { street, barangay, municipality, province, postalCode }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));

                if (string.IsNullOrWhiteSpace(street) ||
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

            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("GCash");
            cmbPaymentMethod.Items.Add("Bank Transfer");

            cmbPaymentMethod.SelectedIndex = -1;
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
                    productQuantity);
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
    }
}
