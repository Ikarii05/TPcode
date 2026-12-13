using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.UI
{
    public class UserOrderHistoryForm : Form
    {
        private readonly int userID;
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly DataGridView dgvOrderHistory = new DataGridView();
        private readonly Button btnBack = new Button();
        private readonly Label lblTitle = new Label();

        public UserOrderHistoryForm(int userID)
        {
            this.userID = userID;
            InitializeForm();
            AppIcon.StandardizeFormLayout(this, ClientSize);
            AppIcon.Apply(this);
            LoadOrderHistory();
        }

        private void InitializeForm()
        {
            Text = "My Order History";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 450);
            ClientSize = new Size(1100, 600);

            lblTitle.Text = "MY ORDER HISTORY";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 18);

            dgvOrderHistory.Location = new Point(20, 60);
            dgvOrderHistory.Size = new Size(1040, 430);
            dgvOrderHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.AllowUserToDeleteRows = false;
            dgvOrderHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrderHistory.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvOrderHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnBack.Text = "Back to Profile";
            btnBack.Size = new Size(140, 36);
            btnBack.Location = new Point(20, 510);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.Click += btnBack_Click;

            Controls.Add(lblTitle);
            Controls.Add(dgvOrderHistory);
            Controls.Add(btnBack);
        }

        private void LoadOrderHistory()
        {
            try
            {
                dgvOrderHistory.DataSource = orderRepository.GetOrderHistory(userID);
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

                foreach (string columnName in new[] { "Subtotal", "DeliveryFee", "TotalAmount" })
                {
                    if (dgvOrderHistory.Columns.Contains(columnName))
                        dgvOrderHistory.Columns[columnName].DefaultCellStyle.Format = "₱#,##0.00";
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
