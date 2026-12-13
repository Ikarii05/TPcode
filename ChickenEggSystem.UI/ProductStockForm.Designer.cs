namespace ChickenEggSystem.UI
{
    partial class ProductStockForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductStockForm));
            cmbProductCategory = new ComboBox();
            dtgridProducts = new DataGridView();
            BACK = new Button();
            btnAddStock = new Button();
            btnSetPrice = new Button();
            btnEditProductDetails = new Button();
            btnRemoveProduct = new Button();
            btnAddProduct = new Button();
            ((System.ComponentModel.ISupportInitialize)dtgridProducts).BeginInit();
            SuspendLayout();
            // 
            // cmbProductCategory
            // 
            cmbProductCategory.FormattingEnabled = true;
            cmbProductCategory.Location = new Point(84, 34);
            cmbProductCategory.Name = "cmbProductCategory";
            cmbProductCategory.Size = new Size(225, 29);
            cmbProductCategory.TabIndex = 0;
            // 
            // dtgridProducts
            // 
            dtgridProducts.AllowUserToAddRows = false;
            dtgridProducts.AllowUserToDeleteRows = false;
            dtgridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgridProducts.Location = new Point(84, 102);
            dtgridProducts.Name = "dtgridProducts";
            dtgridProducts.ReadOnly = true;
            dtgridProducts.Size = new Size(1293, 420);
            dtgridProducts.TabIndex = 1;
            // 
            // BACK
            // 
            BACK.Location = new Point(1143, 528);
            BACK.Name = "BACK";
            BACK.Size = new Size(234, 38);
            BACK.TabIndex = 2;
            BACK.Text = "BACK TO DASHBOARD";
            BACK.UseVisualStyleBackColor = true;
            // 
            // btnAddStock
            // 
            btnAddStock.Location = new Point(84, 528);
            btnAddStock.Name = "btnAddStock";
            btnAddStock.Size = new Size(234, 38);
            btnAddStock.TabIndex = 3;
            btnAddStock.Text = "ADD STOCK";
            btnAddStock.UseVisualStyleBackColor = true;
            // 
            // btnSetPrice
            // 
            btnSetPrice.Location = new Point(346, 528);
            btnSetPrice.Name = "btnSetPrice";
            btnSetPrice.Size = new Size(235, 38);
            btnSetPrice.TabIndex = 4;
            btnSetPrice.Text = "SET PRICE";
            btnSetPrice.UseVisualStyleBackColor = true;
            // 
            // btnEditProductDetails
            // 
            btnEditProductDetails.Location = new Point(622, 528);
            btnEditProductDetails.Name = "btnEditProductDetails";
            btnEditProductDetails.Size = new Size(235, 38);
            btnEditProductDetails.TabIndex = 5;
            btnEditProductDetails.Text = "EDIT DETAILS";
            btnEditProductDetails.UseVisualStyleBackColor = true;
            // 
            // btnRemoveProduct
            // 
            btnRemoveProduct.Location = new Point(887, 528);
            btnRemoveProduct.Name = "btnRemoveProduct";
            btnRemoveProduct.Size = new Size(235, 38);
            btnRemoveProduct.TabIndex = 5;
            btnRemoveProduct.Text = "REMOVE PRODUCT";
            btnRemoveProduct.UseVisualStyleBackColor = true;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(622, 528);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(235, 38);
            btnAddProduct.TabIndex = 6;
            btnAddProduct.Text = "ADD PRODUCT";
            btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // ProductStockForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1420, 661);
            Controls.Add(btnAddProduct);
            Controls.Add(btnRemoveProduct);
            Controls.Add(btnEditProductDetails);
            Controls.Add(btnSetPrice);
            Controls.Add(btnAddStock);
            Controls.Add(BACK);
            Controls.Add(dtgridProducts);
            Controls.Add(cmbProductCategory);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductStockForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Stock";
            ((System.ComponentModel.ISupportInitialize)dtgridProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbProductCategory;
        private DataGridView dtgridProducts;
        private Button BACK;
        private Button btnAddStock;
        private Button btnSetPrice;
        private Button btnRemoveProduct;
        private Button btnAddProduct;
        private Button btnEditProductDetails;
    }
}