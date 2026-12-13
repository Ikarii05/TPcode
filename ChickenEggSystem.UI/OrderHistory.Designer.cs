namespace ChickenEggSystem.UI
{
    partial class OrderHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderHistory));
            label1 = new Label();
            dgvOrderHistory = new DataGridView();
            label2 = new Label();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistory).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 32);
            label1.Name = "label1";
            label1.Size = new Size(93, 17);
            label1.TabIndex = 0;
            label1.Text = "Order History";
            // 
            // dgvOrderHistory
            // 
            dgvOrderHistory.BackgroundColor = Color.PaleVioletRed;
            dgvOrderHistory.BorderStyle = BorderStyle.Fixed3D;
            dgvOrderHistory.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dgvOrderHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistory.GridColor = Color.LightPink;
            dgvOrderHistory.Location = new Point(31, 82);
            dgvOrderHistory.Name = "dgvOrderHistory";
            dgvOrderHistory.Size = new Size(717, 252);
            dgvOrderHistory.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 49);
            label2.Name = "label2";
            label2.Size = new Size(110, 13);
            label2.TabIndex = 2;
            label2.Text = "My Purchase History";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(31, 351);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(93, 36);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // OrderHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1420, 661);
            Controls.Add(btnBack);
            Controls.Add(label2);
            Controls.Add(dgvOrderHistory);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "OrderHistory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OrderHistory";
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistory).EndInit();
            AppIcon.StandardizeFormLayout(this, new Size(800, 450));
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvOrderHistory;
        private Label label2;
        private Button btnBack;
    }
}