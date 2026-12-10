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
        public ProductDashboardForm()
        {
            InitializeComponent();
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
