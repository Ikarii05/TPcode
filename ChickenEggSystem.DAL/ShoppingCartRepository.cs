using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class ShoppingCartRepository
    {
        public void AddProduct(int userID, long productID, int quantity = 1)
        {
            if (quantity < 1)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least one.");

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            int customerID;
            using (SqlCommand customerCommand = new SqlCommand(
                "SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID;",
                connection,
                transaction))
            {
                customerCommand.Parameters.AddWithValue("@UserID", userID);
                object? customerResult = customerCommand.ExecuteScalar();
                if (customerResult == null || customerResult == DBNull.Value)
                    throw new InvalidOperationException("No customer profile is linked to this account.");

                customerID = Convert.ToInt32(customerResult);
            }

            int salesUnitID;
            int availableStock;
            using (SqlCommand productCommand = new SqlCommand(
                @"SELECT P.SalesUnitID,
                         ISNULL(PI.QuantityOnHand, 0) - ISNULL(PI.QuantityReserved, 0) AS AvailableStock
                  FROM dbo.Products AS P WITH (UPDLOCK, HOLDLOCK)
                  LEFT JOIN dbo.ProductInventory AS PI WITH (UPDLOCK, HOLDLOCK)
                    ON PI.ProductID = P.ProductID
                  WHERE P.ProductID = @ProductID
                    AND P.IsActive = 1
                    AND P.IsArchived = 0;",
                connection,
                transaction))
            {
                productCommand.Parameters.AddWithValue("@ProductID", productID);
                using SqlDataReader reader = productCommand.ExecuteReader();
                if (!reader.Read())
                    throw new InvalidOperationException("This product is no longer available.");

                salesUnitID = Convert.ToInt32(reader["SalesUnitID"]);
                availableStock = Convert.ToInt32(reader["AvailableStock"]);
            }

            if (availableStock < quantity)
                throw new InvalidOperationException("The requested quantity exceeds the available stock.");

            long cartID;
            using (SqlCommand cartCommand = new SqlCommand(
                @"SELECT CartID
                  FROM dbo.ShoppingCarts WITH (UPDLOCK, HOLDLOCK)
                  WHERE CustomerID = @CustomerID AND CartStatus = 'Active';",
                connection,
                transaction))
            {
                cartCommand.Parameters.AddWithValue("@CustomerID", customerID);
                object? cartResult = cartCommand.ExecuteScalar();
                if (cartResult == null || cartResult == DBNull.Value)
                {
                    cartCommand.CommandText = @"
                        INSERT INTO dbo.ShoppingCarts (CustomerID)
                        VALUES (@CustomerID);
                        SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
                    cartID = Convert.ToInt64(cartCommand.ExecuteScalar());
                }
                else
                {
                    cartID = Convert.ToInt64(cartResult);
                }
            }

            int currentQuantity = 0;
            using (SqlCommand itemCommand = new SqlCommand(
                @"SELECT Quantity
                  FROM dbo.ShoppingCartItems WITH (UPDLOCK, HOLDLOCK)
                  WHERE CartID = @CartID
                    AND ProductID = @ProductID
                    AND SelectedUnitID = @SelectedUnitID;",
                connection,
                transaction))
            {
                itemCommand.Parameters.AddWithValue("@CartID", cartID);
                itemCommand.Parameters.AddWithValue("@ProductID", productID);
                itemCommand.Parameters.AddWithValue("@SelectedUnitID", salesUnitID);
                object? quantityResult = itemCommand.ExecuteScalar();
                if (quantityResult != null && quantityResult != DBNull.Value)
                    currentQuantity = Convert.ToInt32(quantityResult);
            }

            if (currentQuantity + quantity > availableStock)
                throw new InvalidOperationException("The cart quantity cannot exceed available stock.");

            if (currentQuantity > 0)
            {
                using SqlCommand updateCommand = new SqlCommand(
                    @"UPDATE dbo.ShoppingCartItems
                      SET Quantity = Quantity + @Quantity,
                          DateUpdated = SYSDATETIME()
                      WHERE CartID = @CartID
                        AND ProductID = @ProductID
                        AND SelectedUnitID = @SelectedUnitID;",
                    connection,
                    transaction);
                updateCommand.Parameters.AddWithValue("@CartID", cartID);
                updateCommand.Parameters.AddWithValue("@ProductID", productID);
                updateCommand.Parameters.AddWithValue("@SelectedUnitID", salesUnitID);
                updateCommand.Parameters.AddWithValue("@Quantity", quantity);
                updateCommand.ExecuteNonQuery();
            }
            else
            {
                using SqlCommand insertCommand = new SqlCommand(
                    @"INSERT INTO dbo.ShoppingCartItems
                          (CartID, ProductID, Quantity, SelectedUnitID)
                      VALUES
                          (@CartID, @ProductID, @Quantity, @SelectedUnitID);",
                    connection,
                    transaction);
                insertCommand.Parameters.AddWithValue("@CartID", cartID);
                insertCommand.Parameters.AddWithValue("@ProductID", productID);
                insertCommand.Parameters.AddWithValue("@SelectedUnitID", salesUnitID);
                insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                insertCommand.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public bool RemoveProduct(int userID, long productID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            const string query = @"
                DELETE SCI
                FROM dbo.ShoppingCartItems AS SCI
                INNER JOIN dbo.ShoppingCarts AS SC ON SCI.CartID = SC.CartID
                INNER JOIN dbo.Customers AS C ON SC.CustomerID = C.CustomerID
                WHERE C.UserID = @UserID
                  AND SC.CartStatus = 'Active'
                  AND SCI.ProductID = @ProductID;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            command.Parameters.AddWithValue("@ProductID", productID);
            return command.ExecuteNonQuery() > 0;
        }

        public int GetAvailableStock(long productID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            const string query = @"
                SELECT CASE
                    WHEN P.IsActive = 1 AND P.IsArchived = 0
                        THEN ISNULL(PI.QuantityOnHand, 0) - ISNULL(PI.QuantityReserved, 0)
                    ELSE 0
                END
                FROM dbo.Products AS P
                LEFT JOIN dbo.ProductInventory AS PI ON PI.ProductID = P.ProductID
                WHERE P.ProductID = @ProductID;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", productID);
            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value
                ? 0
                : Math.Max(0, Convert.ToInt32(result));
        }

        public bool IsProductAvailable(long productID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (
                        SELECT 1
                        FROM dbo.Products AS P
                        INNER JOIN dbo.ProductInventory AS PI
                            ON PI.ProductID = P.ProductID
                        WHERE P.ProductID = @ProductID
                          AND P.IsActive = 1
                          AND P.IsArchived = 0
                          AND ISNULL(PI.QuantityOnHand, 0) > ISNULL(PI.QuantityReserved, 0)
                    ) THEN 1
                    ELSE 0
                END;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductID", productID);
            return Convert.ToBoolean(command.ExecuteScalar());
        }

        public DataTable GetItems(int userID, long? productID = null, int productQuantity = 1)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            const string query = @"
                SELECT
                    P.ProductID,
                    P.ProductName,
                    PC.CategoryName,
                    CASE
                        WHEN P.ProductGroupID = 3 THEN
                            CASE
                                WHEN UPPER(P.ProductName) LIKE '%BREAST%' THEN CAST(220 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%FEET%' THEN CAST(75 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%LEG%' THEN CAST(150 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%NECK%' THEN CAST(100 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%THIGH%' THEN CAST(170 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%WING%' THEN CAST(190 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%GIZZARD%' THEN CAST(130 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%INTESTINE%' THEN CAST(90 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%LIVER%' THEN CAST(120 AS DECIMAL(18, 2))
                                ELSE P.SellingPrice
                            END
                        ELSE P.SellingPrice
                    END AS UnitPrice,
                    CASE WHEN @ProductID IS NULL THEN SCI.Quantity ELSE @ProductQuantity END AS Quantity,
                    SU.UnitName AS SalesUnit,
                    CASE
                        WHEN P.ProductGroupID = 3 THEN
                            (CASE
                                WHEN UPPER(P.ProductName) LIKE '%BREAST%' THEN CAST(220 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%FEET%' THEN CAST(75 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%LEG%' THEN CAST(150 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%NECK%' THEN CAST(100 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%THIGH%' THEN CAST(170 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%WING%' THEN CAST(190 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%GIZZARD%' THEN CAST(130 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%INTESTINE%' THEN CAST(90 AS DECIMAL(18, 2))
                                WHEN UPPER(P.ProductName) LIKE '%LIVER%' THEN CAST(120 AS DECIMAL(18, 2))
                                ELSE P.SellingPrice
                            END) * CASE WHEN @ProductID IS NULL THEN SCI.Quantity ELSE @ProductQuantity END
                        ELSE P.SellingPrice * CASE WHEN @ProductID IS NULL THEN SCI.Quantity ELSE @ProductQuantity END
                    END AS LineTotal
                FROM dbo.Products AS P
                INNER JOIN dbo.ProductCategories AS PC ON P.CategoryID = PC.CategoryID
                INNER JOIN dbo.ProductUnits AS SU ON P.SalesUnitID = SU.UnitID
                LEFT JOIN dbo.ShoppingCartItems AS SCI
                    ON SCI.ProductID = P.ProductID AND @ProductID IS NULL
                LEFT JOIN dbo.ShoppingCarts AS SC
                    ON SCI.CartID = SC.CartID AND SC.CartStatus = 'Active'
                LEFT JOIN dbo.ProductInventory AS PI
                    ON PI.ProductID = P.ProductID
                INNER JOIN dbo.Customers AS C
                    ON C.UserID = @UserID
                   AND (SC.CustomerID = C.CustomerID OR @ProductID IS NOT NULL)
                WHERE P.IsActive = 1
                  AND P.IsArchived = 0
                  AND ((@ProductID IS NULL AND SC.CartID IS NOT NULL)
                       OR (@ProductID IS NOT NULL
                           AND P.ProductID = @ProductID
                           AND ISNULL(PI.QuantityOnHand, 0) > ISNULL(PI.QuantityReserved, 0)))
                ORDER BY P.ProductName;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            command.Parameters.AddWithValue("@ProductID", productID.HasValue
                ? productID.Value
                : DBNull.Value);
            command.Parameters.AddWithValue("@ProductQuantity", productQuantity);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable items = new DataTable();
            adapter.Fill(items);
            return items;
        }
    }
}
