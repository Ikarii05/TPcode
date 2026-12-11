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
            AppIcon.Apply(this);
            this.userID = userID;
        }

        private void pnlLiveChicken_Click(object sender, EventArgs e)
        {
            OpenDestination(new ProductGroupProductsForm(2, "Live Chicken", userID));
        }

        private void pnlDressedChicken_Click(object sender, EventArgs e)
        {
            OpenDestination(new ProductGroupProductsForm(3, "Dressed Chicken", userID));
        }

        private void pnlEggs_Click(object sender, EventArgs e)
        {
            OpenDestination(new ProductGroupProductsForm(4, "Eggs", userID));
        }

        private void pnlHerbs_Click(object sender, EventArgs e)
        {
            OpenDestination(new ProductGroupProductsForm(5, "Herbs", userID));
        }

        private void OpenDestination(Form destination)
        {
            Hide();
            try
            {
                destination.ShowDialog(this);
            }
            finally
            {
                destination.Dispose();
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                }
            }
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

            OpenDestination(new WishlistForm(userID));
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            OpenDestination(new Cart(userID));
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            Hide();

            bool reopenUserProfile;
            do
            {
                using UserProfileForm userProfileForm = new UserProfileForm(userID);
                userProfileForm.ShowDialog(this);
                reopenUserProfile = false;

                if (userProfileForm.OpenNewAddressRequested)
                {
                    using NewAddress newAddressForm = new NewAddress(userID);
                    newAddressForm.ShowDialog(this);
                    reopenUserProfile = newAddressForm.ReturnToUserProfileRequested;
                }
                else if (userProfileForm.OpenOrderHistoryRequested)
                {
                    using OrderHistory orderHistoryForm = new OrderHistory(userID);
                    orderHistoryForm.ShowDialog(this);
                }
            }
            while (reopenUserProfile);

            if (!IsDisposed)
            {
                Show();
                Activate();
            }
        }

        private void ProductDashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
