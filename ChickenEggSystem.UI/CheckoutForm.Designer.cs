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
            lblAddressCheckout = new Label();
            label7 = new Label();
            dgvOrderSummary = new DataGridView();
            label8 = new Label();
            this.lblSubTotal = new Label();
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
            label1.Location = new Point(25, 24);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 0;
            label1.Text = "Checkout";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 52);
            label2.Name = "label2";
            label2.Size = new Size(268, 17);
            label2.TabIndex = 1;
            label2.Text = "REVIEW YOUR ORDER BEFORE CONFIRMING";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 93);
            label3.Name = "label3";
            label3.Size = new Size(199, 20);
            label3.TabIndex = 2;
            label3.Text = "CUSTOMER INFORMATION";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 113);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 3;
            label4.Text = "Customer name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 133);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 4;
            label5.Text = "Contact:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 153);
            label6.Name = "label6";
            label6.Size = new Size(123, 20);
            label6.TabIndex = 5;
            label6.Text = "Delivery Address:";
            // 
            // lblCustomerNameCheckout
            // 
            lblCustomerNameCheckout.AutoSize = true;
            lblCustomerNameCheckout.Location = new Point(711, 113);
            lblCustomerNameCheckout.Name = "lblCustomerNameCheckout";
            lblCustomerNameCheckout.Size = new Size(46, 20);
            lblCustomerNameCheckout.TabIndex = 6;
            lblCustomerNameCheckout.Text = "name";
            // 
            // lblContactNumberCheckout
            // 
            lblContactNumberCheckout.AutoSize = true;
            lblContactNumberCheckout.Location = new Point(689, 133);
            lblContactNumberCheckout.Name = "lblContactNumberCheckout";
            lblContactNumberCheckout.Size = new Size(68, 20);
            lblContactNumberCheckout.TabIndex = 7;
            lblContactNumberCheckout.Text = "numnber";
            // 
            // lblAddressCheckout
            // 
            lblAddressCheckout.AutoSize = true;
            lblAddressCheckout.Location = new Point(689, 153);
            lblAddressCheckout.Name = "lblAddressCheckout";
            lblAddressCheckout.Size = new Size(62, 20);
            lblAddressCheckout.TabIndex = 8;
            lblAddressCheckout.Text = "Address";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(25, 185);
            label7.Name = "label7";
            label7.Size = new Size(140, 20);
            label7.TabIndex = 9;
            label7.Text = "ORDER SUMMARY";
            // 
            // dgvOrderSummary
            // 
            dgvOrderSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderSummary.Location = new Point(28, 214);
            dgvOrderSummary.Name = "dgvOrderSummary";
            dgvOrderSummary.RowHeadersWidth = 51;
            dgvOrderSummary.Size = new Size(729, 139);
            dgvOrderSummary.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(37, 419);
            label8.Name = "label8";
            label8.Size = new Size(65, 20);
            label8.TabIndex = 11;
            label8.Text = "Subtotal";
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AllowDrop = true;
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Location = new Point(632, 416);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new Size(121, 20);
            this.lblSubTotal.TabIndex = 12;
            this.lblSubTotal.Text = "sub tottal it prod";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(37, 439);
            label10.Name = "label10";
            label10.Size = new Size(94, 20);
            label10.TabIndex = 13;
            label10.Text = "Delivery Fee ";
            // 
            // lblDeliveryFeeValue
            // 
            lblDeliveryFeeValue.AutoSize = true;
            lblDeliveryFeeValue.Location = new Point(713, 436);
            lblDeliveryFeeValue.Name = "lblDeliveryFeeValue";
            lblDeliveryFeeValue.Size = new Size(36, 20);
            lblDeliveryFeeValue.TabIndex = 14;
            lblDeliveryFeeValue.Text = "0.00";
            lblDeliveryFeeValue.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(689, 436);
            label12.Name = "label12";
            label12.Size = new Size(18, 20);
            label12.TabIndex = 15;
            label12.Text = "₱";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(37, 459);
            label13.Name = "label13";
            label13.Size = new Size(49, 23);
            label13.TabIndex = 16;
            label13.Text = "Total";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(713, 456);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(36, 20);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "0.00";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(689, 459);
            label15.Name = "label15";
            label15.Size = new Size(18, 20);
            label15.TabIndex = 18;
            label15.Text = "₱";
            // 
            // button1
            // 
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(37, 503);
            button1.Name = "button1";
            button1.Size = new Size(128, 46);
            button1.TabIndex = 19;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(621, 503);
            button2.Name = "button2";
            button2.Size = new Size(128, 46);
            button2.TabIndex = 20;
            button2.Text = "Check Out";
            button2.UseVisualStyleBackColor = true;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer" });
            cmbPaymentMethod.Location = new Point(37, 382);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(196, 28);
            cmbPaymentMethod.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(32, 356);
            label11.Name = "label11";
            label11.Size = new Size(133, 23);
            label11.TabIndex = 22;
            label11.Text = "Select Payment";
            // 
            // CheckoutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 571);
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
            Controls.Add(this.lblSubTotal);
            Controls.Add(label8);
            Controls.Add(dgvOrderSummary);
            Controls.Add(label7);
            Controls.Add(lblAddressCheckout);
            Controls.Add(lblContactNumberCheckout);
            Controls.Add(lblCustomerNameCheckout);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CheckoutForm";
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
        private Label lblAddressCheckout;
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