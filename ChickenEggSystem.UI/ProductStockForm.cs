using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ChickenEggSystem.BLL;

namespace ChickenEggSystem.UI
{
    public partial class ProductStockForm : Form
    {
        private readonly ProductService productService = new ProductService();

        public ProductStockForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);

            cmbProductCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            dtgridProducts.ReadOnly = true;
            dtgridProducts.AllowUserToAddRows = false;
            dtgridProducts.AllowUserToDeleteRows = false;
            dtgridProducts.MultiSelect = false;
            dtgridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgridProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AppIcon.ApplyLavenderDataGridViewStyle(dtgridProducts);

            cmbProductCategory.SelectedIndexChanged += (_, _) => LoadProducts();
            btnAddStock.Click += btnAddStock_Click;
            btnSetPrice.Click += btnSetPrice_Click;
            btnAddProduct.Click += btnAddProduct_Click;
            btnEditProductDetails.Click += btnEditProductDetails_Click;
            btnRemoveProduct.Click += btnRemoveProduct_Click;
            BACK.Click += (_, _) => Close();

            LayoutProductStockContents();
            if (Controls["AppFormContent"] is Control contentPanel)
                contentPanel.SizeChanged += (_, _) => LayoutProductStockContents();

            LoadCategories();
        }

        private void LayoutProductStockContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            const int horizontalMargin = 40;
            const int filterTop = 24;
            const int gridTop = 76;
            const int maxButtonWidth = 190;
            const int buttonHeight = 40;
            const int buttonGap = 14;
            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;

            cmbProductCategory.Size = new Size(260, cmbProductCategory.Height);
            cmbProductCategory.Location = new Point(horizontalMargin, filterTop);

            int buttonCount = 6;
            int buttonWidth = Math.Max(110, Math.Min(
                maxButtonWidth,
                (contentWidth - horizontalMargin * 2 - (buttonCount - 1) * buttonGap) / buttonCount));
            int buttonGroupWidth = buttonCount * buttonWidth + (buttonCount - 1) * buttonGap;
            int buttonLeft = Math.Max(horizontalMargin, (contentWidth - buttonGroupWidth) / 2);
            int buttonTop = contentHeight - buttonHeight - 24;
            dtgridProducts.Location = new Point(horizontalMargin, gridTop);
            dtgridProducts.Size = new Size(
                Math.Max(200, contentWidth - horizontalMargin * 2),
                Math.Max(140, buttonTop - gridTop - 20));

            Button[] actionButtons =
            {
                btnAddStock,
                btnSetPrice,
                btnEditProductDetails,
                btnAddProduct,
                btnRemoveProduct,
                BACK
            };
            for (int i = 0; i < actionButtons.Length; i++)
            {
                actionButtons[i].Size = new Size(buttonWidth, buttonHeight);
                actionButtons[i].Location = new Point(
                    buttonLeft + i * (buttonWidth + buttonGap),
                    buttonTop);
            }
        }

        private void LoadCategories()
        {
            try
            {
                DataTable categories = productService.GetProductStockCategories();
                DataRow allCategories = categories.NewRow();
                allCategories["CategoryID"] = DBNull.Value;
                allCategories["CategoryName"] = "All Categories";
                categories.Rows.InsertAt(allCategories, 0);

                cmbProductCategory.DisplayMember = "CategoryName";
                cmbProductCategory.ValueMember = "CategoryID";
                cmbProductCategory.DataSource = categories;
                cmbProductCategory.SelectedIndex = 0;
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load product categories: " + ex.Message,
                    "Product Stock Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                int? categoryID = cmbProductCategory.SelectedValue is int selectedCategoryID
                    ? selectedCategoryID
                    : null;
                dtgridProducts.DataSource = productService.GetProductStockItems(categoryID);

                foreach (string columnName in new[] { "ProductID" })
                {
                    if (dtgridProducts.Columns.Contains(columnName))
                        dtgridProducts.Columns[columnName].Visible = false;
                }
                SetHeader("ProductCode", "Product Code");
                SetHeader("ProductName", "Product Name");
                SetHeader("GroupName", "Product Group");
                SetHeader("CategoryName", "Category");
                SetHeader("ProductDescription", "Description");
                SetHeader("SalesUnit", "Unit");
                SetHeader("QuantityOnHand", "Quantity On Hand");
                SetHeader("QuantityReserved", "Reserved");
                SetHeader("AvailableStock", "Available Stock");

                if (dtgridProducts.Columns.Contains("SellingPrice"))
                    dtgridProducts.Columns["SellingPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                foreach (string columnName in new[] { "ProductCode", "ProductName", "ProductDescription" })
                {
                    if (dtgridProducts.Columns.Contains(columnName))
                        dtgridProducts.Columns[columnName].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load products: " + ex.Message,
                    "Product Stock Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dtgridProducts.Columns.Contains(columnName))
                dtgridProducts.Columns[columnName].HeaderText = headerText;
        }

        private bool TryGetSelectedProductID(out long productID)
        {
            productID = 0;
            if (dtgridProducts.CurrentRow == null ||
                !dtgridProducts.Columns.Contains("ProductID") ||
                dtgridProducts.CurrentRow.Cells["ProductID"].Value == null ||
                dtgridProducts.CurrentRow.Cells["ProductID"].Value == DBNull.Value)
            {
                MessageBox.Show(
                    "Select a product first.",
                    "Product Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }

            productID = Convert.ToInt64(dtgridProducts.CurrentRow.Cells["ProductID"].Value);
            return true;
        }

        private void btnAddStock_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedProductID(out long productID))
                return;

            decimal? quantity = PromptForAmount("Add Stock", "Quantity to add:");
            if (!quantity.HasValue)
                return;

            try
            {
                productService.AddProductStock(productID, quantity.Value);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add stock: " + ex.Message, "Stock Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditProductDetails_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedProductID(out long productID))
                return;

            DataGridViewRow selectedRow = dtgridProducts.CurrentRow!;
            if (!dtgridProducts.Columns.Contains("CategoryName") ||
                !dtgridProducts.Columns.Contains("SalesUnit"))
            {
                MessageBox.Show(
                    "The selected product details are unavailable. Reload the product list and try again.",
                    "Product Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using Form dialog = CreateEditProductDialog(selectedRow);
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ComboBox category = (ComboBox)dialog.Controls["ProductCategoryInput"]!;
                ComboBox unit = (ComboBox)dialog.Controls["ProductUnitInput"]!;
                TextBox code = (TextBox)dialog.Controls["ProductCodeInput"]!;
                TextBox name = (TextBox)dialog.Controls["ProductNameInput"]!;
                TextBox description = (TextBox)dialog.Controls["ProductDescriptionInput"]!;

                if (category.SelectedValue is not int categoryID || unit.SelectedValue is not int unitID)
                    throw new InvalidOperationException("Select a product category and unit.");

                if (!productService.UpdateProductDetails(
                    productID, categoryID, code.Text, name.Text, description.Text, unitID))
                {
                    throw new InvalidOperationException("The selected product is no longer active.");
                }

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update product details: " + ex.Message, "Edit Product Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetPrice_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedProductID(out long productID))
                return;

            decimal currentPrice = Convert.ToDecimal(dtgridProducts.CurrentRow!.Cells["SellingPrice"].Value);
            decimal? price = PromptForAmount("Set Price", "New selling price:", currentPrice);
            if (!price.HasValue)
                return;

            try
            {
                if (!productService.UpdateProductPrice(productID, price.Value))
                    throw new InvalidOperationException("The selected product is no longer active.");
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the price: " + ex.Message, "Price Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                using Form dialog = CreateAddProductDialog();
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ComboBox category = (ComboBox)dialog.Controls["ProductCategoryInput"]!;
                ComboBox unit = (ComboBox)dialog.Controls["ProductUnitInput"]!;
                TextBox code = (TextBox)dialog.Controls["ProductCodeInput"]!;
                TextBox name = (TextBox)dialog.Controls["ProductNameInput"]!;
                TextBox description = (TextBox)dialog.Controls["ProductDescriptionInput"]!;
                NumericUpDown price = (NumericUpDown)dialog.Controls["ProductPriceInput"]!;
                NumericUpDown stock = (NumericUpDown)dialog.Controls["ProductStockInput"]!;

                if (category.SelectedValue is not int categoryID || unit.SelectedValue is not int unitID)
                    throw new InvalidOperationException("Select a product category and unit.");

                productService.CreateProduct(categoryID, code.Text, name.Text, description.Text,
                    unitID, price.Value, stock.Value);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the product: " + ex.Message, "Add Product Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Form CreateEditProductDialog(DataGridViewRow productRow)
        {
            Form dialog = new Form
            {
                Text = "Edit Product Details",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.LightPink,
                ClientSize = new Size(520, 400)
            };

            DataTable categories = productService.GetProductStockCategories();
            DataTable units = productService.GetProductUnits();
            AddDialogLabel(dialog, "Category:", 20, 20);
            AddDialogLabel(dialog, "Product code:", 20, 66);
            AddDialogLabel(dialog, "Product name:", 20, 112);
            AddDialogLabel(dialog, "Description:", 20, 158);
            AddDialogLabel(dialog, "Unit:", 20, 222);

            ComboBox categoryInput = new ComboBox
            {
                Name = "ProductCategoryInput", DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(160, 18), Size = new Size(335, 28),
                DataSource = categories, DisplayMember = "CategoryName", ValueMember = "CategoryID"
            };
            TextBox codeInput = new TextBox
            {
                Name = "ProductCodeInput", Location = new Point(160, 64), Size = new Size(335, 28),
                Text = Convert.ToString(productRow.Cells["ProductCode"].Value) ?? string.Empty
            };
            TextBox nameInput = new TextBox
            {
                Name = "ProductNameInput", Location = new Point(160, 110), Size = new Size(335, 28),
                Text = Convert.ToString(productRow.Cells["ProductName"].Value) ?? string.Empty
            };
            TextBox descriptionInput = new TextBox
            {
                Name = "ProductDescriptionInput", Location = new Point(160, 156), Size = new Size(335, 56),
                Multiline = true,
                Text = Convert.ToString(productRow.Cells["ProductDescription"].Value) ?? string.Empty
            };
            ComboBox unitInput = new ComboBox
            {
                Name = "ProductUnitInput", DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(160, 220), Size = new Size(335, 28),
                DataSource = units, DisplayMember = "UnitName", ValueMember = "UnitID"
            };
            string currentCategory = Convert.ToString(productRow.Cells["CategoryName"].Value) ?? string.Empty;
            string currentUnit = Convert.ToString(productRow.Cells["SalesUnit"].Value) ?? string.Empty;

            Button saveButton = new Button { Text = "Save Changes", DialogResult = DialogResult.OK, Location = new Point(270, 340), Size = new Size(115, 36) };
            Button cancelButton = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(390, 340), Size = new Size(105, 36) };
            dialog.Controls.AddRange(new Control[] { categoryInput, codeInput, nameInput, descriptionInput, unitInput, saveButton, cancelButton });
            dialog.Load += (_, _) =>
            {
                categoryInput.SelectedIndex = categoryInput.FindStringExact(currentCategory);
                unitInput.SelectedIndex = unitInput.FindStringExact(currentUnit);
            };
            dialog.AcceptButton = saveButton;
            dialog.CancelButton = cancelButton;
            AppIcon.ApplyButtonHover(dialog);
            return dialog;
        }

        private Form CreateAddProductDialog()
        {
            Form dialog = new Form
            {
                Text = "Add Product",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.LightPink,
                ClientSize = new Size(520, 440)
            };

            DataTable categories = productService.GetProductStockCategories();
            DataTable units = productService.GetProductUnits();
            AddDialogLabel(dialog, "Category:", 20, 20);
            AddDialogLabel(dialog, "Product code:", 20, 66);
            AddDialogLabel(dialog, "Product name:", 20, 112);
            AddDialogLabel(dialog, "Description:", 20, 158);
            AddDialogLabel(dialog, "Unit:", 20, 222);
            AddDialogLabel(dialog, "Selling price:", 20, 268);
            AddDialogLabel(dialog, "Initial stock:", 20, 314);

            ComboBox categoryInput = new ComboBox
            {
                Name = "ProductCategoryInput", DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(160, 18), Size = new Size(335, 28),
                DataSource = categories, DisplayMember = "CategoryName", ValueMember = "CategoryID"
            };
            TextBox codeInput = new TextBox { Name = "ProductCodeInput", Location = new Point(160, 64), Size = new Size(335, 28) };
            TextBox nameInput = new TextBox { Name = "ProductNameInput", Location = new Point(160, 110), Size = new Size(335, 28) };
            TextBox descriptionInput = new TextBox { Name = "ProductDescriptionInput", Location = new Point(160, 156), Size = new Size(335, 56), Multiline = true };
            ComboBox unitInput = new ComboBox
            {
                Name = "ProductUnitInput", DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(160, 220), Size = new Size(335, 28),
                DataSource = units, DisplayMember = "UnitName", ValueMember = "UnitID"
            };
            NumericUpDown priceInput = CreateAmountInput("ProductPriceInput", 266);
            NumericUpDown stockInput = CreateAmountInput("ProductStockInput", 312);
            Button saveButton = new Button { Text = "Add Product", DialogResult = DialogResult.OK, Location = new Point(280, 380), Size = new Size(105, 36) };
            Button cancelButton = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(390, 380), Size = new Size(105, 36) };

            dialog.Controls.AddRange(new Control[] { categoryInput, codeInput, nameInput, descriptionInput, unitInput, priceInput, stockInput, saveButton, cancelButton });
            dialog.AcceptButton = saveButton;
            dialog.CancelButton = cancelButton;
            AppIcon.ApplyButtonHover(dialog);
            return dialog;
        }

        private static void AddDialogLabel(Form dialog, string text, int x, int y)
        {
            dialog.Controls.Add(new Label
            {
                Text = text, AutoSize = true, Location = new Point(x, y + 5),
                Font = new Font("Segoe UI", 10F)
            });
        }

        private static NumericUpDown CreateAmountInput(string name, int top)
        {
            return new NumericUpDown
            {
                Name = name, Location = new Point(160, top), Size = new Size(335, 28),
                DecimalPlaces = 2, Increment = 1, Minimum = 0,
                Maximum = 100000000, ThousandsSeparator = true
            };
        }

        private decimal? PromptForAmount(string title, string promptText, decimal initialValue = 0)
        {
            using Form dialog = new Form
            {
                Text = title, StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false,
                MaximizeBox = false, ShowInTaskbar = false, BackColor = Color.LightPink,
                ClientSize = new Size(360, 150)
            };
            Label prompt = new Label { Text = promptText, AutoSize = true, Location = new Point(18, 20) };
            NumericUpDown amount = CreateAmountInput("AmountInput", 52);
            amount.Location = new Point(18, 52);
            amount.Size = new Size(324, 28);
            amount.Value = Math.Clamp(initialValue, amount.Minimum, amount.Maximum);
            Button save = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(158, 100), Size = new Size(88, 32) };
            Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(254, 100), Size = new Size(88, 32) };
            dialog.Controls.AddRange(new Control[] { prompt, amount, save, cancel });
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            AppIcon.ApplyButtonHover(dialog);
            return dialog.ShowDialog(this) == DialogResult.OK ? amount.Value : null;
        }

        private void btnRemoveProduct_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedProductID(out long productID))
                return;

            if (MessageBox.Show(
                "Remove this product from the active product list? Existing order records will be retained.",
                "Confirm Product Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                if (!productService.ArchiveProduct(productID))
                    throw new InvalidOperationException("The selected product is no longer active.");
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not remove the product: " + ex.Message, "Remove Product Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
