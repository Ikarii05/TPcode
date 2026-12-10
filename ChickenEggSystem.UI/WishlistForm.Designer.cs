namespace ChickenEggSystem.UI
{
    partial class WishlistForm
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
            label1 = new Label();
            label2 = new Label();
            dgvWishlist = new DataGridView();
            btnBack = new Button();
            btnAddToCart = new Button();
            btnRemoveWishlist = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWishlist).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 39);
            label1.Name = "label1";
            label1.Size = new Size(138, 26);
            label1.TabIndex = 0;
            label1.Text = "My Wishlist";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 65);
            label2.Name = "label2";
            label2.Size = new Size(120, 17);
            label2.TabIndex = 1;
            label2.Text = "My saved products";
            // 
            // dgvWishlist
            // 
            dgvWishlist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWishlist.Location = new Point(31, 96);
            dgvWishlist.Name = "dgvWishlist";
            dgvWishlist.RowHeadersWidth = 51;
            dgvWishlist.Size = new Size(759, 285);
            dgvWishlist.TabIndex = 2;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(819, 185);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(175, 45);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(819, 96);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(175, 45);
            btnAddToCart.TabIndex = 4;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // btnRemoveWishlist
            // 
            btnRemoveWishlist.Location = new Point(819, 336);
            btnRemoveWishlist.Name = "btnRemoveWishlist";
            btnRemoveWishlist.Size = new Size(175, 45);
            btnRemoveWishlist.TabIndex = 5;
            btnRemoveWishlist.Text = "Remove";
            btnRemoveWishlist.UseVisualStyleBackColor = true;
            btnRemoveWishlist.Click += btnRemove_Click;
            // 
            // WishlistForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1037, 419);
            Controls.Add(btnRemoveWishlist);
            Controls.Add(btnAddToCart);
            Controls.Add(btnBack);
            Controls.Add(dgvWishlist);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "WishlistForm";
            Text = "WishlistForm";
            Load += WishlistForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWishlist).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView dgvWishlist;
        private Button btnBack;
        private Button btnAddToCart;
        private Button btnRemoveWishlist;
    }
}