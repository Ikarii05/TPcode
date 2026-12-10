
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
        private int userID;

        public CheckoutForm(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            LoadCustomerInformation();
            LoadPaymentMethods();
        }

        // LOAD CUSTOMER INFORMATION
        private void LoadCustomerInformation()
        {
            try
            {
                using (SqlConnection connection =
                       DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT TOP 1
                            C.FullName,
                            A.ContactNumber,
                            A.HouseNumber,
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

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@UserID", userID);

                        using (SqlDataReader reader =
                               command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblCustomerNameCheckout.Text =
                                    reader["FullName"].ToString();

                                lblContactNumberCheckout.Text =
                                    reader["ContactNumber"] == DBNull.Value
                                    ? "No contact number"
                                    : reader["ContactNumber"].ToString();

                                string houseNumber =
                                    reader["HouseNumber"] == DBNull.Value
                                    ? ""
                                    : reader["HouseNumber"].ToString();

                                string street =
                                    reader["Street"] == DBNull.Value
                                    ? ""
                                    : reader["Street"].ToString();

                                string barangay =
                                    reader["Barangay"] == DBNull.Value
                                    ? ""
                                    : reader["Barangay"].ToString();

                                string municipality =
                                    reader["Municipality"] == DBNull.Value
                                    ? ""
                                    : reader["Municipality"].ToString();

                                string province =
                                    reader["Province"] == DBNull.Value
                                    ? ""
                                    : reader["Province"].ToString();

                                string postalCode =
                                    reader["PostalCode"] == DBNull.Value
                                    ? ""
                                    : reader["PostalCode"].ToString();

                                lblAddressCheckout.Text =
                                    houseNumber + ", " +
                                    street + ", " +
                                    barangay + ", " +
                                    municipality + ", " +
                                    province + ", " +
                                    postalCode;
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Customer information was not found. " +
                                    "Please complete your profile.",
                                    "Customer Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customer information: " +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
        private string GetSelectedPaymentMethod()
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

            return cmbPaymentMethod.SelectedItem.ToString();
        }

        private decimal GetDeliveryFee(string province)
        {
            if (string.IsNullOrWhiteSpace(province))
                throw new Exception("Please select a province.");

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

            throw new Exception(
                "Delivery fee is not yet available for " +
                selectedProvince);
        }

        private void LoadDeliveryFee()
        {
            // We will connect this later.
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void CheckoutForm_Load(object sender, EventArgs e)
        {
        }
    }
}
