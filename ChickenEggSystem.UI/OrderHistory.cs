using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.UI
{
    public partial class OrderHistory : Form
    {
        private readonly int? userID;
        private readonly OrderRepository orderRepository = new OrderRepository();

        public OrderHistory()
        {
            InitializeComponent();
            AppIcon.Apply(this);
            ConfigureOrderGrid();
        }

        public OrderHistory(int userID) : this()
        {
            this.userID = userID;
            LoadOrderHistory();
        }

        private void ConfigureOrderGrid()
        {
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.AllowUserToDeleteRows = false;
            dgvOrderHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrderHistory.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvOrderHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AppIcon.ApplyLavenderDataGridViewStyle(dgvOrderHistory);
            btnBack.Click += btnBack_Click;
        }

        private void LoadOrderHistory()
        {
            try
            {
                dgvOrderHistory.DataSource = orderRepository.GetOrderHistory(userID!.Value);
                if (dgvOrderHistory.Columns.Contains("OrderID"))
                    dgvOrderHistory.Columns["OrderID"].HeaderText = "Order #";
                if (dgvOrderHistory.Columns.Contains("DateCreated"))
                {
                    dgvOrderHistory.Columns["DateCreated"].HeaderText = "Order Date";
                    dgvOrderHistory.Columns["DateCreated"].DefaultCellStyle.Format = "g";
                }
                if (dgvOrderHistory.Columns.Contains("OrderStatus"))
                    dgvOrderHistory.Columns["OrderStatus"].HeaderText = "Order Status";
                if (dgvOrderHistory.Columns.Contains("PaymentMethod"))
                    dgvOrderHistory.Columns["PaymentMethod"].HeaderText = "Payment Method";
                if (dgvOrderHistory.Columns.Contains("ContactNumber"))
                    dgvOrderHistory.Columns["ContactNumber"].HeaderText = "Contact Number";

                if (dgvOrderHistory.Columns.Contains("Address"))
                {
                    dgvOrderHistory.Columns["Address"].HeaderText = "Address";
                    dgvOrderHistory.Columns["Address"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrderHistory.Columns["Address"].FillWeight = 180;
                }
                if (dgvOrderHistory.Columns.Contains("RecipientName"))
                {
                    dgvOrderHistory.Columns["RecipientName"].HeaderText = "Recipient Name";
                    dgvOrderHistory.Columns["RecipientName"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrderHistory.Columns["RecipientName"].FillWeight = 140;
                }
                if (dgvOrderHistory.Columns.Contains("OrderedProducts"))
                {
                    dgvOrderHistory.Columns["OrderedProducts"].HeaderText = "Ordered Products";
                    dgvOrderHistory.Columns["OrderedProducts"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrderHistory.Columns["OrderedProducts"].FillWeight = 180;
                }
                if (dgvOrderHistory.Columns.Contains("ItemPrices"))
                {
                    dgvOrderHistory.Columns["ItemPrices"].HeaderText = "Item Prices";
                    dgvOrderHistory.Columns["ItemPrices"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrderHistory.Columns["ItemPrices"].FillWeight = 200;
                }

                foreach (string columnName in new[]
                    { "Subtotal", "DeliveryFee", "TotalAmount" })
                {
                    if (dgvOrderHistory.Columns.Contains(columnName))
                    {
                        dgvOrderHistory.Columns[columnName].DefaultCellStyle.Format = "₱#,##0.00";
                    }
                }

                if (dgvOrderHistory.Columns.Contains("LineTotal"))
                    dgvOrderHistory.Columns["LineTotal"].Visible = false;

                if (dgvOrderHistory.Columns.Contains("TotalAmount"))
                    dgvOrderHistory.Columns["TotalAmount"].DisplayIndex =
                        dgvOrderHistory.Columns.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load your order history: " + ex.Message,
                    "Order History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
