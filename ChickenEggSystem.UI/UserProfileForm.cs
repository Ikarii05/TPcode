using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ChickenEggSystem.UI
{
    public partial class UserProfileForm : Form
    {
        private bool isEditing = false;

        public UserProfileForm()
        {
            InitializeComponent();

        }

        private void lblFirstNameUserProfile_Click(object sender, EventArgs e)
        {

        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {



            if (!isEditing)
            {

                SetFieldsEditable(true);

                btnEdit.Text = "Save Changes";
                isEditing = true;
            }
            else
            {

                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text) ||
                    string.IsNullOrWhiteSpace(textBox7.Text) ||
                    string.IsNullOrWhiteSpace(txtPostalCode.Text))
                {
                    MessageBox.Show("Please complete all fields.");
                    return;
                }


                SetFieldsEditable(false);

                btnEdit.Text = "Edit Profile";
                isEditing = false;

                MessageBox.Show("Profile saved successfully!");
            }
        }
        private void SetFieldsEditable(bool editable)
        {
            textBox1.ReadOnly = !editable; // Last Name
            textBox2.ReadOnly = !editable; // First Name
            textBox4.ReadOnly = !editable; // Contact Number
            textBox5.ReadOnly = !editable; // Address
            textBox6.ReadOnly = !editable; // Region
            textBox7.ReadOnly = !editable; // Email
            txtPostalCode.ReadOnly = !editable; // Postal Code

            textBox3.ReadOnly = true; // Username stays locked
        }

        private void UserProfileForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
    

