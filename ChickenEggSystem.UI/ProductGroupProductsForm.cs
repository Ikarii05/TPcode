using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ChickenEggSystem.BLL;
using ChickenEggSystem.DAL;
namespace ChickenEggSystem.UI
{
    public partial class ProductGroupProductsForm : Form
    {
        private readonly int currentUserID;
        private int productGroupID;
        private long selectedProductID;
        private string selectedProductName;
        private decimal selectedProductPrice;
        private DataTable? currentProducts;
        private readonly ProductService productService =
    new ProductService();
        private readonly WishlistRepository wishlistRepository =
            new WishlistRepository();
        private readonly ShoppingCartRepository shoppingCartRepository =
            new ShoppingCartRepository();
        public ProductGroupProductsForm(int groupID, string groupName, int userID)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            LayoutProductGroupContents();
            if (Controls["AppFormContent"] is Control contentPanel)
                contentPanel.SizeChanged += (_, _) => LayoutProductGroupContents();

            currentUserID = userID;
            productGroupID = groupID;
            lstCategories.DrawMode = DrawMode.OwnerDrawVariable;
            lstCategories.MeasureItem += lstCategories_MeasureItem;
            lstCategories.DrawItem += lstCategories_DrawItem;
            cmbSortBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortBy.Items.AddRange(new object[]
            {
                "Name (A to Z)",
                "Price (Low to High)",
                "Price (High to Low)",
                "Stock (Low to High)",
                "Stock (High to Low)"
            });
            cmbSortBy.SelectedIndex = 0;
            cmbSortBy.SelectedIndexChanged += cmbSortBy_SelectedIndexChanged;
            dgvProducts.DataBindingComplete += dgvProducts_DataBindingComplete;

            bool herbsUnavailable = productGroupID == 5;
            btnAddToWishlist.Enabled = true;
            btnAddToCart.Enabled = !herbsUnavailable;
            btnBuyNow.Enabled = !herbsUnavailable;
            lblGroupTitle.Text = groupName.ToUpper() + " PRODUCTS" +
                (herbsUnavailable ? " (UNAVAILABLE TO CUSTOMERS)" : "");
            LoadGroupData();
            lstCategories.SelectedIndexChanged += lstCategories_SelectedIndexChanged;
        }

        private void LayoutProductGroupContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            const int margin = 28;
            const int categoryWidth = 250;
            const int columnGap = 8;
            const int gridTop = 132;
            const int bottomMargin = 16;
            const int buttonHeight = 40;
            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;
            int buttonTop = contentHeight - buttonHeight - bottomMargin;
            int gridBottom = buttonTop - 24;

            lblGroupTitle.Location = new Point(
                (contentWidth - lblGroupTitle.Width) / 2,
                12);
            lstCategories.Location = new Point(margin, gridTop);
            lstCategories.HorizontalScrollbar = false;
            lstCategories.Size = new Size(
                categoryWidth,
                Math.Max(120, gridBottom - gridTop));
            dgvProducts.Location = new Point(margin + categoryWidth + columnGap, gridTop);
            cmbSortBy.Location = new Point(dgvProducts.Left, gridTop - 30);
            cmbSortBy.Size = new Size(220, 25);
            dgvProducts.Size = new Size(
                Math.Max(200, contentWidth - dgvProducts.Left - margin),
                Math.Max(120, gridBottom - gridTop));

