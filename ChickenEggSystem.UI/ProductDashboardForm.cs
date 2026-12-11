using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    public partial class ProductDashboardForm : Form
    {
        private readonly int userID;

        public ProductDashboardForm(int userID = 0)
        {
            InitializeComponent();
            this.userID = userID;
        }

        private void pnlLiveChicken_Click(object sender, EventArgs e)
        {
            ProductGroupProductsForm productsForm =
    new ProductGroupProductsForm(2, "Live Chicken");

            productsForm.ShowDialog();
        }

        private void pnlDressedChicken_Click(object sender, EventArgs e)
        {
            ProductGroupProductsForm productsForm =
    new ProductGroupProductsForm(3, "Dressed Chicken");

            productsForm.ShowDialog();
        }

        private void pnlEggs_Click(object sender, EventArgs e)
        {
            ProductGroupProductsForm productsForm =
    new ProductGroupProductsForm(4, "Eggs");

            productsForm.ShowDialog();
        }

        private void pnlHerbs_Click(object sender, EventArgs e)
        {
            ProductGroupProductsForm productsForm =
    new ProductGroupProductsForm(5, "Herbs");

            productsForm.ShowDialog();
        }

        private void btnWishlist_Click(object sender, EventArgs e)
        {
            if (userID <= 0)
            {
                MessageBox.Show(
                    "Unable to open your wishlist because the signed-in user could not be identified.",
                    "Wishlist Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using WishlistForm wishlistForm = new WishlistForm(userID);
            wishlistForm.ShowDialog(this);
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            using Cart cartForm = new Cart();
            cartForm.ShowDialog(this);
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            using UserProfileForm userProfileForm = new UserProfileForm(userID);
            userProfileForm.ShowDialog(this);
        }
    }
}
