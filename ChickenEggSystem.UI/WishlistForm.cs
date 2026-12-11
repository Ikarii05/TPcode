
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
                    FROM dbo.vw_CustomerWishlist
                    WHERE CustomerID IN (
                        SELECT CustomerID
                        FROM dbo.Customers
                        WHERE UserID = @UserID
                    );";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", currentUserId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvWishlist.DataSource = dt;

                        foreach (string columnName in new[]
                        {
                            "CustomerID",
                            "WishlistID",
                            "QuantityReserved"
                        })
                        {
                            DataGridViewColumn? column = dgvWishlist.Columns[columnName];
                            if (column != null)
                            {
                                column.Visible = false;
                            }
                        }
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

            long wishlistItemId = Convert.ToInt64(
                dgvWishlist.SelectedRows[0].Cells["WishlistItemID"].Value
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
                        DELETE WI
                        FROM dbo.WishlistItems AS WI
                        INNER JOIN dbo.Wishlists AS W
                            ON WI.WishlistID = W.WishlistID
                        INNER JOIN dbo.Customers AS C
                            ON W.CustomerID = C.CustomerID
                        WHERE C.UserID = @UserID
                          AND WI.WishlistItemID = @WishlistItemID;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserID", currentUserId);
                        cmd.Parameters.AddWithValue("@WishlistItemID", wishlistItemId);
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

            long productId = Convert.ToInt64(
                dgvWishlist.SelectedRows[0].Cells["ProductID"].Value
            );

            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string customerQuery = @"
                        SELECT CustomerID
                        FROM dbo.Customers
                        WHERE UserID = @UserID;";

                    int? customerId;
                    using (SqlCommand customerCmd =
                           new SqlCommand(customerQuery, con, transaction))
                    {
                        customerCmd.Parameters.AddWithValue("@UserID", currentUserId);
                        object customerResult = customerCmd.ExecuteScalar();
                        customerId = customerResult == null || customerResult == DBNull.Value
                            ? null
                            : Convert.ToInt32(customerResult);
                    }

                    if (!customerId.HasValue)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            "No customer profile is linked to this account. Please contact an administrator.",
                            "Customer Profile Required",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    long? cartId;
                    string cartQuery = @"
                        SELECT CartID
                        FROM dbo.ShoppingCarts
                        WHERE CustomerID = @CustomerID
                          AND CartStatus = 'Active';";

                    using (SqlCommand cartCmd =
                           new SqlCommand(cartQuery, con, transaction))
                    {
                        cartCmd.Parameters.AddWithValue("@CustomerID", customerId.Value);
                        object cartResult = cartCmd.ExecuteScalar();
                        cartId = cartResult == null || cartResult == DBNull.Value
                            ? null
                            : Convert.ToInt64(cartResult);
                    }

                    if (!cartId.HasValue)
                    {
                        string createCartQuery = @"
                            INSERT INTO dbo.ShoppingCarts (CustomerID)
                            VALUES (@CustomerID);
                            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

                        using (SqlCommand createCartCmd =
                               new SqlCommand(createCartQuery, con, transaction))
                        {
                            createCartCmd.Parameters.AddWithValue("@CustomerID", customerId.Value);
                            cartId = Convert.ToInt64(createCartCmd.ExecuteScalar());
                        }
                    }

                    string unitQuery = @"
                        SELECT SalesUnitID
                        FROM dbo.Products
                        WHERE ProductID = @ProductID
                          AND IsActive = 1
                          AND IsArchived = 0;";

                    int? selectedUnitId;
                    using (SqlCommand unitCmd =
                           new SqlCommand(unitQuery, con, transaction))
                    {
                        unitCmd.Parameters.AddWithValue("@ProductID", productId);
                        object unitResult = unitCmd.ExecuteScalar();
                        selectedUnitId = unitResult == null || unitResult == DBNull.Value
                            ? null
                            : Convert.ToInt32(unitResult);
                    }

                    if (!selectedUnitId.HasValue)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            "This product is no longer available.",
                            "Product Unavailable",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    string updateQuery = @"
                        UPDATE dbo.ShoppingCartItems
                        SET Quantity = Quantity + 1,
                            DateUpdated = SYSDATETIME()
                        WHERE CartID = @CartID
                          AND ProductID = @ProductID
                          AND SelectedUnitID = @SelectedUnitID;";

                    using (SqlCommand updateCmd =
                           new SqlCommand(updateQuery, con, transaction))
                    {
                        updateCmd.Parameters.AddWithValue("@CartID", cartId.Value);
                        updateCmd.Parameters.AddWithValue("@ProductID", productId);
                        updateCmd.Parameters.AddWithValue("@SelectedUnitID", selectedUnitId.Value);

                        if (updateCmd.ExecuteNonQuery() == 0)
                        {
                            string insertQuery = @"
                                INSERT INTO dbo.ShoppingCartItems
                                    (CartID, ProductID, Quantity, SelectedUnitID)
                                VALUES
                                    (@CartID, @ProductID, 1, @SelectedUnitID);";

                            using (SqlCommand insertCmd =
                                   new SqlCommand(insertQuery, con, transaction))
                            {
                                insertCmd.Parameters.AddWithValue("@CartID", cartId.Value);
                                insertCmd.Parameters.AddWithValue("@ProductID", productId);
                                insertCmd.Parameters.AddWithValue("@SelectedUnitID", selectedUnitId.Value);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                }
            }

            MessageBox.Show("Product successfully added to cart!");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
