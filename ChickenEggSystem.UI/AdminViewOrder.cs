using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
