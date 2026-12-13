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
    public partial class Cart : Form
    {
        private readonly int userID;
        private readonly ShoppingCartRepository shoppingCartRepository =
            new ShoppingCartRepository();

        public Cart(int userID)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            this.userID = userID;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LayoutCartContents();
            if (Controls["AppFormContent"] is Control contentPanel)
                contentPanel.SizeChanged += (_, _) => LayoutCartContents();
            LoadCart();
        }

        private void LayoutCartContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            const int margin = 60;
            const int actionButtonWidth = 210;
            const int actionButtonHeight = 44;
            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;
            int gridTop = 66;
            int gridBottomMargin = 170;
            int gridHeight = Math.Max(180, contentHeight - gridTop - gridBottomMargin);

            label1.Location = new Point((contentWidth - label1.Width) / 2, 14);
            dgvCart.Location = new Point(margin, gridTop);
            dgvCart.Size = new Size(contentWidth - margin * 2, gridHeight);

            int subtotalTop = dgvCart.Bottom + 16;
            label2.Location = new Point(margin + 36, subtotalTop);
            label3.Location = new Point(contentWidth - margin - label3.Width, subtotalTop);
            label4.Location = new Point(label3.Left - label4.Width - 10, subtotalTop);

            int buttonTop = contentHeight - actionButtonHeight - 24;
            btnBack.Size = new Size(actionButtonWidth, actionButtonHeight);
            btnRemove.Size = new Size(actionButtonWidth, actionButtonHeight);
            button2.Size = new Size(actionButtonWidth, actionButtonHeight);
            btnBack.Location = new Point(contentWidth / 6 - actionButtonWidth / 2, buttonTop);
            btnRemove.Location = new Point(contentWidth / 2 - actionButtonWidth / 2, buttonTop);
            button2.Location = new Point(contentWidth * 5 / 6 - actionButtonWidth / 2, buttonTop);
        }

        private void LoadCart()
        {
            try
            {
                DataTable cartItems = shoppingCartRepository.GetItems(userID);
                dgvCart.DataSource = cartItems;
                if (dgvCart.Columns.Contains("ProductID"))
                    dgvCart.Columns["ProductID"].Visible = false;
                if (dgvCart.Columns.Contains("LineTotal"))
                    dgvCart.Columns["LineTotal"].DefaultCellStyle.Format = "0.00";

                decimal subtotal = 0m;
                foreach (DataRow item in cartItems.Rows)
                    subtotal += Convert.ToDecimal(item["LineTotal"]);

                label3.Text = subtotal.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load your cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0 ||
                !dgvCart.Columns.Contains("ProductID"))
            {
                MessageBox.Show(
                    "Select an item to remove from your cart.",
                    "Remove Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                long productID = Convert.ToInt64(
                    dgvCart.SelectedRows[0].Cells["ProductID"].Value);
                if (!shoppingCartRepository.RemoveProduct(userID, productID))
                {
                    MessageBox.Show(
                        "That item is no longer in your active cart.",
                        "Remove Item",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadCart();
                    return;
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not remove the item from your cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvCart.DataSource is not DataTable cartItems || cartItems.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Your cart is empty.",
                    "Checkout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            Hide();
            try
            {
                using CheckoutForm checkoutForm = new CheckoutForm(userID);
                checkoutForm.ShowDialog();
            }
            finally
            {
                Close();
            }
        }
    }
}
