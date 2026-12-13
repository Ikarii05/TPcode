namespace ChickenEggSystem.UI
{
    partial class AdminUserManagementForm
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
            lblFilter = new Label();
            cmbApprovalFilter = new ComboBox();
            dgvUsers = new DataGridView();
            btnRefresh = new Button();
            btnApprove = new Button();
            btnReject = new Button();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAssignRole = new Button();
            btnActivate = new Button();
            btnDeactivate = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(423, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(190, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "USER MANAGEMENT";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilter.Location = new Point(199, 46);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(115, 21);
            lblFilter.TabIndex = 1;
            lblFilter.Text = "Filter Accounts:";
            // 
            // cmbApprovalFilter
            // 
            cmbApprovalFilter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbApprovalFilter.FormattingEnabled = true;
            cmbApprovalFilter.Location = new Point(320, 40);
            cmbApprovalFilter.Name = "cmbApprovalFilter";
            cmbApprovalFilter.Size = new Size(147, 29);
            cmbApprovalFilter.TabIndex = 2;
            cmbApprovalFilter.SelectedIndexChanged += cmbApprovalFilter_SelectedIndexChanged;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(212, 75);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(781, 414);
            dgvUsers.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(473, 40);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 29);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnApprove
            // 
            btnApprove.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnApprove.Location = new Point(574, 505);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(95, 29);
            btnApprove.TabIndex = 5;
            btnApprove.Text = "APPROVE";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReject.Location = new Point(675, 505);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(95, 29);
            btnReject.TabIndex = 6;
            btnReject.Text = "REJECT";
            btnReject.UseVisualStyleBackColor = true;
            btnReject.Click += btnReject_Click;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(212, 514);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(94, 21);
            lblRole.TabIndex = 7;
            lblRole.Text = "Assign Role:";
            // 
            // cmbRole
            // 
            cmbRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(312, 506);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(121, 29);
            cmbRole.TabIndex = 8;
            // 
            // btnAssignRole
            // 
            btnAssignRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAssignRole.Location = new Point(445, 506);
            btnAssignRole.Name = "btnAssignRole";
            btnAssignRole.Size = new Size(123, 29);
            btnAssignRole.TabIndex = 9;
            btnAssignRole.Text = "ASSIGN ROLE";
            btnAssignRole.UseVisualStyleBackColor = true;
            btnAssignRole.Click += btnAssignRole_Click;
            // 
            // btnActivate
            // 
            btnActivate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActivate.Location = new Point(312, 541);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(123, 29);
            btnActivate.TabIndex = 10;
            btnActivate.Text = "ACTIVATE";
            btnActivate.UseVisualStyleBackColor = true;
            btnActivate.Click += btnActivate_Click;
            // 
            // btnDeactivate
            // 
            btnDeactivate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeactivate.Location = new Point(441, 541);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(123, 29);
            btnDeactivate.TabIndex = 11;
            btnDeactivate.Text = "DEACTIVATE";
            btnDeactivate.UseVisualStyleBackColor = true;
            btnDeactivate.Click += btnDeactivate_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(574, 541);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(196, 29);
            btnClose.TabIndex = 12;
            btnClose.Text = "BACK TO DASHBOARD";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // AdminUserManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1420, 661);
            Controls.Add(btnClose);
            Controls.Add(btnDeactivate);
            Controls.Add(btnActivate);
            Controls.Add(btnAssignRole);
            Controls.Add(cmbRole);
            Controls.Add(lblRole);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(btnRefresh);
            Controls.Add(dgvUsers);
            Controls.Add(cmbApprovalFilter);
            Controls.Add(lblFilter);
            Controls.Add(lblTitle);
            Name = "AdminUserManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrator - User Management";
            Load += AdminUserManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            AppIcon.StandardizeFormLayout(this, new Size(1084, 611));
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblFilter;
        private ComboBox cmbApprovalFilter;
        private DataGridView dgvUsers;
        private Button btnRefresh;
        private Button btnApprove;
        private Button btnReject;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnAssignRole;
        private Button btnActivate;
        private Button btnDeactivate;
        private Button btnClose;
    }
}