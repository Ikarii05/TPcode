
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
            AppIcon.Apply(this);
            currentUserId = userId;
            dgvWishlist.ReadOnly = true;
            dgvWishlist.AllowUserToAddRows = false;
            dgvWishlist.AllowUserToDeleteRows = false;
            dgvWishlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWishlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LayoutWishlistContents();
            if (Controls["AppFormContent"] is Control contentPanel)
                contentPanel.SizeChanged += (_, _) => LayoutWishlistContents();
        }

        private void LayoutWishlistContents()
        {
            if (Controls["AppFormContent"] is not Control contentPanel)
                return;

            const int horizontalMargin = 40;
            const int gridTop = 90;
            const int buttonWidth = 153;
            const int buttonHeight = 38;
            const int buttonGap = 20;
            int contentWidth = contentPanel.ClientSize.Width;
            int contentHeight = contentPanel.ClientSize.Height;
            int buttonTop = contentHeight - buttonHeight - 24;

            label1.Location = new Point((contentWidth - label1.Width) / 2, 14);
            label2.Location = new Point((contentWidth - label2.Width) / 2, 43);
            dgvWishlist.Location = new Point(horizontalMargin, gridTop);
            dgvWishlist.Size = new Size(
                Math.Max(200, contentWidth - horizontalMargin * 2),
                Math.Max(140, buttonTop - gridTop - 20));

            int buttonGroupWidth = buttonWidth * 3 + buttonGap * 2;
            int buttonLeft = (contentWidth - buttonGroupWidth) / 2;
            btnAddToCart.Size = new Size(buttonWidth, buttonHeight);
            btnRemoveWishlist.Size = new Size(buttonWidth, buttonHeight);
            btnBack.Size = new Size(buttonWidth, buttonHeight);
            btnAddToCart.Location = new Point(buttonLeft, buttonTop);
            btnRemoveWishlist.Location = new Point(buttonLeft + buttonWidth + buttonGap, buttonTop);
            btnBack.Location = new Point(buttonLeft + (buttonWidth + buttonGap) * 2, buttonTop);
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
                        dgvWishlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        if (dgvWishlist.Columns.Contains("ProductDescription"))
                        {
                            DataGridViewColumn descriptionColumn = dgvWishlist.Columns["ProductDescription"];
                            descriptionColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                            descriptionColumn.FillWeight = 220;
                            descriptionColumn.MinimumWidth = 200;
                        }

                        foreach (string columnName in new[]
                        {
                            "CustomerID",
                            "WishlistID",
                            "QuantityReserved",
                            "QuantityOnHand"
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

            DataGridViewRow selectedRow = dgvWishlist.SelectedRows[0];
            if (!dgvWishlist.Columns.Contains("ProductID") ||
                !dgvWishlist.Columns.Contains("WishlistItemID") ||
                selectedRow.Cells["ProductID"].Value == null ||
                selectedRow.Cells["WishlistItemID"].Value == null ||
                selectedRow.Cells["ProductID"].Value == DBNull.Value ||
                selectedRow.Cells["WishlistItemID"].Value == DBNull.Value)
            {
                MessageBox.Show(
                    "The selected wishlist item cannot be added to the cart.",
                    "Wishlist Item Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            long productId = Convert.ToInt64(selectedRow.Cells["ProductID"].Value);
            long wishlistItemId = Convert.ToInt64(selectedRow.Cells["WishlistItemID"].Value);
            int? requestedQuantity = PromptForQuantity(productId);
            if (!requestedQuantity.HasValue)
                return;

            try
            {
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
                        SELECT P.SalesUnitID,
                               ISNULL(PI.QuantityOnHand, 0) - ISNULL(PI.QuantityReserved, 0) AS AvailableStock
                        FROM dbo.Products AS P
                        LEFT JOIN dbo.ProductInventory AS PI ON PI.ProductID = P.ProductID
                        WHERE P.ProductID = @ProductID
                          AND P.IsActive = 1
                          AND P.IsArchived = 0;";

                    int? selectedUnitId;
                    int availableStock;
                    using (SqlCommand unitCmd =
                           new SqlCommand(unitQuery, con, transaction))
                    {
                        unitCmd.Parameters.AddWithValue("@ProductID", productId);
                        using (SqlDataReader unitReader = unitCmd.ExecuteReader())
                        {
                            if (unitReader.Read())
                            {
                                selectedUnitId = Convert.ToInt32(unitReader["SalesUnitID"]);
                                availableStock = Convert.ToInt32(unitReader["AvailableStock"]);
                            }
                            else
                            {
                                selectedUnitId = null;
                                availableStock = 0;
                            }
                        }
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

                    int existingCartQuantity = 0;
                    string cartQuantityQuery = @"
                        SELECT Quantity
                        FROM dbo.ShoppingCartItems
                        WHERE CartID = @CartID
                          AND ProductID = @ProductID
                          AND SelectedUnitID = @SelectedUnitID;";
                    using (SqlCommand cartQuantityCmd =
                           new SqlCommand(cartQuantityQuery, con, transaction))
                    {
                        cartQuantityCmd.Parameters.AddWithValue("@CartID", cartId.Value);
                        cartQuantityCmd.Parameters.AddWithValue("@ProductID", productId);
                        cartQuantityCmd.Parameters.AddWithValue("@SelectedUnitID", selectedUnitId.Value);
                        object cartQuantityResult = cartQuantityCmd.ExecuteScalar();
                        if (cartQuantityResult != null && cartQuantityResult != DBNull.Value)
                            existingCartQuantity = Convert.ToInt32(cartQuantityResult);
                    }

                    if (existingCartQuantity + requestedQuantity.Value > availableStock)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            "The requested quantity exceeds the available stock for this product.",
                            "Insufficient Stock",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    string updateQuery = @"
                        UPDATE dbo.ShoppingCartItems
                        SET Quantity = Quantity + @Quantity,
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
                        updateCmd.Parameters.AddWithValue("@Quantity", requestedQuantity.Value);

                        if (updateCmd.ExecuteNonQuery() == 0)
                        {
                            string insertQuery = @"
                                INSERT INTO dbo.ShoppingCartItems
                                    (CartID, ProductID, Quantity, SelectedUnitID)
                                VALUES
                                    (@CartID, @ProductID, @Quantity, @SelectedUnitID);";

                            using (SqlCommand insertCmd =
                                   new SqlCommand(insertQuery, con, transaction))
                            {
                                insertCmd.Parameters.AddWithValue("@CartID", cartId.Value);
                                insertCmd.Parameters.AddWithValue("@ProductID", productId);
                                insertCmd.Parameters.AddWithValue("@SelectedUnitID", selectedUnitId.Value);
                                insertCmd.Parameters.AddWithValue("@Quantity", requestedQuantity.Value);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    string removeWishlistItemQuery = @"
                        DELETE WI
                        FROM dbo.WishlistItems AS WI
                        INNER JOIN dbo.Wishlists AS W
                            ON WI.WishlistID = W.WishlistID
                        INNER JOIN dbo.Customers AS C
                            ON W.CustomerID = C.CustomerID
                        WHERE C.UserID = @UserID
                          AND WI.WishlistItemID = @WishlistItemID;";

                    using (SqlCommand removeWishlistItemCmd =
                           new SqlCommand(removeWishlistItemQuery, con, transaction))
                    {
                        removeWishlistItemCmd.Parameters.AddWithValue("@UserID", currentUserId);
                        removeWishlistItemCmd.Parameters.AddWithValue("@WishlistItemID", wishlistItemId);
                        if (removeWishlistItemCmd.ExecuteNonQuery() != 1)
                        {
                            throw new InvalidOperationException(
                                "The wishlist item could not be removed. The cart was not changed.");
                        }
                    }

                    transaction.Commit();
                }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not add the product to your cart: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                requestedQuantity.Value + " item(s) added to cart and removed from your wishlist.",
                "Cart Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadWishlist();
        }

        private int? PromptForQuantity(long productId)
        {
            int availableStock;
            try
            {
                availableStock = new ShoppingCartRepository().GetAvailableStock(productId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not check product availability: " + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return null;
            }

            if (availableStock < 1)
            {
                MessageBox.Show(
                    "This product is currently out of stock or unavailable.",
                    "Product Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return null;
            }

            using Form quantityForm = new Form
            {
                Text = "Select Quantity",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.LightPink,
                ClientSize = new Size(310, 145)
            };
            Label prompt = new Label
            {
                Text = "How many would you like? (Available: " + availableStock + ")",
                AutoSize = true,
                Location = new Point(15, 15)
            };
            NumericUpDown quantityInput = new NumericUpDown
            {
                Minimum = 1,
                Maximum = availableStock,
                Value = 1,
                Location = new Point(18, 48),
                Width = 270
            };
            Button confirmButton = new Button
            {
                Text = "Add to Cart",
                DialogResult = DialogResult.OK,
                Location = new Point(105, 95),
                Width = 85
            };
            Button cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(200, 95),
                Width = 85
            };

            quantityForm.Controls.Add(prompt);
            quantityForm.Controls.Add(quantityInput);
            quantityForm.Controls.Add(confirmButton);
            quantityForm.Controls.Add(cancelButton);
            quantityForm.AcceptButton = confirmButton;
            quantityForm.CancelButton = cancelButton;
            AppIcon.ApplyButtonHover(quantityForm);

            return quantityForm.ShowDialog(this) == DialogResult.OK
                ? decimal.ToInt32(quantityInput.Value)
                : null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
