namespace ChickenEggSystem.UI
{
    partial class ProductGroupProductsForm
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
            lblGroupTitle = new Label();
            lstCategories = new ListBox();
            dgvProducts = new DataGridView();
            btnBack = new Button();
            btnAddToWishlist = new Button();
            btnAddToCart = new Button();
            btnBuyNow = new Button();
            cmbSortBy = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // lblGroupTitle
            // 
            lblGroupTitle.AutoSize = true;
            lblGroupTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGroupTitle.Location = new Point(612, 9);
            lblGroupTitle.Name = "lblGroupTitle";
            lblGroupTitle.Size = new Size(160, 37);
            lblGroupTitle.TabIndex = 0;
            lblGroupTitle.Text = "PRODUCTS";
            lblGroupTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lstCategories
            // 
            lstCategories.BackColor = Color.Lavender;
            lstCategories.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstCategories.FormattingEnabled = true;
            lstCategories.Location = new Point(19, 66);
            lstCategories.Name = "lstCategories";
            lstCategories.Size = new Size(250, 466);
            lstCategories.TabIndex = 1;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(275, 66);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1122, 466);
            dgvProducts.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(19, 559);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 40);
            btnBack.TabIndex = 3;
            btnBack.Text = "BACK TO DASHBOARD";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnAddToWishlist
            // 
            btnAddToWishlist.Location = new Point(397, 559);
            btnAddToWishlist.Name = "btnAddToWishlist";
            btnAddToWishlist.Size = new Size(200, 40);
            btnAddToWishlist.TabIndex = 4;
            btnAddToWishlist.Text = "Add to Wishlist";
            btnAddToWishlist.UseVisualStyleBackColor = true;
            btnAddToWishlist.Click += btnAddToWishlist_Click;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(677, 559);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(200, 40);
            btnAddToCart.TabIndex = 5;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // btnBuyNow
            // 
            btnBuyNow.Location = new Point(1179, 559);
            btnBuyNow.Name = "btnBuyNow";
            btnBuyNow.Size = new Size(200, 40);
            btnBuyNow.TabIndex = 6;
            btnBuyNow.Text = "Buy now";
            btnBuyNow.UseVisualStyleBackColor = true;
            btnBuyNow.Click += btnBuyNow_Click;
            // 
            // cmbSortBy
            // 
            cmbSortBy.FormattingEnabled = true;
            cmbSortBy.Location = new Point(289, 66);
            cmbSortBy.Name = "cmbSortBy";
            cmbSortBy.Size = new Size(186, 23);
            cmbSortBy.TabIndex = 7;
            // 
            // ProductGroupProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1420, 661);
            Controls.Add(cmbSortBy);
            Controls.Add(btnBuyNow);
            Controls.Add(btnAddToCart);
            Controls.Add(btnAddToWishlist);
            Controls.Add(btnBack);
            Controls.Add(dgvProducts);
            Controls.Add(lstCategories);
            Controls.Add(lblGroupTitle);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 600);
            Name = "ProductGroupProductsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Produts";
            Load += ProductGroupProductsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGroupTitle;
        private ListBox lstCategories;
        private DataGridView dgvProducts;
        private Button btnBack;
        private Button btnAddToWishlist;
        private Button btnAddToCart;
        private Button btnBuyNow;
        private ComboBox cmbSortBy;
    }
}