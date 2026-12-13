using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.UI
{
    public partial class AdminViewOrder : Form
    {
        private const int WmNcLButtonDown = 0xA1;
        private const int HtCaption = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

        private readonly OrderRepository orderRepository = new OrderRepository();

        public AdminViewOrder()
        {
            InitializeComponent();
            AppIcon.Apply(this);
            titleBarIcon.Image = Icon?.ToBitmap();
            btnMinimizeWindow.Click += btnMinimizeWindow_Click;
            btnMaximizeRestoreWindow.Click += btnMaximizeRestoreWindow_Click;
            btnCloseWindow.Click += btnCloseWindow_Click;
            panelTitleBar.MouseDown += TitleBar_MouseDown;
            panelTitleBar.SizeChanged += panelTitleBar_SizeChanged;
            lblTitle.MouseDown += TitleBar_MouseDown;
            Resize += AdminViewOrder_Resize;
            LayoutWindowControls();
            UpdateMaximizeRestoreButton();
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

        private void btnMinimizeWindow_Click(object? sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizeRestoreWindow_Click(object? sender, EventArgs e)
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
            UpdateMaximizeRestoreButton();
        }

        private void btnCloseWindow_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void AdminViewOrder_Resize(object? sender, EventArgs e)
        {
            LayoutWindowControls();
            UpdateMaximizeRestoreButton();
        }

        private void panelTitleBar_SizeChanged(object? sender, EventArgs e)
        {
            LayoutWindowControls();
        }

        private void LayoutWindowControls()
        {
            const int buttonWidth = 42;
            const int buttonHeight = 36;
            int right = panelTitleBar.ClientSize.Width;

            btnCloseWindow.Bounds = new Rectangle(right - buttonWidth, 0, buttonWidth, buttonHeight);
            btnMaximizeRestoreWindow.Bounds = new Rectangle(right - buttonWidth * 2, 0, buttonWidth, buttonHeight);
            btnMinimizeWindow.Bounds = new Rectangle(right - buttonWidth * 3, 0, buttonWidth, buttonHeight);

            btnMinimizeWindow.Visible = true;
            btnMaximizeRestoreWindow.Visible = true;
            btnCloseWindow.Visible = true;
            btnMinimizeWindow.BringToFront();
            btnMaximizeRestoreWindow.BringToFront();
            btnCloseWindow.BringToFront();
        }

        private void UpdateMaximizeRestoreButton()
        {
            btnMaximizeRestoreWindow.Text = WindowState == FormWindowState.Maximized
                ? "❐"
                : "□";
        }

        private void TitleBar_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            SendMessage(Handle, WmNcLButtonDown, new IntPtr(HtCaption), IntPtr.Zero);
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
                UpdateTotalAmount();
                if (dgvOrder.Columns.Contains("OrderID"))
                    dgvOrder.Columns["OrderID"].HeaderText = "Order #";
                if (dgvOrder.Columns.Contains("DateCreated"))
                {
                    dgvOrder.Columns["DateCreated"].HeaderText = "Order Date";
                    dgvOrder.Columns["DateCreated"].DefaultCellStyle.Format = "g";
                }
                if (dgvOrder.Columns.Contains("OrderStatus"))
                    dgvOrder.Columns["OrderStatus"].HeaderText = "Order Status";
                if (dgvOrder.Columns.Contains("PaymentMethod"))
                    dgvOrder.Columns["PaymentMethod"].HeaderText = "Payment Method";
                if (dgvOrder.Columns.Contains("ContactNumber"))
                    dgvOrder.Columns["ContactNumber"].HeaderText = "Contact Number";
                if (dgvOrder.Columns.Contains("DateDelivered"))
                {
                    dgvOrder.Columns["DateDelivered"].HeaderText = "Delivered At";
                    dgvOrder.Columns["DateDelivered"].DefaultCellStyle.Format = "g";
                }
                if (dgvOrder.Columns.Contains("DeliveryAddress"))
                {
                    dgvOrder.Columns["DeliveryAddress"].HeaderText = "Address";
                    dgvOrder.Columns["DeliveryAddress"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrder.Columns["DeliveryAddress"].FillWeight = 180;
                }
                if (dgvOrder.Columns.Contains("RecipientName"))
                {
                    dgvOrder.Columns["RecipientName"].HeaderText = "Recipient Name";
                    dgvOrder.Columns["RecipientName"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrder.Columns["RecipientName"].FillWeight = 140;
                }
                if (dgvOrder.Columns.Contains("OrderedProducts"))
                {
                    dgvOrder.Columns["OrderedProducts"].HeaderText = "Ordered Products";
                    dgvOrder.Columns["OrderedProducts"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrder.Columns["OrderedProducts"].FillWeight = 180;
                }
                if (dgvOrder.Columns.Contains("ItemPrices"))
                {
                    dgvOrder.Columns["ItemPrices"].HeaderText = "Item Prices";
                    dgvOrder.Columns["ItemPrices"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvOrder.Columns["ItemPrices"].FillWeight = 180;
                }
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

        private void UpdateTotalAmount()
        {
            decimal totalAmount = 0m;
            if (dgvOrder.Columns.Contains("TotalAmount"))
            {
                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    if (!row.IsNewRow && row.Cells["TotalAmount"].Value is object value &&
                        value != DBNull.Value)
                    {
                        totalAmount += Convert.ToDecimal(value);
                    }
                }
            }

            lblTotalAmount.Text = $"Total Amount: ₱{totalAmount:N2}";
        }

        private void btnChangeOrderStatus_Click(object? sender, EventArgs e)
        {
            if (dgvOrder.CurrentRow == null || !dgvOrder.Columns.Contains("OrderID"))
            {
                MessageBox.Show(
                    "Select an order before changing its status.",
                    "No Order Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            long orderID;
            try
            {
                orderID = Convert.ToInt64(dgvOrder.CurrentRow.Cells["OrderID"].Value);
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                MessageBox.Show(
                    "The selected order has an invalid order number.",
                    "Invalid Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            DataGridViewRow selectedOrder = dgvOrder.CurrentRow;
            string currentStatus = GetOrderCellText(selectedOrder, "OrderStatus");
            string orderDetails = BuildSelectedOrderDetails(orderID, selectedOrder, currentStatus);
            string? newStatus = ChooseOrderStatus(currentStatus, orderDetails);
            if (newStatus == null || newStatus == currentStatus)
                return;

            try
            {
                if (!orderRepository.UpdateOrderStatus(orderID, newStatus))
                {
                    MessageBox.Show(
                        "The selected order could not be found. Refresh the list and try again.",
                        "Order Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    LoadOrders();
                    return;
                }

                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not update the order status: " + ex.Message,
                    "Order Status Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string BuildSelectedOrderDetails(
            long orderID,
            DataGridViewRow order,
            string currentStatus)
        {
            string address = GetOrderCellText(order, "DeliveryAddress");

            string dateCreated = GetOrderCellText(order, "DateCreated");
            if (DateTime.TryParse(dateCreated, out DateTime parsedDate))
                dateCreated = parsedDate.ToString("g");

            return $"Order #: {orderID}\r\n" +
                $"Recipient: {GetOrderCellText(order, "RecipientName")}\r\n" +
                $"Contact: {GetOrderCellText(order, "ContactNumber")}\r\n" +
                $"Address: {address}\r\n" +
                $"Date: {dateCreated}    Payment: {GetOrderCellText(order, "PaymentMethod")}\r\n" +
                $"Subtotal: {FormatOrderAmount(order, "Subtotal")}    Delivery: {FormatOrderAmount(order, "DeliveryFee")}    Total: {FormatOrderAmount(order, "TotalAmount")}\r\n" +
                $"Current status: {currentStatus}";
        }

        private static string GetOrderCellText(DataGridViewRow order, string columnName)
        {
            if (!order.DataGridView.Columns.Contains(columnName))
                return string.Empty;

            object? value = order.Cells[columnName].Value;
            return value == null || value == DBNull.Value
                ? string.Empty
                : Convert.ToString(value) ?? string.Empty;
        }

        private static string FormatOrderAmount(DataGridViewRow order, string columnName)
        {
            string value = GetOrderCellText(order, columnName);
            return decimal.TryParse(value, out decimal amount)
                ? amount.ToString("C2")
                : value;
        }

        private string? ChooseOrderStatus(string currentStatus, string orderDetails)
        {
            using Form statusDialog = new Form
            {
                Text = "Change Order Status",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(520, 300),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.LightPink
            };

            Label details = new Label
            {
                AutoSize = false,
                Location = new Point(18, 14),
                Size = new Size(484, 172),
                Text = orderDetails
            };
            Label prompt = new Label
            {
                AutoSize = true,
                Location = new Point(18, 194),
                Text = "Select the new status for this order:"
            };
            ComboBox statusChoice = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(18, 220),
                Size = new Size(484, 28)
            };
            statusChoice.Items.AddRange(new object[] { "Pending", "For Delivery", "Delivered" });
            int currentIndex = statusChoice.Items.IndexOf(currentStatus);
            statusChoice.SelectedIndex = currentIndex >= 0 ? currentIndex : 0;

            Button saveButton = new Button
            {
                DialogResult = DialogResult.OK,
                Location = new Point(312, 258),
                Size = new Size(90, 30),
                Text = "Save"
            };
            Button cancelButton = new Button
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(412, 258),
                Size = new Size(90, 30),
                Text = "Cancel"
            };

            statusDialog.Controls.Add(details);
            statusDialog.Controls.Add(prompt);
            statusDialog.Controls.Add(statusChoice);
            statusDialog.Controls.Add(saveButton);
            statusDialog.Controls.Add(cancelButton);
            statusDialog.AcceptButton = saveButton;
            statusDialog.CancelButton = cancelButton;

            return statusDialog.ShowDialog(this) == DialogResult.OK
                ? statusChoice.SelectedItem?.ToString()
                : null;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
