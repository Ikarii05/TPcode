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
    public partial class AdminViewOrder : Form
    {
        private readonly OrderRepository orderRepository = new OrderRepository();

        public AdminViewOrder()
        {
            InitializeComponent();
            AppIcon.Apply(this);
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "All Orders",
                "Pending",
                "For Delivery",
                "Delivered"
            });
            cmbStatusFilter.SelectedIndex = 0;
            LoadOrders();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                string? statusFilter = cmbStatusFilter.SelectedIndex <= 0
                    ? null
                    : cmbStatusFilter.SelectedItem?.ToString();
                dgvOrder.DataSource = orderRepository.GetAdminOrders(statusFilter);
                if (dgvOrder.Columns.Contains("OrderID"))
                    dgvOrder.Columns["OrderID"].HeaderText = "Order #";
                if (dgvOrder.Columns.Contains("DateCreated"))
                    dgvOrder.Columns["DateCreated"].DefaultCellStyle.Format = "g";
                foreach (string columnName in new[] { "Subtotal", "DeliveryFee", "TotalAmount" })
                {
                    if (dgvOrder.Columns.Contains(columnName))
                        dgvOrder.Columns[columnName].DefaultCellStyle.Format = "₱#,##0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load orders: " + ex.Message,
                    "Order View Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
