namespace ChickenEggSystem.UI
{
    partial class CheckoutForm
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblCustomerNameCheckout = new Label();
            lblContactNumberCheckout = new Label();
            txtDeliveryAddress = new TextBox();
            label7 = new Label();
            dgvOrderSummary = new DataGridView();
            label8 = new Label();
            lblSubTotal = new Label();
            label10 = new Label();
            lblDeliveryFeeValue = new Label();
            label12 = new Label();
            label13 = new Label();
            lblTotal = new Label();
            label15 = new Label();
            button1 = new Button();
            button2 = new Button();
            cmbPaymentMethod = new ComboBox();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrderSummary).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 18);
            label1.Name = "label1";
            label1.Size = new Size(82, 21);
            label1.TabIndex = 0;
            label1.Text = "Checkout";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 39);
            label2.Name = "label2";
            label2.Size = new Size(235, 13);
            label2.TabIndex = 1;
            label2.Text = "REVIEW YOUR ORDER BEFORE CONFIRMING";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 70);
            label3.Name = "label3";
            label3.Size = new Size(157, 15);
            label3.TabIndex = 2;
            label3.Text = "CUSTOMER INFORMATION";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 85);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 3;
            label4.Text = "Customer name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 100);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 4;
            label5.Text = "Contact:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 115);
            label6.Name = "label6";
            label6.Size = new Size(97, 15);
            label6.TabIndex = 5;
            label6.Text = "Delivery Address:";
            // 
            // lblCustomerNameCheckout
            // 
            lblCustomerNameCheckout.AutoSize = true;
            lblCustomerNameCheckout.Location = new Point(166, 85);
            lblCustomerNameCheckout.Name = "lblCustomerNameCheckout";
            lblCustomerNameCheckout.Size = new Size(37, 15);
            lblCustomerNameCheckout.TabIndex = 6;
            lblCustomerNameCheckout.Text = "name";
            // 
            // lblContactNumberCheckout
            // 
            lblContactNumberCheckout.AutoSize = true;
            lblContactNumberCheckout.Location = new Point(166, 100);
            lblContactNumberCheckout.Name = "lblContactNumberCheckout";
            lblContactNumberCheckout.Size = new Size(49, 15);
            lblContactNumberCheckout.TabIndex = 7;
            lblContactNumberCheckout.Text = "number";
            // 
            // txtDeliveryAddress
            // 
            txtDeliveryAddress.Location = new Point(166, 115);
            txtDeliveryAddress.MaxLength = 250;
            txtDeliveryAddress.Name = "txtDeliveryAddress";
            txtDeliveryAddress.Size = new Size(490, 23);
            txtDeliveryAddress.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(22, 139);
            label7.Name = "label7";
            label7.Size = new Size(111, 15);
            label7.TabIndex = 9;
            label7.Text = "ORDER SUMMARY";
            // 
            // dgvOrderSummary
            // 
            dgvOrderSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderSummary.Location = new Point(24, 160);
            dgvOrderSummary.Margin = new Padding(3, 2, 3, 2);
            dgvOrderSummary.Name = "dgvOrderSummary";
            dgvOrderSummary.RowHeadersWidth = 51;
            dgvOrderSummary.Size = new Size(638, 104);
            dgvOrderSummary.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(32, 314);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 11;
            label8.Text = "Subtotal";
            // 
            // lblSubTotal
            // 
            lblSubTotal.AllowDrop = true;
            lblSubTotal.AutoSize = true;
            lblSubTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTotal.Location = new Point(624, 309);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(117, 21);
            lblSubTotal.TabIndex = 12;
            lblSubTotal.Text = "total of product";
            lblSubTotal.Click += lblSubTotal_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(32, 329);
            label10.Name = "label10";
            label10.Size = new Size(73, 15);
            label10.TabIndex = 13;
            label10.Text = "Delivery Fee ";
            // 
            // lblDeliveryFeeValue
            // 
            lblDeliveryFeeValue.AutoSize = true;
            lblDeliveryFeeValue.Font = new Font("Segoe UI", 12F);
            lblDeliveryFeeValue.Location = new Point(624, 327);
            lblDeliveryFeeValue.Name = "lblDeliveryFeeValue";
            lblDeliveryFeeValue.Size = new Size(40, 21);
            lblDeliveryFeeValue.TabIndex = 14;
            lblDeliveryFeeValue.Text = "0.00";
            lblDeliveryFeeValue.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F);
            label12.Location = new Point(603, 327);
            label12.Name = "label12";
            label12.Size = new Size(19, 21);
            label12.TabIndex = 15;
            label12.Text = "₱";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(32, 344);
            label13.Name = "label13";
            label13.Size = new Size(42, 19);
            label13.TabIndex = 16;
            label13.Text = "Total";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F);
            lblTotal.Location = new Point(624, 348);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(40, 21);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "0.00";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F);
            label15.Location = new Point(603, 348);
            label15.Name = "label15";
            label15.Size = new Size(19, 21);
            label15.TabIndex = 18;
            label15.Text = "₱";
            // 
            // button1
            // 
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(32, 377);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 19;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(543, 377);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 20;
            button2.Text = "Place Order";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer" });
            cmbPaymentMethod.Location = new Point(32, 286);
            cmbPaymentMethod.Margin = new Padding(3, 2, 3, 2);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(172, 23);
            cmbPaymentMethod.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(28, 267);
            label11.Name = "label11";
            label11.Size = new Size(112, 19);
            label11.TabIndex = 22;
            label11.Text = "Select Payment";
            // 
            // CheckoutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(1420, 661);
            Controls.Add(label11);
            Controls.Add(cmbPaymentMethod);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label15);
            Controls.Add(lblTotal);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(lblDeliveryFeeValue);
            Controls.Add(label10);
            Controls.Add(lblSubTotal);
            Controls.Add(label8);
            Controls.Add(dgvOrderSummary);
            Controls.Add(label7);
            Controls.Add(txtDeliveryAddress);
            Controls.Add(lblContactNumberCheckout);
            Controls.Add(lblCustomerNameCheckout);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "CheckoutForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CheckoutForm";
            Load += CheckoutForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrderSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblCustomerNameCheckout;
        private Label lblContactNumberCheckout;
        private TextBox txtDeliveryAddress;
        private Label label7;
        private DataGridView dgvOrderSummary;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label lblSubTotal;
        private Label lblDeliveryFeeValue;
        private Label label12;
        private Label label13;
        private Label lblTotal;
        private Label label15;
        private Button button1;
        private Button button2;
        private ComboBox cmbPaymentMethod;
        private Label label11;
    }
}