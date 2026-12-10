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
            lstCategories.SelectedIndexChanged += lstCategories_SelectedIndexChanged;

            lblGroupTitle.Text = groupName.ToUpper() + " PRODUCTS";
            LoadGroupData();
        }
        private void LoadGroupData()
        {
            lstCategories.DisplayMember = "CategoryName";
            lstCategories.ValueMember = "CategoryID";
            lstCategories.DataSource =
                productService.GetCategoriesByGroup(productGroupID);

            if (TryGetSelectedCategoryID(out int categoryID))
            {
                LoadProductsByCategory(categoryID);
            }
            else
            {
                dgvProducts.DataSource = null;
            }
        }

        private void lstCategories_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (TryGetSelectedCategoryID(out int categoryID))
            {
                LoadProductsByCategory(categoryID);
            }
        }

        private bool TryGetSelectedCategoryID(out int categoryID)
        {
            if (lstCategories.SelectedItem is DataRowView selectedRow &&
                selectedRow.Row["CategoryID"] != DBNull.Value)
            {
                categoryID = Convert.ToInt32(selectedRow.Row["CategoryID"]);
                return categoryID > 0;
            }

            if (lstCategories.SelectedValue is int selectedValue)
            {
                categoryID = selectedValue;
                return categoryID > 0;
            }

            categoryID = 0;
            return false;
        }

        private void LoadProductsByCategory(int categoryID)
        {
            DataTable products = productService.GetProductsByCategory(
                productGroupID,
                categoryID);

            if ((productGroupID == 2 || productGroupID == 4) &&
                products.Rows.Count == 0)
            {
                dgvProducts.DataSource = productService.GetBreedsByProductCategory(
                    productGroupID,
                    categoryID);
                return;
            }

            dgvProducts.DataSource = products;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }
    }
}
