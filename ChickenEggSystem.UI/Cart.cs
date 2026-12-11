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
            LoadCart();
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
