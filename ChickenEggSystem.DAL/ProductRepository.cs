
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class ProductRepository
    {
        // 1. Retrieve the four main product groups
        public DataTable GetProductGroups()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        ProductGroupID,
                        GroupCode,
                        GroupName,
                        GroupType
                    FROM dbo.ProductGroups
                    WHERE IsActive = 1
                    ORDER BY ProductGroupID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        // 2. Retrieve categories belonging to a selected group
        public DataTable GetCategoriesByGroup(int productGroupID)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        PC.CategoryID,
                        PC.CategoryName,
                        PC.ProductType
                    FROM dbo.ProductGroupClassifications PGC
                    INNER JOIN dbo.ProductCategories PC
                        ON PGC.CategoryID = PC.CategoryID
                    WHERE PGC.ProductGroupID = @ProductGroupID
                      AND PC.IsActive = 1
                    ORDER BY PC.CategoryName;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProductGroupID", productGroupID);

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }

        public DataTable GetBreedsByProductCategory(
            int productGroupID,
            int categoryID)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT DISTINCT
                        B.BreedID,
                        B.BreedName,
                        BT.BreedTypeName,
                        B.PrimaryPurpose,
                        B.OriginCountry,
                        B.ClimatePreference AS [Climate Preferences],
                        CASE
                            WHEN PC.CategoryName = 'Chick'
                                THEN 'Day-old, Chick'
                            WHEN PC.CategoryName IN ('Layer', 'Rooster', 'Show Chicken')
                                THEN 'Mature'
                            ELSE NULL
                        END AS [Age Bracket],
                        AgeRange.MinimumAgeDays AS [Minimum Age (Days)],
                        AgeRange.MaximumAgeDays AS [Maximum Age (Days)],
                        B.Description
                    FROM dbo.Breeds AS B
                    LEFT JOIN dbo.BreedTypes AS BT
                        ON B.BreedTypeID = BT.BreedTypeID
                    INNER JOIN dbo.ProductGroupClassifications AS PGC
                        ON PGC.ProductGroupID = @ProductGroupID
                    INNER JOIN dbo.ProductCategories AS PC
                        ON PC.CategoryID = PGC.CategoryID
                       AND PC.CategoryID = @CategoryID
                    OUTER APPLY (
                        SELECT
                            MIN(AB.MinimumAgeDays) AS MinimumAgeDays,
                            MAX(AB.MaximumAgeDays) AS MaximumAgeDays
                        FROM dbo.AgeBrackets AS AB
                        WHERE (PC.CategoryName = 'Chick'
                               AND AB.BracketName IN ('Day-old', 'Chick'))
                           OR (PC.CategoryName IN ('Layer', 'Rooster', 'Show Chicken')
                               AND AB.BracketName = 'Mature')
                    ) AS AgeRange
                    LEFT JOIN dbo.BreedCategoryMap AS BCM
                        ON B.BreedID = BCM.BreedID
                    LEFT JOIN dbo.BreedCategories AS BC
                        ON BCM.BreedCategoryID = BC.BreedCategoryID
                    WHERE B.IsActive = 1
                      AND EXISTS (
                          SELECT 1
                          FROM dbo.ProductCategories AS PC
                          INNER JOIN dbo.ProductGroupClassifications AS PGC
                              ON PC.CategoryID = PGC.CategoryID
                          WHERE PC.CategoryID = @CategoryID
                            AND PGC.ProductGroupID = @ProductGroupID
                            AND (
                                PC.CategoryName IN ('Rooster', 'Chick')
                                OR PC.CategoryName = BC.CategoryName
                                OR PC.CategoryName = BC.CategoryName + ' Chicken'
                                OR (PC.CategoryName IN ('Eggs', 'Hatching Egg')
                                    AND BC.CategoryName = 'Egg')
                            )
                      )
                    ORDER BY B.BreedName;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProductGroupID", productGroupID);
                    command.Parameters.AddWithValue(
                        "@CategoryID", categoryID);

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }

        public int SetDressedChickenAvailableStockToTwenty()
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            const string query = @"
                DECLARE @AffectedProducts TABLE (ProductID INT NOT NULL);

                UPDATE PI
                SET QuantityOnHand = ISNULL(PI.QuantityReserved, 0) + 20
                OUTPUT inserted.ProductID INTO @AffectedProducts(ProductID)
                FROM dbo.ProductInventory AS PI
                INNER JOIN dbo.Products AS P
                    ON PI.ProductID = P.ProductID
                WHERE P.ProductGroupID = 3
                  AND P.IsActive = 1
                  AND P.IsArchived = 0;

                INSERT INTO dbo.ProductInventory
                    (ProductID, QuantityOnHand, QuantityReserved)
                OUTPUT inserted.ProductID INTO @AffectedProducts(ProductID)
                SELECT P.ProductID, 20, 0
                FROM dbo.Products AS P
                WHERE P.ProductGroupID = 3
                  AND P.IsActive = 1
                  AND P.IsArchived = 0
                  AND NOT EXISTS (
                      SELECT 1
                      FROM dbo.ProductInventory AS PI WITH (UPDLOCK, HOLDLOCK)
                      WHERE PI.ProductID = P.ProductID
                  );

                SELECT COUNT(*) FROM @AffectedProducts;";

            using SqlCommand command = new SqlCommand(query, connection, transaction);
            int affectedProducts = Convert.ToInt32(command.ExecuteScalar());
            transaction.Commit();
            return affectedProducts;
        }

        // 3. Retrieve products and their available inventory
        public DataTable GetProductsByGroup(int productGroupID)
        {
            return GetProductsByGroupAndCategory(productGroupID, null);
        }

        public DataTable GetProductsByCategory(
            int productGroupID,
            int categoryID)
        {
            return GetProductsByGroupAndCategory(productGroupID, categoryID);
        }

        private DataTable GetProductsByGroupAndCategory(
            int productGroupID,
            int? categoryID)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        P.ProductID,
                        P.ProductCode,
                        P.ProductName,
                        PC.CategoryName,
                        P.ProductDescription,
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
                        END AS SellingPrice,
                        SU.UnitName AS SalesUnit,
                        IU.UnitName AS InventoryUnit,
                        P.MinimumOrderQuantity,
                        ISNULL(PI.QuantityOnHand, 0)
                            AS QuantityOnHand,
                        ISNULL(PI.QuantityReserved, 0)
                            AS QuantityReserved,
                        ISNULL(PI.QuantityOnHand, 0)
                            - ISNULL(PI.QuantityReserved, 0)
                            AS AvailableStock
                    FROM dbo.Products P
                    INNER JOIN dbo.ProductCategories PC
                        ON P.CategoryID = PC.CategoryID
                    INNER JOIN dbo.ProductUnits SU
                        ON P.SalesUnitID = SU.UnitID
                    INNER JOIN dbo.ProductUnits IU
                        ON P.InventoryUnitID = IU.UnitID
                    LEFT JOIN dbo.ProductInventory PI
                        ON P.ProductID = PI.ProductID
                    WHERE P.ProductGroupID = @ProductGroupID
                      AND (@CategoryID IS NULL OR P.CategoryID = @CategoryID)
                      AND P.IsActive = 1
                      AND P.IsArchived = 0
                    ORDER BY P.ProductName;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProductGroupID", productGroupID);
                    command.Parameters.AddWithValue(
                        "@CategoryID", categoryID.HasValue
                            ? categoryID.Value
                            : DBNull.Value);

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }
    }
}
