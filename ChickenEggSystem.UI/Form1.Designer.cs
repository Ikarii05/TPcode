namespace ChickenEggSystem.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnUserManagement = new Button();
            btnLogout = new Button();
            btnAddGibletsStock = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnUserManagement
            // 
            btnUserManagement.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUserManagement.Location = new Point(54, 19);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.Size = new Size(180, 45);
            btnUserManagement.TabIndex = 0;
            btnUserManagement.Text = "USER MANAGEMENT";
            btnUserManagement.UseVisualStyleBackColor = true;
            btnUserManagement.Click += btnUserManagement_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(536, 21);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 45);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnAddGibletsStock
            // 
            btnAddGibletsStock.Location = new Point(54, 82);
            btnAddGibletsStock.Name = "btnAddGibletsStock";
            btnAddGibletsStock.Size = new Size(240, 45);
            btnAddGibletsStock.TabIndex = 1;
            btnAddGibletsStock.Text = "SET DRESSED CHICKEN STOCK TO 20";
            btnAddGibletsStock.UseVisualStyleBackColor = true;
            btnAddGibletsStock.Click += btnSetDressedChickenStock_Click;
            // 
            // button1
            // 
            button1.Location = new Point(536, 82);
            button1.Name = "button1";
            button1.Size = new Size(180, 45);
            button1.TabIndex = 2;
            button1.Text = "VIEW ORDER";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnViewOrder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            FormBorderStyle = FormBorderStyle.None;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btnLogout);
            Controls.Add(btnAddGibletsStock);
            Controls.Add(btnUserManagement);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            Load += Form1_Load_1;
            AppIcon.ApplyButtonDesignerDefaults(this);
            ResumeLayout(false);
        }

        #endregion

        private Button btnUserManagement;
        private Button btnLogout;
        private Button btnAddGibletsStock;
        private Button button1;
    }
}
