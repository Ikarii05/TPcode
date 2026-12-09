using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    public partial class WishlistForm : Form
    {
        public WishlistForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmProductSelection productForm = new FrmProductSelection();
            productForm.Show();

            this.Hide();
        }
    }
}
