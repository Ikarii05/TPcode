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
            panelTitleBar = new Panel();
            titleBarIcon = new PictureBox();
            btnMinimizeWindow = new Button();
            btnMaximizeRestoreWindow = new Button();
            btnCloseWindow = new Button();
            btnChangeOrderStatus = new Button();
            lblTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            panelTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)titleBarIcon).BeginInit();
            SuspendLayout();
            // 
            // dgvOrder
            // 
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToDeleteRows = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrder.BackgroundColor = Color.Lavender;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(41, 99);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.ReadOnly = true;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(1338, 424);
            dgvOrder.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(40, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(63, 19);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "ORDERS";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(41, 580);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(224, 38);
            btnClose.TabIndex = 6;
            btnClose.Text = "BACK TO DASHBOARD";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(41, 58);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(74, 15);
            lblStatusFilter.TabIndex = 7;
            lblStatusFilter.Text = "Order status:";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Location = new Point(116, 54);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(180, 23);
            cmbStatusFilter.TabIndex = 8;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.LightPink;
            panelTitleBar.Controls.Add(titleBarIcon);
            panelTitleBar.Controls.Add(lblTitle);
            panelTitleBar.Controls.Add(btnMinimizeWindow);
            panelTitleBar.Controls.Add(btnMaximizeRestoreWindow);
            panelTitleBar.Controls.Add(btnCloseWindow);
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(0, 0);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(1420, 36);
            panelTitleBar.TabIndex = 9;
            // 
            // titleBarIcon
            // 
            titleBarIcon.Location = new Point(10, 9);
            titleBarIcon.Name = "titleBarIcon";
            titleBarIcon.Size = new Size(18, 18);
            titleBarIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            titleBarIcon.TabIndex = 10;
            titleBarIcon.TabStop = false;
            // 
            // btnMinimizeWindow
            // 
            btnMinimizeWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimizeWindow.BackColor = Color.LightPink;
            btnMinimizeWindow.Cursor = Cursors.Hand;
            btnMinimizeWindow.FlatAppearance.BorderSize = 0;
            btnMinimizeWindow.FlatStyle = FlatStyle.Flat;
            btnMinimizeWindow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMinimizeWindow.ForeColor = Color.Black;
            btnMinimizeWindow.Location = new Point(1303, 0);
            btnMinimizeWindow.Name = "btnMinimizeWindow";
            btnMinimizeWindow.Size = new Size(38, 35);
            btnMinimizeWindow.TabIndex = 0;
            btnMinimizeWindow.Text = "—";
            btnMinimizeWindow.UseVisualStyleBackColor = false;
            // 
            // btnMaximizeRestoreWindow
            // 
            btnMaximizeRestoreWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximizeRestoreWindow.BackColor = Color.LightPink;
            btnMaximizeRestoreWindow.Cursor = Cursors.Hand;
            btnMaximizeRestoreWindow.FlatAppearance.BorderSize = 0;
            btnMaximizeRestoreWindow.FlatStyle = FlatStyle.Flat;
            btnMaximizeRestoreWindow.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMaximizeRestoreWindow.ForeColor = Color.Black;
            btnMaximizeRestoreWindow.Location = new Point(1341, 0);
            btnMaximizeRestoreWindow.Name = "btnMaximizeRestoreWindow";
            btnMaximizeRestoreWindow.Size = new Size(38, 35);
            btnMaximizeRestoreWindow.TabIndex = 1;
            btnMaximizeRestoreWindow.Text = "□";
            btnMaximizeRestoreWindow.UseVisualStyleBackColor = false;
            // 
            // btnCloseWindow
            // 
            btnCloseWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseWindow.BackColor = Color.LightPink;
            btnCloseWindow.Cursor = Cursors.Hand;
            btnCloseWindow.FlatAppearance.BorderSize = 0;
            btnCloseWindow.FlatStyle = FlatStyle.Flat;
            btnCloseWindow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseWindow.ForeColor = Color.Black;
            btnCloseWindow.Location = new Point(1379, 0);
            btnCloseWindow.Name = "btnCloseWindow";
            btnCloseWindow.Size = new Size(41, 35);
            btnCloseWindow.TabIndex = 2;
            btnCloseWindow.Text = "X";
            btnCloseWindow.UseVisualStyleBackColor = false;
            // 
            // btnChangeOrderStatus
            // 
            btnChangeOrderStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChangeOrderStatus.Location = new Point(41, 542);
            btnChangeOrderStatus.Name = "btnChangeOrderStatus";
            btnChangeOrderStatus.Size = new Size(224, 32);
            btnChangeOrderStatus.TabIndex = 10;
            btnChangeOrderStatus.Text = "CHANGE ORDER STATUS";
            btnChangeOrderStatus.UseVisualStyleBackColor = true;
            btnChangeOrderStatus.Click += btnChangeOrderStatus_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalAmount.Location = new Point(1204, 542);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(102, 21);
            lblTotalAmount.TabIndex = 11;
            lblTotalAmount.Text = "Total Amount";
            // 
            // AdminViewOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1420, 661);
            Controls.Add(lblTotalAmount);
            Controls.Add(btnChangeOrderStatus);
            Controls.Add(cmbStatusFilter);
            Controls.Add(lblStatusFilter);
            Controls.Add(btnClose);
            Controls.Add(dgvOrder);
            Controls.Add(panelTitleBar);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminViewOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrator - View Order";
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)titleBarIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrder;
        private Label lblTitle;
        private Button btnClose;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private Panel panelTitleBar;
        private PictureBox titleBarIcon;
        private Button btnMinimizeWindow;
        private Button btnMaximizeRestoreWindow;
        private Button btnCloseWindow;
        private Button btnChangeOrderStatus;
        private Label lblTotalAmount;
    }
}