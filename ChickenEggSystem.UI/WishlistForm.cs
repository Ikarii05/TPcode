
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.UI
{
    public partial class WishlistForm : Form
    {
        private int currentUserId;

        public WishlistForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
        }

        private void WishlistForm_Load(object sender, EventArgs e)
        {
            LoadWishlist();
        }

        private void LoadWishlist()
        {
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Wishlist
                    WHERE UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", currentUserId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvWishlist.DataSource = dt;
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvWishlist.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            int productId = Convert.ToInt32(
                dgvWishlist.SelectedRows[0].Cells["ProductID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Remove this product from your wishlist?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        DELETE FROM Wishlist
                        WHERE UserID = @UserID
                        AND ProductID = @ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product removed from wishlist!");
                LoadWishlist();
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvWishlist.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            int productId = Convert.ToInt32(
                dgvWishlist.SelectedRows[0].Cells["ProductID"].Value
            );

            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM [Cart]
                    WHERE UserID = @UserID
                    AND ProductID = @ProductID";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@UserID", currentUserId);
                    checkCmd.Parameters.AddWithValue("@ProductID", productId);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        string updateQuery = @"
                            UPDATE [Cart]
                            SET Quantity = Quantity + 1
                            WHERE UserID = @UserID
                            AND ProductID = @ProductID";

                        using (SqlCommand updateCmd =
                            new SqlCommand(updateQuery, con))
                        {
                            updateCmd.Parameters.AddWithValue("@UserID", currentUserId);
                            updateCmd.Parameters.AddWithValue("@ProductID", productId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string insertQuery = @"
                            INSERT INTO [Cart]
                            (UserID, ProductID, Quantity, DateAdded)
                            VALUES
                            (@UserID, @ProductID, 1, GETDATE())";

                        using (SqlCommand insertCmd =
                            new SqlCommand(insertQuery, con))
                        {
                            insertCmd.Parameters.AddWithValue("@UserID", currentUserId);
                            insertCmd.Parameters.AddWithValue("@ProductID", productId);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            MessageBox.Show("Product successfully added to cart!");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ProductDashboardForm productForm = new ProductDashboardForm();
            productForm.Show();

            this.Hide();
        }
    }
}
