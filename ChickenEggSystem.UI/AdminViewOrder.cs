using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    public partial class AdminViewOrder : Form
    {
        public AdminViewOrder()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
