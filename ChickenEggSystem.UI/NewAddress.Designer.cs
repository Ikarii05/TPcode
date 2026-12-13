namespace ChickenEggSystem.UI
{
    partial class NewAddress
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
            btnBack = new Button();
            btnSaveAddress = new Button();
            txtPostalCode = new TextBox();
            txtStreetName = new TextBox();
            txtBarangay = new TextBox();
            cmbMunicipality = new ComboBox();
            cmbProvince = new ComboBox();
            cmbRegion = new ComboBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(207, 312);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(207, 23);
            btnBack.TabIndex = 63;
            btnBack.Text = "Back To User Profile";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSaveAddress
            // 
            btnSaveAddress.FlatStyle = FlatStyle.Flat;
            btnSaveAddress.Location = new Point(207, 279);
            btnSaveAddress.Margin = new Padding(3, 2, 3, 2);
            btnSaveAddress.Name = "btnSaveAddress";
            btnSaveAddress.Size = new Size(207, 28);
            btnSaveAddress.TabIndex = 62;
            btnSaveAddress.Text = "SAVE ADDRESS";
            btnSaveAddress.UseVisualStyleBackColor = true;
            btnSaveAddress.Click += btnSaveAddress_Click;
            // 
            // txtPostalCode
            // 
            txtPostalCode.Location = new Point(207, 236);
            txtPostalCode.Margin = new Padding(3, 2, 3, 2);
            txtPostalCode.Name = "txtPostalCode";
            txtPostalCode.Size = new Size(241, 23);
            txtPostalCode.MaxLength = 4;
            txtPostalCode.KeyPress += txtPostalCode_KeyPress;
            txtPostalCode.TabIndex = 61;
            // 
            // txtStreetName
            // 
            txtStreetName.Location = new Point(207, 199);
            txtStreetName.Margin = new Padding(3, 2, 3, 2);
            txtStreetName.Name = "txtStreetName";
            txtStreetName.Size = new Size(241, 23);
            txtStreetName.TabIndex = 60;
            // 
            // txtBarangay
            // 
            txtBarangay.Location = new Point(207, 163);
            txtBarangay.Margin = new Padding(3, 2, 3, 2);
            txtBarangay.Name = "txtBarangay";
            txtBarangay.Size = new Size(241, 23);
            txtBarangay.TabIndex = 59;
            // 
            // cmbMunicipality
            // 
            cmbMunicipality.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMunicipality.FormattingEnabled = true;
            cmbMunicipality.Location = new Point(207, 133);
            cmbMunicipality.Margin = new Padding(3, 2, 3, 2);
            cmbMunicipality.Name = "cmbMunicipality";
            cmbMunicipality.Size = new Size(241, 23);
            cmbMunicipality.TabIndex = 58;
            // 
            // cmbProvince
            // 
            cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProvince.FormattingEnabled = true;
            cmbProvince.Location = new Point(207, 102);
            cmbProvince.Margin = new Padding(3, 2, 3, 2);
            cmbProvince.Name = "cmbProvince";
            cmbProvince.Size = new Size(241, 23);
            cmbProvince.TabIndex = 57;
            cmbProvince.SelectedIndexChanged += cmbProvince_SelectedIndexChanged;
            // 
            // cmbRegion
            // 
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegion.FormattingEnabled = true;
            cmbRegion.Location = new Point(207, 71);
            cmbRegion.Margin = new Padding(3, 2, 3, 2);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(241, 23);
            cmbRegion.TabIndex = 56;
            cmbRegion.SelectedIndexChanged += cmbRegion_SelectedIndexChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(63, 236);
            label15.Name = "label15";
            label15.Size = new Size(83, 15);
            label15.TabIndex = 50;
            label15.Text = "POSTAL CODE";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(63, 205);
            label14.Name = "label14";
            label14.Size = new Size(80, 15);
            label14.TabIndex = 49;
            label14.Text = "STREETNAME";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(63, 169);
            label13.Name = "label13";
            label13.Size = new Size(68, 15);
            label13.TabIndex = 48;
            label13.Text = "BARANGAY";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(63, 139);
            label12.Name = "label12";
            label12.Size = new Size(86, 15);
            label12.TabIndex = 47;
            label12.Text = "MUNICIPALITY";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(63, 108);
            label11.Name = "label11";
            label11.Size = new Size(63, 15);
            label11.TabIndex = 46;
            label11.Text = "PROVINCE";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(63, 77);
            label10.Name = "label10";
            label10.Size = new Size(49, 15);
            label10.TabIndex = 45;
            label10.Text = "REGION";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(63, 49);
            label9.Name = "label9";
            label9.Size = new Size(173, 19);
            label9.TabIndex = 44;
            label9.Text = "ADDRESS INFORMATION";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(207, 9);
            label1.Name = "label1";
            label1.Size = new Size(146, 25);
            label1.TabIndex = 36;
            label1.Text = "NEW ADDRESS";
            // 
            // NewAddress
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(1420, 661);
            Controls.Add(btnBack);
            Controls.Add(btnSaveAddress);
            Controls.Add(txtPostalCode);
            Controls.Add(txtStreetName);
            Controls.Add(txtBarangay);
            Controls.Add(cmbMunicipality);
            Controls.Add(cmbProvince);
            Controls.Add(cmbRegion);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label1);
            Name = "NewAddress";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NewAddress";
            AppIcon.StandardizeFormLayout(this, new Size(538, 396));
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnBack;
        private Button btnSaveAddress;
        private TextBox txtPostalCode;
        private TextBox txtStreetName;
        private TextBox txtBarangay;
        private ComboBox cmbMunicipality;
        private ComboBox cmbProvince;
        private ComboBox cmbRegion;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label1;
    }
}