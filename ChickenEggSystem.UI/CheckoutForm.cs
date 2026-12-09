using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ChickenEggSystem.BLL;

namespace ChickenEggSystem.UI
{
    public partial class CheckoutForm : Form
    {
        public CheckoutForm()
        {
            InitializeComponent();
            LoadDeliveryFee();
        }
        private void LoadDeliveryFee()
        {
            DeliveryFeeHelper feeHelper = new DeliveryFeeHelper();

            string customerProvince = "Aklan";

            decimal deliveryFee = feeHelper.GetDeliveryFee(customerProvince);

            if (deliveryFee < 0)
            {
                MessageBox.Show("Delivery is not available in this province.");
                return;
            }

            lblDeliveryFeeValue.Text = "₱ " + deliveryFee.ToString("N2");
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
