using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChickenEggSystem.BLL;
namespace ChickenEggSystem.UI
{
    public partial class ProductGroupProductsForm : Form
    {
        private int productGroupID;
        private readonly ProductService productService =
    new ProductService();
        public ProductGroupProductsForm(int groupID, string groupName)
        {

            InitializeComponent();

            productGroupID = groupID;

            lblGroupTitle.Text = groupName.ToUpper() + " PRODUCTS";
            LoadGroupData();
        }
        private void LoadGroupData()
        {
            // Load categories for the selected product group
            lstCategories.DataSource =
                productService.GetCategoriesByGroup(productGroupID);

            lstCategories.DisplayMember = "CategoryName";
            lstCategories.ValueMember = "CategoryID";

            // Load products for the selected product group
            dgvProducts.DataSource =
                productService.GetProductsByGroup(productGroupID);
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }
    }
}
