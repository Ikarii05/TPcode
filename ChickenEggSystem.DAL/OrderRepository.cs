using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class OrderRepository
    {
        public System.Data.DataTable GetAdminOrders(string? statusFilter = null)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureOrderTables(connection);

            const string query = @"
                SELECT
                    O.OrderID,
                    O.DateCreated,
                    O.OrderStatus,
                    O.PaymentMethod,
                    O.RecipientName,
                    O.ContactNumber,
                    CONCAT_WS(NCHAR(13) + NCHAR(10), NULLIF(O.Street, ''), NULLIF(O.Barangay, ''),
                        NULLIF(O.Municipality, ''), NULLIF(O.Province, ''), NULLIF(O.PostalCode, '')) AS DeliveryAddress,
                    ISNULL((
                        SELECT STRING_AGG(
                            CAST(CONCAT(OI.ProductName, ' (', FORMAT(OI.Quantity, '0.##'), ' ', OI.SalesUnit, ')') AS NVARCHAR(MAX)),
                            NCHAR(13) + NCHAR(10)) WITHIN GROUP (ORDER BY OI.ProductName)
                        FROM dbo.CustomerOrderItems AS OI
                        WHERE OI.OrderID = O.OrderID
                    ), '') AS OrderedProducts,
                    ISNULL((
                        SELECT STRING_AGG(
                            CAST(CONCAT(OI.ProductName, N': PHP ',
                                CONVERT(NVARCHAR(30), CAST(OI.UnitPrice AS DECIMAL(18, 2)))) AS NVARCHAR(MAX)),
                            NCHAR(13) + NCHAR(10)) WITHIN GROUP (ORDER BY OI.ProductName)
                        FROM dbo.CustomerOrderItems AS OI
                        WHERE OI.OrderID = O.OrderID
                    ), '') AS ItemPrices,
                    O.Subtotal,
                    O.DeliveryFee,
                    O.TotalAmount,
                    O.DateDelivered
                FROM dbo.CustomerOrders AS O
                WHERE (@StatusFilter IS NULL OR O.OrderStatus = @StatusFilter)
                ORDER BY O.DateCreated DESC, O.OrderID DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue(
                "@StatusFilter",
                string.IsNullOrWhiteSpace(statusFilter)
                    ? DBNull.Value
                    : statusFilter);
            using Microsoft.Data.SqlClient.SqlDataAdapter adapter =
                new Microsoft.Data.SqlClient.SqlDataAdapter(command);
            System.Data.DataTable orders = new System.Data.DataTable();
            adapter.Fill(orders);
            return orders;
        }

        public bool UpdateOrderStatus(long orderID, string status)
        {
            if (orderID <= 0)
                throw new ArgumentOutOfRangeException(nameof(orderID));

            if (status is not ("Pending" or "For Delivery" or "Delivered"))
                throw new ArgumentException("The selected order status is not supported.", nameof(status));

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureOrderTables(connection);

            using SqlCommand command = new SqlCommand(
                @"UPDATE dbo.CustomerOrders
                  SET OrderStatus = @OrderStatus,
                      DateDelivered = CASE
                          WHEN @OrderStatus = 'Delivered' THEN
                              COALESCE(DateDelivered, SYSDATETIME())
                          ELSE NULL
                      END
                  WHERE OrderID = @OrderID;",
                connection);
            command.Parameters.AddWithValue("@OrderStatus", status);
            command.Parameters.AddWithValue("@OrderID", orderID);
            return command.ExecuteNonQuery() == 1;
        }

        public System.Data.DataTable GetOrderHistory(int userID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureOrderTables(connection);

            const string query = @"
                SELECT
                    O.OrderID,
                    O.DateCreated,
                    O.OrderStatus,
                    O.PaymentMethod,
                    O.RecipientName,
                    O.ContactNumber,
                    CONCAT_WS(NCHAR(13) + NCHAR(10), NULLIF(O.Street, ''), NULLIF(O.Barangay, ''),
                        NULLIF(O.Municipality, ''), NULLIF(O.Province, ''), NULLIF(O.PostalCode, '')) AS Address,
                    ISNULL((
                        SELECT STRING_AGG(
                            CAST(CONCAT(
                                OI.ProductName, ' (', FORMAT(OI.Quantity, '0.##'),
                                ' ', OI.SalesUnit, ')') AS NVARCHAR(MAX)),
                            NCHAR(13) + NCHAR(10)) WITHIN GROUP (ORDER BY OI.ProductName)
                        FROM dbo.CustomerOrderItems AS OI
                        WHERE OI.OrderID = O.OrderID
                    ), '') AS OrderedProducts,
                    ISNULL((
                        SELECT STRING_AGG(
                            CAST(CONCAT(
                                OI.ProductName, N': PHP ',
                                CONVERT(NVARCHAR(30), CAST(OI.UnitPrice AS DECIMAL(18, 2)))) AS NVARCHAR(MAX)),
                            NCHAR(13) + NCHAR(10)) WITHIN GROUP (ORDER BY OI.ProductName)
                        FROM dbo.CustomerOrderItems AS OI
                        WHERE OI.OrderID = O.OrderID
                    ), '') AS ItemPrices,
                    O.Subtotal,
                    O.DeliveryFee,
                    O.TotalAmount
                FROM dbo.CustomerOrders AS O
                INNER JOIN dbo.Customers AS C ON C.CustomerID = O.CustomerID
                WHERE C.UserID = @UserID
                ORDER BY O.DateCreated DESC, O.OrderID DESC;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            using Microsoft.Data.SqlClient.SqlDataAdapter adapter =
                new Microsoft.Data.SqlClient.SqlDataAdapter(command);
            System.Data.DataTable history = new System.Data.DataTable();
            adapter.Fill(history);
            return history;
        }

        public long PlaceOrder(
            int userID,
            string paymentMethod,
            decimal deliveryFee,
            long? productID = null,
            int productQuantity = 1,
            string? deliveryAddress = null)
        {
            if (productID.HasValue && productQuantity < 1)
                throw new ArgumentOutOfRangeException(nameof(productQuantity));

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureOrderTables(connection);

            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                int customerID;
                string recipientName;
                string contactNumber;
                string street;
                string barangay;
                string municipality;
                string province;
                string postalCode;

                using (SqlCommand customerCommand = new SqlCommand(
                    @"SELECT TOP (1)
                          C.CustomerID,
                          COALESCE(NULLIF(A.RecipientName, ''), C.FullName) AS RecipientName,
                          COALESCE(NULLIF(A.ContactNumber, ''), C.ContactNumber) AS ContactNumber,
                          A.Street,
                          A.Barangay,
                          A.Municipality,
                          A.Province,
                          A.PostalCode
                      FROM dbo.Customers AS C
                      LEFT JOIN dbo.CustomerAddresses AS A
                          ON A.CustomerID = C.CustomerID
                      WHERE C.UserID = @UserID
                      ORDER BY A.IsDefault DESC, A.AddressID DESC;",
                    connection,
                    transaction))
                {
                    customerCommand.Parameters.AddWithValue("@UserID", userID);
                    using SqlDataReader reader = customerCommand.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException("No customer profile is linked to this account.");

                    customerID = Convert.ToInt32(reader["CustomerID"]);
                    recipientName = ReadString(reader, "RecipientName");
                    contactNumber = ReadString(reader, "ContactNumber");
                    street = ReadString(reader, "Street");
                    barangay = ReadString(reader, "Barangay");
                    municipality = ReadString(reader, "Municipality");
                    province = ReadString(reader, "Province");
                    postalCode = ReadString(reader, "PostalCode");
                }

                if (!string.IsNullOrWhiteSpace(deliveryAddress))
                {
                    string[] addressParts = deliveryAddress.Split(',');
                    if (addressParts.Length < 4)
                    {
                        throw new InvalidOperationException(
                            "Enter the full delivery address as street, barangay, municipality, province, and optional postal code, separated by commas.");
                    }

                    street = addressParts[0].Trim();
                    barangay = addressParts[1].Trim();
                    municipality = addressParts[2].Trim();
                    province = addressParts[3].Trim();
                    postalCode = addressParts.Length > 4
                        ? string.Join(",", addressParts[4..]).Trim()
                        : string.Empty;
                }

                if (string.IsNullOrWhiteSpace(recipientName) ||
                    string.IsNullOrWhiteSpace(contactNumber) ||
                    string.IsNullOrWhiteSpace(street) ||
                    string.IsNullOrWhiteSpace(province))
                {
                    throw new InvalidOperationException(
                        "Complete your recipient name, contact number, street, and province in your profile before checkout.");
                }

                List<OrderLine> lines = LoadOrderLines(
                    connection,
                    transaction,
                    customerID,
                    productID,
                    productQuantity);
                if (lines.Count == 0)
                    throw new InvalidOperationException("There are no available items to check out.");

                decimal subtotal = 0m;
                foreach (OrderLine line in lines)
                    subtotal += line.LineTotal;

                long orderID;
                using (SqlCommand orderCommand = new SqlCommand(
                    @"INSERT INTO dbo.CustomerOrders
                          (CustomerID, RecipientName, ContactNumber, Street, Barangay,
                           Municipality, Province, PostalCode, PaymentMethod,
                           Subtotal, DeliveryFee, TotalAmount, OrderStatus, DateCreated)
                      VALUES
                          (@CustomerID, @RecipientName, @ContactNumber, @Street, @Barangay,
                           @Municipality, @Province, @PostalCode, @PaymentMethod,
                           @Subtotal, @DeliveryFee, @TotalAmount, 'Pending', SYSDATETIME());
                      SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                    connection,
                    transaction))
                {
                    orderCommand.Parameters.AddWithValue("@CustomerID", customerID);
                    orderCommand.Parameters.AddWithValue("@RecipientName", recipientName);
                    orderCommand.Parameters.AddWithValue("@ContactNumber", contactNumber);
                    orderCommand.Parameters.AddWithValue("@Street", street);
                    orderCommand.Parameters.AddWithValue("@Barangay", DbValue(barangay));
                    orderCommand.Parameters.AddWithValue("@Municipality", DbValue(municipality));
                    orderCommand.Parameters.AddWithValue("@Province", province);
                    orderCommand.Parameters.AddWithValue("@PostalCode", DbValue(postalCode));
                    orderCommand.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                    orderCommand.Parameters.AddWithValue("@Subtotal", subtotal);
                    orderCommand.Parameters.AddWithValue("@DeliveryFee", deliveryFee);
                    orderCommand.Parameters.AddWithValue("@TotalAmount", subtotal + deliveryFee);
                    orderID = Convert.ToInt64(orderCommand.ExecuteScalar());
                }

                foreach (OrderLine line in lines)
                {
                    using (SqlCommand itemCommand = new SqlCommand(
                        @"INSERT INTO dbo.CustomerOrderItems
                              (OrderID, ProductID, ProductName, SalesUnit, UnitPrice, Quantity, LineTotal)
                          VALUES
                              (@OrderID, @ProductID, @ProductName, @SalesUnit, @UnitPrice, @Quantity, @LineTotal);",
                        connection,
                        transaction))
                    {
                        itemCommand.Parameters.AddWithValue("@OrderID", orderID);
                        itemCommand.Parameters.AddWithValue("@ProductID", line.ProductID);
                        itemCommand.Parameters.AddWithValue("@ProductName", line.ProductName);
                        itemCommand.Parameters.AddWithValue("@SalesUnit", line.SalesUnit);
                        itemCommand.Parameters.AddWithValue("@UnitPrice", line.UnitPrice);
                        itemCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
                        itemCommand.Parameters.AddWithValue("@LineTotal", line.LineTotal);
                        itemCommand.ExecuteNonQuery();
                    }
                }

                if (!productID.HasValue)
                {
                    using SqlCommand clearCartCommand = new SqlCommand(
                        @"DELETE SCI
                          FROM dbo.ShoppingCartItems AS SCI
                          INNER JOIN dbo.ShoppingCarts AS SC ON SC.CartID = SCI.CartID
                          WHERE SC.CustomerID = @CustomerID AND SC.CartStatus = 'Active';",
                        connection,
                        transaction);
                    clearCartCommand.Parameters.AddWithValue("@CustomerID", customerID);
                    clearCartCommand.ExecuteNonQuery();
                }

                transaction.Commit();
                return orderID;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static List<OrderLine> LoadOrderLines(
            SqlConnection connection,
            SqlTransaction transaction,
            int customerID,
            long? productID,
            int productQuantity)
        {
            const string query = @"
                SELECT
                    P.ProductID,
                    P.ProductName,
                    SU.UnitName AS SalesUnit,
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
                    ISNULL(PI.QuantityOnHand, 0) AS QuantityOnHand,
                    ISNULL(PI.QuantityReserved, 0) AS QuantityReserved
                FROM dbo.Products AS P WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.ProductUnits AS SU ON SU.UnitID = P.SalesUnitID
                LEFT JOIN dbo.ProductInventory AS PI WITH (UPDLOCK, HOLDLOCK)
                    ON PI.ProductID = P.ProductID
                LEFT JOIN dbo.ShoppingCartItems AS SCI
                    ON SCI.ProductID = P.ProductID AND @ProductID IS NULL
                LEFT JOIN dbo.ShoppingCarts AS SC
                    ON SC.CartID = SCI.CartID AND SC.CartStatus = 'Active'
                WHERE P.IsActive = 1
                  AND P.IsArchived = 0
                  AND ((@ProductID IS NOT NULL AND P.ProductID = @ProductID)
                       OR (@ProductID IS NULL AND SC.CustomerID = @CustomerID));";

            List<OrderLine> lines = new List<OrderLine>();
            using SqlCommand command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@CustomerID", customerID);
            command.Parameters.AddWithValue("@ProductID", productID.HasValue
                ? productID.Value
                : DBNull.Value);
            command.Parameters.AddWithValue("@ProductQuantity", productQuantity);
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                decimal quantity = Convert.ToDecimal(reader["Quantity"]);
                decimal available = Convert.ToDecimal(reader["QuantityOnHand"]) -
                    Convert.ToDecimal(reader["QuantityReserved"]);
                if (quantity <= 0m || available < quantity)
                {
                    throw new InvalidOperationException(
                        "There is not enough stock for " + reader["ProductName"] + ". Please review your cart.");
                }

                decimal unitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                lines.Add(new OrderLine(
                    Convert.ToInt64(reader["ProductID"]),
                    Convert.ToString(reader["ProductName"]) ?? string.Empty,
                    Convert.ToString(reader["SalesUnit"]) ?? string.Empty,
                    unitPrice,
                    quantity,
                    unitPrice * quantity));
            }

            reader.Close();
            foreach (OrderLine line in lines)
            {
                using SqlCommand reserveCommand = new SqlCommand(
                    @"UPDATE dbo.ProductInventory
                      SET QuantityReserved = ISNULL(QuantityReserved, 0) + @Quantity
                      WHERE ProductID = @ProductID;",
                    connection,
                    transaction);
                reserveCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
                reserveCommand.Parameters.AddWithValue("@ProductID", line.ProductID);
                if (reserveCommand.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Inventory changed while placing the order. Please try again.");
            }

            return lines;
        }

        private static void EnsureOrderTables(SqlConnection connection)
        {
            const string query = @"
                IF OBJECT_ID(N'dbo.CustomerOrders', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.CustomerOrders
                    (
                        OrderID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        CustomerID INT NOT NULL,
                        RecipientName NVARCHAR(200) NOT NULL,
                        ContactNumber NVARCHAR(50) NOT NULL,
                        Street NVARCHAR(250) NOT NULL,
                        Barangay NVARCHAR(150) NULL,
                        Municipality NVARCHAR(150) NULL,
                        Province NVARCHAR(150) NOT NULL,
                        PostalCode NVARCHAR(20) NULL,
                        PaymentMethod NVARCHAR(50) NOT NULL,
                        Subtotal DECIMAL(18,2) NOT NULL,
                        DeliveryFee DECIMAL(18,2) NOT NULL,
                        TotalAmount DECIMAL(18,2) NOT NULL,
                        OrderStatus NVARCHAR(30) NOT NULL,
                        DateCreated DATETIME2 NOT NULL,
                        DateDelivered DATETIME2 NULL
                    );
                END;

                IF COL_LENGTH(N'dbo.CustomerOrders', N'DateDelivered') IS NULL
                    ALTER TABLE dbo.CustomerOrders
                        ADD DateDelivered DATETIME2 NULL;

                IF OBJECT_ID(N'dbo.CustomerOrderItems', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.CustomerOrderItems
                    (
                        OrderItemID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        OrderID BIGINT NOT NULL,
                        ProductID BIGINT NOT NULL,
                        ProductName NVARCHAR(200) NOT NULL,
                        SalesUnit NVARCHAR(100) NOT NULL,
                        UnitPrice DECIMAL(18,2) NOT NULL,
                        Quantity DECIMAL(18,2) NOT NULL,
                        LineTotal DECIMAL(18,2) NOT NULL,
                        CONSTRAINT FK_CustomerOrderItems_CustomerOrders
                            FOREIGN KEY (OrderID) REFERENCES dbo.CustomerOrders(OrderID)
                    );
                END;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
        }

        private static object DbValue(string value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;

        private static string ReadString(SqlDataReader reader, string columnName) =>
            reader[columnName] == DBNull.Value
                ? string.Empty
                : Convert.ToString(reader[columnName]) ?? string.Empty;

        private sealed record OrderLine(
            long ProductID,
            string ProductName,
            string SalesUnit,
            decimal UnitPrice,
            decimal Quantity,
            decimal LineTotal);
    }
}
