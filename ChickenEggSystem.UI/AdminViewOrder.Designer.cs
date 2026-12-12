namespace ChickenEggSystem.UI
{
    partial class AdminViewOrder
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
            dgvOrder = new DataGridView();
            lblTitle = new Label();
            btnClose = new Button();
            lblStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            SuspendLayout();
            // 
            // dgvOrder
            // 
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToDeleteRows = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(41, 63);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.ReadOnly = true;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(1164, 460);
            dgvOrder.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(530, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(121, 25);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "VIEW ORDER";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(1062, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(143, 38);
            btnClose.TabIndex = 6;
            btnClose.Text = "BACK TO DASHBOARD";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(41, 22);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(74, 15);
            lblStatusFilter.TabIndex = 7;
            lblStatusFilter.Text = "Order status:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Location = new Point(116, 18);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(180, 23);
            cmbStatusFilter.TabIndex = 8;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // AdminViewOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1257, 578);
            Controls.Add(cmbStatusFilter);
            Controls.Add(lblStatusFilter);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Controls.Add(dgvOrder);
            ForeColor = SystemColors.ControlText;
            Name = "AdminViewOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrator - View Order";
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrder;
        private Label lblTitle;
        private Button btnClose;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
    }
}