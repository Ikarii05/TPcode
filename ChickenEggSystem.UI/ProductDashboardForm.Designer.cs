namespace ChickenEggSystem.UI
{
    partial class ProductDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductDashboardForm));
            lblDashboardTitle = new Label();
            pnlLiveChicken = new Panel();
            lblLiveChicken = new Label();
            pnlDressedChicken = new Panel();
            lblDressedChicken = new Label();
            pnlEggs = new Panel();
            lblEggs = new Label();
            pnlHerbs = new Panel();
            lblHerbs = new Label();
            btnWishlist = new Button();
            btnCart = new Button();
            btnMore = new Button();
            pnlLiveChicken.SuspendLayout();
            pnlDressedChicken.SuspendLayout();
            pnlEggs.SuspendLayout();
            pnlHerbs.SuspendLayout();
            SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.Anchor = AnchorStyles.Top;
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.Location = new Point(398, 9);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(248, 30);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "PRODUCT DASHBOARD";
            lblDashboardTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // pnlLiveChicken
            // 
            pnlLiveChicken.Anchor = AnchorStyles.Top;
            pnlLiveChicken.BackColor = Color.Transparent;
            pnlLiveChicken.BackgroundImage = (Image)resources.GetObject("pnlLiveChicken.BackgroundImage");
            pnlLiveChicken.BackgroundImageLayout = ImageLayout.Stretch;
            pnlLiveChicken.BorderStyle = BorderStyle.Fixed3D;
            pnlLiveChicken.Controls.Add(lblLiveChicken);
            pnlLiveChicken.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlLiveChicken.Location = new Point(162, 73);
            pnlLiveChicken.Name = "pnlLiveChicken";
            pnlLiveChicken.Size = new Size(240, 150);
            pnlLiveChicken.TabIndex = 1;
            pnlLiveChicken.Click += pnlLiveChicken_Click;
            // 
            // lblLiveChicken
            // 
            lblLiveChicken.AutoSize = true;
            lblLiveChicken.Dock = DockStyle.Fill;
            lblLiveChicken.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLiveChicken.ForeColor = Color.Black;
            lblLiveChicken.Location = new Point(0, 0);
            lblLiveChicken.Name = "lblLiveChicken";
            lblLiveChicken.Size = new Size(138, 25);
            lblLiveChicken.TabIndex = 0;
            lblLiveChicken.Text = "LIVE CHICKEN";
            // 
            // pnlDressedChicken
            // 
            pnlDressedChicken.Anchor = AnchorStyles.Top;
            pnlDressedChicken.BackColor = Color.Transparent;
            pnlDressedChicken.BackgroundImage = (Image)resources.GetObject("pnlDressedChicken.BackgroundImage");
            pnlDressedChicken.BackgroundImageLayout = ImageLayout.Stretch;
            pnlDressedChicken.BorderStyle = BorderStyle.Fixed3D;
            pnlDressedChicken.Controls.Add(lblDressedChicken);
            pnlDressedChicken.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlDressedChicken.Location = new Point(638, 73);
            pnlDressedChicken.Name = "pnlDressedChicken";
            pnlDressedChicken.Size = new Size(240, 150);
            pnlDressedChicken.TabIndex = 2;
            pnlDressedChicken.Click += pnlDressedChicken_Click;
            // 
            // lblDressedChicken
            // 
            lblDressedChicken.AutoSize = true;
            lblDressedChicken.Dock = DockStyle.Fill;
            lblDressedChicken.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDressedChicken.Location = new Point(0, 0);
            lblDressedChicken.Name = "lblDressedChicken";
            lblDressedChicken.Size = new Size(181, 25);
            lblDressedChicken.TabIndex = 1;
            lblDressedChicken.Text = "DRESSED CHICKEN";
            // 
            // pnlEggs
            // 
            pnlEggs.Anchor = AnchorStyles.Top;
            pnlEggs.BackColor = Color.Transparent;
            pnlEggs.BackgroundImage = (Image)resources.GetObject("pnlEggs.BackgroundImage");
            pnlEggs.BackgroundImageLayout = ImageLayout.Stretch;
            pnlEggs.BorderStyle = BorderStyle.Fixed3D;
            pnlEggs.Controls.Add(lblEggs);
            pnlEggs.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlEggs.Location = new Point(163, 325);
            pnlEggs.Name = "pnlEggs";
            pnlEggs.Size = new Size(240, 150);
            pnlEggs.TabIndex = 2;
            pnlEggs.Click += pnlEggs_Click;
            // 
            // lblEggs
            // 
            lblEggs.AutoSize = true;
            lblEggs.Dock = DockStyle.Fill;
            lblEggs.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEggs.Location = new Point(0, 0);
            lblEggs.Name = "lblEggs";
            lblEggs.Size = new Size(61, 25);
            lblEggs.TabIndex = 2;
            lblEggs.Text = "EGGS";
            // 
            // pnlHerbs
            // 
            pnlHerbs.Anchor = AnchorStyles.Top;
            pnlHerbs.BackColor = Color.Transparent;
            pnlHerbs.BackgroundImage = (Image)resources.GetObject("pnlHerbs.BackgroundImage");
            pnlHerbs.BackgroundImageLayout = ImageLayout.Stretch;
            pnlHerbs.BorderStyle = BorderStyle.Fixed3D;
            pnlHerbs.Controls.Add(lblHerbs);
            pnlHerbs.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlHerbs.Location = new Point(638, 326);
            pnlHerbs.Name = "pnlHerbs";
            pnlHerbs.Size = new Size(240, 150);
            pnlHerbs.TabIndex = 2;
            pnlHerbs.Click += pnlHerbs_Click;
            // 
            // lblHerbs
            // 
            lblHerbs.AutoSize = true;
            lblHerbs.Dock = DockStyle.Fill;
            lblHerbs.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHerbs.Location = new Point(0, 0);
            lblHerbs.Name = "lblHerbs";
            lblHerbs.Size = new Size(72, 25);
            lblHerbs.TabIndex = 2;
            lblHerbs.Text = "HERBS";
            // 
            // btnWishlist
            // 
            btnWishlist.Anchor = AnchorStyles.Top;
            btnWishlist.Location = new Point(224, 575);
            btnWishlist.Name = "btnWishlist";
            btnWishlist.Size = new Size(119, 40);
            btnWishlist.TabIndex = 4;
            btnWishlist.Text = "WISHLIST";
            btnWishlist.UseVisualStyleBackColor = true;
            btnWishlist.Click += btnWishlist_Click;
            // 
            // btnCart
            // 
            btnCart.Anchor = AnchorStyles.Top;
            btnCart.Location = new Point(707, 575);
            btnCart.Name = "btnCart";
            btnCart.Size = new Size(113, 40);
            btnCart.TabIndex = 5;
            btnCart.Text = "CART";
            btnCart.UseVisualStyleBackColor = true;
            btnCart.Click += btnCart_Click;
            // 
            // btnMore
            // 
            btnMore.Anchor = AnchorStyles.Top;
            btnMore.BackColor = Color.Transparent;
            btnMore.FlatAppearance.BorderSize = 0;
            btnMore.FlatStyle = FlatStyle.Popup;
            btnMore.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMore.Location = new Point(997, 12);
            btnMore.Name = "btnMore";
            btnMore.Size = new Size(75, 38);
            btnMore.TabIndex = 6;
            btnMore.Text = "\t☰";
            btnMore.UseVisualStyleBackColor = false;
            btnMore.Click += btnMore_Click;
            // 
            // ProductDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1420, 661);
            Controls.Add(btnMore);
            Controls.Add(btnCart);
            Controls.Add(btnWishlist);
            Controls.Add(pnlHerbs);
            Controls.Add(pnlEggs);
            Controls.Add(pnlDressedChicken);
            Controls.Add(pnlLiveChicken);
            Controls.Add(lblDashboardTitle);
            Cursor = Cursors.Hand;
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(900, 600);
            Name = "ProductDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Dashboard";
            Load += ProductDashboardForm_Load;
            pnlLiveChicken.ResumeLayout(false);
            pnlLiveChicken.PerformLayout();
            pnlDressedChicken.ResumeLayout(false);
            pnlDressedChicken.PerformLayout();
            pnlEggs.ResumeLayout(false);
            pnlEggs.PerformLayout();
            pnlHerbs.ResumeLayout(false);
            pnlHerbs.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDashboardTitle;
        private Panel pnlLiveChicken;
        private Panel pnlDressedChicken;
        private Panel pnlEggs;
        private Panel pnlHerbs;
        private Label lblLiveChicken;
        private Label lblDressedChicken;
        private Label lblEggs;
        private Label lblHerbs;
        private Button btnWishlist;
        private Button btnCart;
        private Button btnMore;
    }
}