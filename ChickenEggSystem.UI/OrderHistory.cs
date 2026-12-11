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
            dgvOrderHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderHistory.BackgroundColor = Color.PaleVioletRed;
            dgvOrderHistory.DefaultCellStyle.BackColor = Color.LavenderBlush;
            dgvOrderHistory.DefaultCellStyle.SelectionBackColor = Color.DeepPink;
            dgvOrderHistory.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvOrderHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.HotPink;
            dgvOrderHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrderHistory.EnableHeadersVisualStyles = false;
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
                    dgvOrderHistory.Columns["DateCreated"].DefaultCellStyle.Format = "g";

                foreach (string columnName in new[]
                    { "UnitPrice", "LineTotal", "Subtotal", "DeliveryFee", "TotalAmount" })
                {
                    if (dgvOrderHistory.Columns.Contains(columnName))
                    {
                        dgvOrderHistory.Columns[columnName].DefaultCellStyle.Format = "₱#,##0.00";
                    }
                }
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
