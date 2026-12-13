namespace ChickenEggSystem.UI
{
    partial class CustomerManagementForm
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
            lblTitle = new Label();
            lblCustomerCode = new Label();
            label1 = new Label();
            lblContactNumber = new Label();
            lblEmail = new Label();
            lblAddress = new Label();
            lblCreditLimit = new Label();
            txtCustomerCode = new TextBox();
            txtFullName = new TextBox();
            txtContactNumber = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            txtCreditLimit = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDeactivate = new Button();
            btnRefresh = new Button();
            btnClear = new Button();
            btnClose = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(284, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(242, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "CUSTOMER MANAGEMENT";
            // 
            // lblCustomerCode
            // 
            lblCustomerCode.AutoSize = true;
            lblCustomerCode.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerCode.Location = new Point(46, 40);
            lblCustomerCode.Name = "lblCustomerCode";
            lblCustomerCode.Size = new Size(139, 21);
            lblCustomerCode.TabIndex = 2;
            lblCustomerCode.Text = "CUSTOMER CODE:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 76);
            label1.Name = "label1";
            label1.Size = new Size(84, 21);
            label1.TabIndex = 3;
            label1.Text = "Full Name:";
            // 
            // lblContactNumber
            // 
            lblContactNumber.AutoSize = true;
            lblContactNumber.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(46, 108);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(128, 21);
            lblContactNumber.TabIndex = 4;
            lblContactNumber.Text = "Contact Number:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(46, 140);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 21);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(46, 179);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(69, 21);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Address:";
            // 
            // lblCreditLimit
            // 
            lblCreditLimit.AutoSize = true;
            lblCreditLimit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreditLimit.Location = new Point(401, 40);
            lblCreditLimit.Name = "lblCreditLimit";
            lblCreditLimit.Size = new Size(94, 21);
            lblCreditLimit.TabIndex = 7;
            lblCreditLimit.Text = "Credit Limit:";
            // 
            // txtCustomerCode
            // 
            txtCustomerCode.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCustomerCode.Location = new Point(191, 32);
            txtCustomerCode.Name = "txtCustomerCode";
            txtCustomerCode.Size = new Size(204, 29);
            txtCustomerCode.TabIndex = 8;
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(136, 68);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(480, 29);
            txtFullName.TabIndex = 9;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumber.Location = new Point(180, 100);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(215, 29);
            txtContactNumber.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(103, 135);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(513, 29);
            txtEmail.TabIndex = 11;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(118, 171);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(498, 29);
            txtAddress.TabIndex = 12;
            // 
            // txtCreditLimit
            // 
            txtCreditLimit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCreditLimit.Location = new Point(501, 32);
            txtCreditLimit.Name = "txtCreditLimit";
            txtCreditLimit.Size = new Size(106, 29);
            txtCreditLimit.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(624, 29);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(146, 32);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add Customer";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(624, 68);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(146, 29);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update Customer";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDeactivate
            // 
            btnDeactivate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeactivate.Location = new Point(625, 99);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(145, 29);
            btnDeactivate.TabIndex = 16;
            btnDeactivate.Text = "Deactivate";
            btnDeactivate.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(625, 134);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(145, 29);
            btnRefresh.TabIndex = 17;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(625, 171);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(145, 29);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(625, 206);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(145, 26);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(46, 242);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(129, 21);
            lblSearch.TabIndex = 20;
            lblSearch.Text = "Search Customer";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(181, 234);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(272, 29);
            txtSearch.TabIndex = 21;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(459, 234);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(145, 29);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(55, 291);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(715, 358);
            dgvCustomers.TabIndex = 23;
            // 
            // CustomerManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1420, 661);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnRefresh);
            Controls.Add(btnDeactivate);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtCreditLimit);
            Controls.Add(txtAddress);
            Controls.Add(txtEmail);
            Controls.Add(txtContactNumber);
            Controls.Add(txtFullName);
            Controls.Add(txtCustomerCode);
            Controls.Add(lblCreditLimit);
            Controls.Add(lblAddress);
            Controls.Add(lblEmail);
            Controls.Add(lblContactNumber);
            Controls.Add(label1);
            Controls.Add(lblCustomerCode);
            Controls.Add(lblTitle);
            Name = "CustomerManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CustomerManagementForm";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            AppIcon.StandardizeFormLayout(this, new Size(884, 661));
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCustomerCode;
        private Label label1;
        private Label lblContactNumber;
        private Label lblEmail;
        private Label lblAddress;
        private Label lblCreditLimit;
        private TextBox txtCustomerCode;
        private TextBox txtFullName;
        private TextBox txtContactNumber;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtCreditLimit;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDeactivate;
        private Button btnRefresh;
        private Button btnClear;
        private Button btnClose;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private DataGridView dgvCustomers;
    }
}