            btnBack.Location = new Point(margin, buttonTop);
            btnBack.Size = new Size(200, buttonHeight);
            btnAddToWishlist.Location = new Point(
                contentWidth / 3 - btnAddToWishlist.Width / 2,
                buttonTop);
            btnAddToWishlist.Size = new Size(200, buttonHeight);
            btnAddToCart.Location = new Point(
                contentWidth * 2 / 3 - btnAddToCart.Width / 2,
                buttonTop);
            btnAddToCart.Size = new Size(200, buttonHeight);
            btnBuyNow.Location = new Point(
                contentWidth - margin - btnBuyNow.Width,
                buttonTop);
            btnBuyNow.Size = new Size(200, buttonHeight);
        }

        private void lstCategories_MeasureItem(object? sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstCategories.Items.Count)
                return;

            string text = Convert.ToString(lstCategories.GetItemText(lstCategories.Items[e.Index])) ?? string.Empty;
            Size measured = TextRenderer.MeasureText(
                text,
                lstCategories.Font,
                new Size(Math.Max(1, lstCategories.ClientSize.Width - 12), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            e.ItemHeight = Math.Max(lstCategories.Font.Height + 6, measured.Height + 6);
        }

        private void lstCategories_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstCategories.Items.Count)
                return;

            e.DrawBackground();
            string text = Convert.ToString(lstCategories.GetItemText(lstCategories.Items[e.Index])) ?? string.Empty;
            Rectangle textBounds = new Rectangle(
                e.Bounds.Left + 4,
                e.Bounds.Top + 3,
                Math.Max(1, e.Bounds.Width - 8),
                Math.Max(1, e.Bounds.Height - 6));
            TextRenderer.DrawText(
                e.Graphics,
                text,
                e.Font,
                textBounds,
                e.ForeColor,
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            e.DrawFocusRectangle();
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
                currentProducts = null;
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

            if (productGroupID == 2 && products.Rows.Count == 0)
            {
                productService.GetBreedsByProductCategory(productGroupID, categoryID);
                products = productService.GetProductsByCategory(productGroupID, categoryID);
            }
            else if (productGroupID == 4 && products.Rows.Count == 0)
            {
                currentProducts = productService.GetBreedsByProductCategory(
                    productGroupID,
                    categoryID);
                ApplyProductSort();
                btnAddToWishlist.Enabled = true;
                return;
            }

            currentProducts = products;
            ApplyProductSort();
            btnAddToWishlist.Enabled = true;
        }

        private void cmbSortBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyProductSort();
        }

        private void ApplyProductSort()
        {
            if (currentProducts == null)
                return;

            string sortExpression = cmbSortBy.SelectedIndex switch
            {
                0 when currentProducts.Columns.Contains("ProductName") => "ProductName ASC",
                0 when currentProducts.Columns.Contains("BreedName") => "BreedName ASC",
                1 when currentProducts.Columns.Contains("SellingPrice") => "SellingPrice ASC",
                2 when currentProducts.Columns.Contains("SellingPrice") => "SellingPrice DESC",
                3 when currentProducts.Columns.Contains("AvailableStock") => "AvailableStock ASC",
                4 when currentProducts.Columns.Contains("AvailableStock") => "AvailableStock DESC",
                _ => string.Empty
            };

            currentProducts.DefaultView.Sort = sortExpression;
            dgvProducts.DataSource = currentProducts.DefaultView;
        }

        private void dgvProducts_DataBindingComplete(
            object? sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            ConfigureProductGridColumns();
        }

        private void ConfigureProductGridColumns()
        {
            foreach (DataGridViewColumn column in dgvProducts.Columns)
            {
                bool shouldHide = column.Name switch
                {
                    "BreedID" => productGroupID == 2,
                    "ProductID" => productGroupID == 2 || productGroupID == 3 || productGroupID == 4 || productGroupID == 5,
                    "CategoryName" => productGroupID == 3 || productGroupID == 5,
                    "InventoryUnit" => productGroupID == 4,
                    "QuantityReserved" or "QuantityOnHand" => productGroupID == 3 || productGroupID == 4 || productGroupID == 5,
                    _ => false
                };
                column.Visible = !shouldHide;

                switch (column.Name)
                {
                    case "ProductCode":
                        column.HeaderText = "Product Code";
                        column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        column.FillWeight = 150;
                        break;
                    case "ProductName":
                        column.HeaderText = "Product Name";
                        column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        column.FillWeight = 180;
                        break;
                    case "ProductDescription":
                        column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        column.FillWeight = 200;
                        break;
                    case "ProductCategory":
                        column.HeaderText = "Category";
                        break;
                    case "SellingPrice":
                        column.HeaderText = "Price";
                        column.DefaultCellStyle.Format = "₱#,##0.00";
                        break;
                }
            }

            dgvProducts.AutoSizeRowsMode = dgvProducts.DataSource == null
                ? DataGridViewAutoSizeRowsMode.None
                : DataGridViewAutoSizeRowsMode.AllCells;
        }

        private bool EnsureProductAvailableForCustomers()
        {
            if (productGroupID != 5)
            {
                return true;
            }

            MessageBox.Show(
                "Herb products are currently unavailable to customers.",
                "Products Unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return false;
        }

        private bool GetSelectedProduct()
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a product first.",
                    "Product Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            DataGridViewRow row = dgvProducts.CurrentRow;

            if (!dgvProducts.Columns.Contains("ProductID") ||
                !dgvProducts.Columns.Contains("ProductName") ||
                !dgvProducts.Columns.Contains("SellingPrice"))
            {
                MessageBox.Show(
                    "This selection shows breed information and cannot be added to the wishlist.",
                    "Not a Purchasable Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return false;
            }

            if (row.Cells["ProductID"].Value == null ||
                row.Cells["ProductID"].Value == DBNull.Value)
            {
                MessageBox.Show("Invalid product selection.");
                return false;
            }

            selectedProductID = Convert.ToInt64(
                row.Cells["ProductID"].Value
            );

            selectedProductName = Convert.ToString(
                row.Cells["ProductName"].Value
            ) ?? "";

            selectedProductPrice = Convert.ToDecimal(
                row.Cells["SellingPrice"].Value
            );

            return true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ProductGroupProductsForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (!EnsureProductAvailableForCustomers())
                return;

            if (!GetSelectedProduct())
                return;

            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Unable to add this product because the signed-in user could not be identified.",
                    "Cart Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int availableStock = shoppingCartRepository.GetAvailableStock(selectedProductID);
                int? quantity = PromptForQuantity(availableStock);
                if (!quantity.HasValue)
                    return;

                shoppingCartRepository.AddProduct(currentUserID, selectedProductID, quantity.Value);
                MessageBox.Show(
                    quantity.Value + " item(s) added to your cart.",
                    "Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add the product to your cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            if (!EnsureProductAvailableForCustomers())
                return;

            if (!GetSelectedProduct())
                return;

            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Unable to continue because the signed-in user could not be identified.",
                    "Checkout Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int availableStock = shoppingCartRepository.GetAvailableStock(selectedProductID);
                int? quantity = PromptForQuantity(availableStock);
                if (!quantity.HasValue)
                    return;

                using CheckoutForm checkoutForm = new CheckoutForm(
                    currentUserID,
                    selectedProductID,
                    quantity.Value);
                checkoutForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not check product availability: " + ex.Message,
                    "Checkout Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? PromptForQuantity(int availableStock)
        {
            if (availableStock < 1)
            {
                MessageBox.Show(
                    "This product is currently out of stock or unavailable.",
                    "Product Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }

            using Form quantityForm = new Form
            {
                Text = "Select Quantity",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.LightPink,
                ClientSize = new Size(310, 175)
            };

            Label prompt = new Label
            {
                Text = "How many would you like? (Available: " + availableStock + ")",
                AutoSize = true,
                Location = new Point(15, 15)
            };
            NumericUpDown quantityInput = new NumericUpDown
            {
                Minimum = 1,
                Maximum = availableStock,
                Value = 1,
                Location = new Point(18, 48),
                Width = 270
            };
            Label totalPrice = new Label
            {
                AutoSize = true,
                Location = new Point(18, 82)
            };
            void UpdateTotalPrice(object? sender, EventArgs e)
            {
                totalPrice.Text = "Total: ₱" + (selectedProductPrice * quantityInput.Value).ToString("N2");
            }
            quantityInput.ValueChanged += UpdateTotalPrice;
            UpdateTotalPrice(quantityInput, EventArgs.Empty);

            Button confirmButton = new Button
            {
                Text = "Continue",
                DialogResult = DialogResult.OK,
                Location = new Point(105, 125),
                Width = 85
            };
            Button cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(200, 125),
                Width = 85
            };

            quantityForm.Controls.Add(prompt);
            quantityForm.Controls.Add(quantityInput);
            quantityForm.Controls.Add(totalPrice);
            quantityForm.Controls.Add(confirmButton);
            quantityForm.Controls.Add(cancelButton);
            quantityForm.AcceptButton = confirmButton;
            quantityForm.CancelButton = cancelButton;
            AppIcon.ApplyButtonHover(quantityForm);

            return quantityForm.ShowDialog(this) == DialogResult.OK
                ? decimal.ToInt32(quantityInput.Value)
                : null;
        }

        private void AddSelectedBreedToWishlist()
        {
            if (dgvProducts.CurrentRow == null ||
                !dgvProducts.Columns.Contains("BreedID") ||
                dgvProducts.CurrentRow.Cells["BreedID"].Value == null ||
                dgvProducts.CurrentRow.Cells["BreedID"].Value == DBNull.Value)
            {
                MessageBox.Show(
                    "Please select a valid chicken breed first.",
                    "Breed Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Unable to add this breed because the signed-in user could not be identified.",
                    "Wishlist Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!TryGetSelectedCategoryID(out int categoryID))
            {
                MessageBox.Show(
                    "Unable to determine the selected chicken category.",
                    "Wishlist Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                int breedID = Convert.ToInt32(
                    dgvProducts.CurrentRow.Cells["BreedID"].Value
                );
                BreedWishlistAddResult result = wishlistRepository.AddBreed(
                    currentUserID,
                    breedID,
                    categoryID);

                if (result == BreedWishlistAddResult.CustomerProfileMissing)
                {
                    MessageBox.Show(
                        "No customer profile is linked to this account. Please contact an administrator.",
                        "Customer Profile Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                MessageBox.Show(
                    result == BreedWishlistAddResult.Added
                        ? "Chicken breed added to your wishlist."
                        : "This chicken breed is already in your wishlist.",
                    "Wishlist",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add the chicken breed to your wishlist: " + ex.Message,
                    "Wishlist Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnAddToWishlist_Click(object sender, EventArgs e)
        {
            if (productGroupID == 2 &&
                dgvProducts.Columns.Contains("BreedID") &&
                !dgvProducts.Columns.Contains("ProductID"))
            {
                AddSelectedBreedToWishlist();
                return;
            }

            if (!GetSelectedProduct())
                return;

            if (currentUserID <= 0)
            {
                MessageBox.Show(
                    "Unable to add this product because the signed-in user could not be identified.",
                    "Wishlist Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using SqlConnection connection = DatabaseConnection.GetConnection();
                connection.Open();

                using SqlTransaction transaction = connection.BeginTransaction();

                int customerID;
                using (SqlCommand customerCommand = new SqlCommand(
                    "SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID;",
                    connection,
                    transaction))
                {
                    customerCommand.Parameters.AddWithValue("@UserID", currentUserID);
                    object? customerResult = customerCommand.ExecuteScalar();
                    if (customerResult == null || customerResult == DBNull.Value)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            "No customer profile is linked to this account. Please contact an administrator.",
                            "Customer Profile Required",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    customerID = Convert.ToInt32(customerResult);
                }

                long wishlistID;
                using (SqlCommand wishlistCommand = new SqlCommand(
                    "SELECT WishlistID FROM dbo.Wishlists WITH (UPDLOCK, HOLDLOCK) WHERE CustomerID = @CustomerID;",
                    connection,
                    transaction))
                {
                    wishlistCommand.Parameters.AddWithValue("@CustomerID", customerID);
                    object? wishlistResult = wishlistCommand.ExecuteScalar();
                    if (wishlistResult == null || wishlistResult == DBNull.Value)
                    {
                        wishlistCommand.CommandText = @"
                            INSERT INTO dbo.Wishlists (CustomerID)
                            VALUES (@CustomerID);
                            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
                        wishlistID = Convert.ToInt64(wishlistCommand.ExecuteScalar());
                    }
                    else
                    {
                        wishlistID = Convert.ToInt64(wishlistResult);
                    }
                }

                using (SqlCommand itemCommand = new SqlCommand(
                    @"IF EXISTS (
                          SELECT 1 FROM dbo.WishlistItems WITH (UPDLOCK, HOLDLOCK)
                          WHERE WishlistID = @WishlistID AND ProductID = @ProductID
                      )
                      BEGIN
                          SELECT CAST(0 AS BIT);
                      END
                      ELSE
                      BEGIN
                          INSERT INTO dbo.WishlistItems (WishlistID, ProductID)
                          VALUES (@WishlistID, @ProductID);
                          SELECT CAST(1 AS BIT);
                      END;",
                    connection,
                    transaction))
                {
                    itemCommand.Parameters.AddWithValue("@WishlistID", wishlistID);
                    itemCommand.Parameters.AddWithValue("@ProductID", selectedProductID);
                    bool added = Convert.ToBoolean(itemCommand.ExecuteScalar());
                    transaction.Commit();

                    MessageBox.Show(
                        added
                            ? "Product added to your wishlist."
                            : "This product is already in your wishlist.",
                        "Wishlist",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add the product to your wishlist: " + ex.Message,
                    "Wishlist Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
