using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public enum BreedWishlistAddResult
    {
        Added,
        AlreadyExists,
        CustomerProfileMissing
    }

    public class WishlistRepository
    {
        public BreedWishlistAddResult AddBreed(
            int userID,
            int breedID,
            int categoryID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            EnsureBreedWishlistTable(connection, transaction);

            int customerID;
            using (SqlCommand customerCommand = new SqlCommand(
                "SELECT CustomerID FROM dbo.Customers WHERE UserID = @UserID;",
                connection,
                transaction))
            {
                customerCommand.Parameters.AddWithValue("@UserID", userID);
                object? customerResult = customerCommand.ExecuteScalar();
                if (customerResult == null || customerResult == DBNull.Value)
                {
                    transaction.Rollback();
                    return BreedWishlistAddResult.CustomerProfileMissing;
                }

                customerID = Convert.ToInt32(customerResult);
            }

            long wishlistID;
            using (SqlCommand wishlistCommand = new SqlCommand(
                "SELECT WishlistID FROM dbo.Wishlists WITH (UPDLOCK, HOLDLOCK) WHERE CustomerID = @CustomerID;",
                connection,
                transaction))
            {
                wishlistCommand.Parameters.AddWithValue("@CustomerID", customerID);
                object? wishlistResult = wishlistCommand.ExecuteScalar();
                if (wishlistResult == null || wishlistResult == DBNull.Value)
                {
                    wishlistCommand.CommandText = @"
                        INSERT INTO dbo.Wishlists (CustomerID)
                        VALUES (@CustomerID);
                        SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
                    wishlistID = Convert.ToInt64(wishlistCommand.ExecuteScalar());
                }
                else
                {
                    wishlistID = Convert.ToInt64(wishlistResult);
                }
            }

            bool added;
            using (SqlCommand itemCommand = new SqlCommand(
                @"IF EXISTS (
                      SELECT 1
                      FROM dbo.WishlistBreedItems WITH (UPDLOCK, HOLDLOCK)
                      WHERE WishlistID = @WishlistID
                        AND BreedID = @BreedID
                        AND CategoryID = @CategoryID
                  )
                  BEGIN
                      SELECT CAST(0 AS BIT);
                  END
                  ELSE
                  BEGIN
                      INSERT INTO dbo.WishlistBreedItems (WishlistID, BreedID, CategoryID)
                      VALUES (@WishlistID, @BreedID, @CategoryID);
                      SELECT CAST(1 AS BIT);
                  END;",
                connection,
                transaction))
            {
                itemCommand.Parameters.AddWithValue("@WishlistID", wishlistID);
                itemCommand.Parameters.AddWithValue("@BreedID", breedID);
                itemCommand.Parameters.AddWithValue("@CategoryID", categoryID);
                added = Convert.ToBoolean(itemCommand.ExecuteScalar());
            }

            transaction.Commit();
            return added
                ? BreedWishlistAddResult.Added
                : BreedWishlistAddResult.AlreadyExists;
        }

        public DataTable GetBreedItems(int userID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureBreedWishlistTable(connection, null);

            const string query = @"
                SELECT
                    WBI.WishlistBreedItemID,
                    WBI.WishlistID,
                    WBI.BreedID,
                    WBI.CategoryID,
                    C.CustomerID,
                    B.BreedName,
                    BT.BreedTypeName,
                    B.PrimaryPurpose,
                    B.OriginCountry,
                    B.Description AS BreedDescription,
                    PC.CategoryName
                FROM dbo.WishlistBreedItems AS WBI
                INNER JOIN dbo.Wishlists AS W
                    ON WBI.WishlistID = W.WishlistID
                INNER JOIN dbo.Customers AS C
                    ON W.CustomerID = C.CustomerID
                INNER JOIN dbo.Breeds AS B
                    ON WBI.BreedID = B.BreedID
                LEFT JOIN dbo.BreedTypes AS BT
                    ON B.BreedTypeID = BT.BreedTypeID
                INNER JOIN dbo.ProductCategories AS PC
                    ON WBI.CategoryID = PC.CategoryID
                WHERE C.UserID = @UserID
                ORDER BY B.BreedName;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);

            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public bool RemoveBreed(int userID, long wishlistBreedItemID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            EnsureBreedWishlistTable(connection, null);

            const string query = @"
                DELETE WBI
                FROM dbo.WishlistBreedItems AS WBI
                INNER JOIN dbo.Wishlists AS W
                    ON WBI.WishlistID = W.WishlistID
                INNER JOIN dbo.Customers AS C
                    ON W.CustomerID = C.CustomerID
                WHERE C.UserID = @UserID
                  AND WBI.WishlistBreedItemID = @WishlistBreedItemID;";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);
            command.Parameters.AddWithValue("@WishlistBreedItemID", wishlistBreedItemID);
            return command.ExecuteNonQuery() > 0;
        }

        private static void EnsureBreedWishlistTable(
            SqlConnection connection,
            SqlTransaction? transaction)
        {
            const string query = @"
                IF OBJECT_ID(N'dbo.WishlistBreedItems', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.WishlistBreedItems
                    (
                        WishlistBreedItemID BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        WishlistID BIGINT NOT NULL,
                        BreedID INT NOT NULL,
                        CategoryID INT NOT NULL,
                        DateAdded DATETIME2 NOT NULL
                            CONSTRAINT DF_WishlistBreedItems_DateAdded DEFAULT SYSDATETIME(),
                        CONSTRAINT UQ_WishlistBreedItems_Wishlist_Breed_Category
                            UNIQUE (WishlistID, BreedID, CategoryID)
                    );
                END;";

            using SqlCommand command = new SqlCommand(query, connection, transaction);
            command.ExecuteNonQuery();
        }
    }
}
