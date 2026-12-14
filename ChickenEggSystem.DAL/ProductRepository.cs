
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ChickenEggSystem.DAL
{
    public class ProductRepository
    {
        private const int HerbProductGroupID = 5;
        private static readonly HerbCatalogItem[] HerbCatalog =
        {
            new("Herbal Powders", "Garlic Powder", "100g", 85m),
            new("Herbal Powders", "Turmeric Powder", "100g", 75m),
            new("Herbal Powders", "Ginger Powder", "100g", 85m),
            new("Herbal Powders", "Oregano Powder", "100g", 90m),
            new("Herbal Powders", "Moringa / Malunggay Powder", "100g", 100m),
            new("Herbal Powders", "Neem Leaf Powder", "100g", 95m),
            new("Herbal Powders", "Cinnamon Powder", "100g", 90m),
            new("Herbal Powders", "Guava Leaf Powder", "100g", 85m),
            new("Herbal Powders", "Sambong Powder", "100g", 90m),
            new("Herbal Powders", "Black Seed Powder", "100g", 120m),
            new("Herbal Liquids and Extracts", "Honey / Pulot", "250ml", 150m),
            new("Herbal Liquids and Extracts", "Apple Cider Vinegar", "500ml", 120m),
            new("Herbal Liquids and Extracts", "Oregano Extract", "100ml", 150m),
            new("Herbal Liquids and Extracts", "Garlic Extract", "100ml", 130m),
            new("Herbal Liquids and Extracts", "Turmeric-Ginger Extract", "100ml", 150m),
            new("Herbal Liquids and Extracts", "Malunggay Extract", "100ml", 140m),
            new("Herbal Liquids and Extracts", "Aloe Vera Extract", "100ml", 130m),
            new("Herbal Liquids and Extracts", "Propolis Extract", "20ml", 180m),
            new("Herbal Liquids and Extracts", "Peppermint Extract", "30ml", 150m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Poultry Tonic", "100ml", 180m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Immunity Supplement", "100g", 150m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Gut Health Supplement", "100g", 160m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Respiratory Support", "60ml", 180m),
            new("Poultry Herbal Supplements and Tonics", "Polyherbal Feed Supplement", "250g", 220m),
            new("Poultry Herbal Supplements and Tonics", "Natural Electrolyte Supplement", "100g", 100m),
            new("Poultry Herbal Supplements and Tonics", "Poultry Vitamin Supplement", "100g", 130m),
            new("Poultry Herbal Supplements and Tonics", "Liver Tonic for Chickens", "100ml", 180m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Feed Booster", "250g", 200m),
            new("Poultry Herbal Supplements and Tonics", "Herbal Stress Support", "100ml", 160m)
        };

        private static readonly Dictionary<string, (decimal Chick, decimal Layer, decimal Rooster, decimal ShowChicken)> LiveChickenPrices = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Ancona"] = (375m, 1800m, 1500m, 3500m),
            ["Appenzeller Spitzhauben"] = (1100m, 3000m, 2800m, 6000m),
            ["Araucana"] = (850m, 3000m, 2800m, 6000m),
            ["Aseel"] = (650m, 2000m, 3000m, 7000m),
            ["Australorp"] = (190m, 1300m, 1100m, 2800m),
            ["Barnevelder"] = (650m, 2500m, 2200m, 5000m),
            ["Bielefelder"] = (750m, 3000m, 2500m, 5500m),
            ["Brahma"] = (750m, 3000m, 3500m, 7000m),
            ["Buckeye"] = (500m, 2000m, 1800m, 4000m),
            ["Catalana"] = (650m, 2500m, 2200m, 5000m),
            ["Chantecler"] = (650m, 2500m, 2200m, 5000m),
            ["Cochin"] = (500m, 2500m, 2500m, 5000m),
            ["Cornish"] = (250m, 1500m, 1500m, 3000m),
            ["Cream Legbar"] = (750m, 2800m, 2500m, 5500m),
            ["Croad Langshan"] = (650m, 2500m, 2200m, 5000m),
            ["Delaware"] = (300m, 1500m, 1300m, 3000m),
            ["Dominique"] = (375m, 1800m, 1500m, 3500m),
            ["Dorking"] = (600m, 2500m, 2200m, 5000m),
            ["Easter Egger"] = (375m, 1800m, 1500m, 3500m),
            ["Faverolles"] = (600m, 2500m, 2200m, 5000m),
            ["German Langshan"] = (750m, 2800m, 2500m, 5500m),
            ["Hamburg"] = (500m, 2000m, 1800m, 4000m),
            ["Icelandic Chicken"] = (1100m, 3500m, 3000m, 7000m),
            ["Japanese Bantam"] = (500m, 1800m, 1800m, 4000m),
            ["Jersey Giant"] = (450m, 2500m, 2500m, 5000m),
            ["Leghorn"] = (115m, 1000m, 900m, 2000m),
            ["Malay"] = (700m, 2500m, 3000m, 6000m),
            ["Marans"] = (650m, 2500m, 2200m, 5000m),
            ["Minorca"] = (450m, 2000m, 1800m, 4000m),
            ["Modern Game"] = (650m, 2000m, 2500m, 5000m),
            ["Naked Neck"] = (250m, 1500m, 1300m, 3000m),
            ["New Hampshire Red"] = (225m, 1300m, 1100m, 2800m),
            ["Norwegian Jaerhon"] = (1100m, 3000m, 2800m, 6000m),
            ["Old English Game"] = (425m, 1800m, 2000m, 4500m),
            ["Olive Egger"] = (500m, 2000m, 1800m, 4000m),
            ["Orpington"] = (450m, 2500m, 2200m, 5000m),
            ["Pekin Bantam"] = (650m, 2000m, 2000m, 4500m),
            ["Penedesenca"] = (750m, 2800m, 2500m, 5500m),
            ["Plymouth Rock"] = (170m, 1300m, 1100m, 2800m),
            ["Polish"] = (650m, 2500m, 2200m, 5000m),
            ["Rhode Island Red"] = (165m, 1200m, 1000m, 2500m),
            ["Sebright"] = (850m, 2500m, 2500m, 5500m),
            ["Serama"] = (1000m, 2500m, 2500m, 6000m),
            ["Shamo"] = (625m, 2000m, 3000m, 7000m),
            ["Silkie"] = (550m, 2000m, 2000m, 4500m),
            ["Sussex"] = (225m, 1500m, 1300m, 3000m),
            ["Swedish Flower Hen"] = (1100m, 3500m, 3000m, 7000m),
            ["Welsummer"] = (525m, 2200m, 2000m, 4500m),
            ["Wyandotte"] = (2750m, 3500m, 3000m, 6000m)
        };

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
            if (productGroupID == HerbProductGroupID)
                EnsureHerbCatalog();

            DataTable table = new DataTable();

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        PC.CategoryID,
                        CASE
                            WHEN PC.CategoryName = 'Giblets & Other Parts' THEN 'Other Parts'
                            ELSE REPLACE(PC.CategoryName, '_', ' ')
                        END AS CategoryName,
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

        private static void EnsureHerbCatalog()
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable);

            try
            {
                int powderCategoryID = EnsureHerbCategory(connection, transaction, "Herbal Powders");
                int liquidCategoryID = EnsureHerbCategory(connection, transaction, "Herbal Liquids and Extracts");
                int supplementCategoryID = EnsureHerbCategory(connection, transaction, "Poultry Herbal Supplements and Tonics");
                int packUnitID = GetUnitID(connection, transaction, "Pack");
                int bottleUnitID = GetUnitID(connection, transaction, "Bottle");

                using (SqlCommand deactivateLegacyCategory = new SqlCommand(
                    @"UPDATE dbo.ProductCategories
                      SET IsActive = 0
                      WHERE CategoryName = 'Herbs and Poultry Care'
                        AND CategoryID NOT IN (@PowderCategoryID, @LiquidCategoryID, @SupplementCategoryID);",
                    connection,
                    transaction))
                {
                    deactivateLegacyCategory.Parameters.AddWithValue("@PowderCategoryID", powderCategoryID);
                    deactivateLegacyCategory.Parameters.AddWithValue("@LiquidCategoryID", liquidCategoryID);
                    deactivateLegacyCategory.Parameters.AddWithValue("@SupplementCategoryID", supplementCategoryID);
                    deactivateLegacyCategory.ExecuteNonQuery();
                }

                foreach (HerbCatalogItem item in HerbCatalog)
                {
                    int categoryID = item.CategoryName switch
                    {
                        "Herbal Powders" => powderCategoryID,
                        "Herbal Liquids and Extracts" => liquidCategoryID,
                        _ => supplementCategoryID
                    };
                    int unitID = item.Size.EndsWith("ml", StringComparison.OrdinalIgnoreCase)
                        ? bottleUnitID
                        : packUnitID;
                    string productCode = "HERB-" + CreateProductCode(item.ProductName);

                    using SqlCommand productCommand = new SqlCommand(
                        @"DECLARE @ProductID BIGINT;

                          SELECT TOP (1) @ProductID = ProductID
                          FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                          WHERE ProductGroupID = @ProductGroupID
                            AND ProductName = @ProductName
                          ORDER BY ProductID;

                          IF @ProductID IS NULL
                          BEGIN
                              INSERT INTO dbo.Products
                                  (ProductCode, ProductGroupID, CategoryID, ProductName,
                                   ProductDescription, InventoryUnitID, SalesUnitID,
                                   SellingPrice, MinimumOrderQuantity, IsActive, IsPublished, IsArchived)
                              VALUES
                                  (@ProductCode, @ProductGroupID, @CategoryID, @ProductName,
                                   @Description, @UnitID, @UnitID, @SellingPrice, 1, 1, 1, 0);
                              SET @ProductID = CONVERT(BIGINT, SCOPE_IDENTITY());
                          END
                          ELSE
                          BEGIN
                              UPDATE dbo.Products
                              SET ProductCode = @ProductCode,
                                  CategoryID = @CategoryID,
                                  ProductDescription = @Description,
                                  InventoryUnitID = @UnitID,
                                  SalesUnitID = @UnitID,
                                  SellingPrice = @SellingPrice,
                                  IsActive = 1,
                                  IsPublished = 1,
                                  IsArchived = 0
                              WHERE ProductID = @ProductID;
                          END;

                          IF NOT EXISTS (
                              SELECT 1 FROM dbo.ProductInventory WITH (UPDLOCK, HOLDLOCK)
                              WHERE ProductID = @ProductID
                          )
                          BEGIN
                              INSERT INTO dbo.ProductInventory (ProductID, QuantityOnHand, QuantityReserved)
                              VALUES (@ProductID, 0, 0);
                          END;",
                        connection,
                        transaction);
                    productCommand.Parameters.AddWithValue("@ProductGroupID", HerbProductGroupID);
                    productCommand.Parameters.AddWithValue("@ProductCode", productCode);
                    productCommand.Parameters.AddWithValue("@CategoryID", categoryID);
                    productCommand.Parameters.AddWithValue("@ProductName", item.ProductName);
                    productCommand.Parameters.AddWithValue("@Description", item.Size);
                    productCommand.Parameters.AddWithValue("@UnitID", unitID);
                    productCommand.Parameters.AddWithValue("@SellingPrice", item.SellingPrice);
                    productCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static int EnsureHerbCategory(
            SqlConnection connection,
            SqlTransaction transaction,
            string categoryName)
        {
            using SqlCommand command = new SqlCommand(
                @"DECLARE @CategoryID INT;
                  SELECT @CategoryID = CategoryID
                  FROM dbo.ProductCategories WITH (UPDLOCK, HOLDLOCK)
                  WHERE CategoryName = @CategoryName;

                  IF @CategoryID IS NULL
                  BEGIN
                      INSERT INTO dbo.ProductCategories (CategoryName, ProductType, Description, IsActive)
                      VALUES (@CategoryName, 'Other', @Description, 1);
                      SET @CategoryID = CONVERT(INT, SCOPE_IDENTITY());
                  END
                  ELSE
                  BEGIN
                      UPDATE dbo.ProductCategories SET IsActive = 1 WHERE CategoryID = @CategoryID;
                  END;

                  IF NOT EXISTS (
                      SELECT 1 FROM dbo.ProductGroupClassifications WITH (UPDLOCK, HOLDLOCK)
                      WHERE ProductGroupID = @ProductGroupID AND CategoryID = @CategoryID
                  )
                  BEGIN
                      INSERT INTO dbo.ProductGroupClassifications (ProductGroupID, CategoryID)
                      VALUES (@ProductGroupID, @CategoryID);
                  END;
                  SELECT @CategoryID;",
                connection,
                transaction);
            command.Parameters.AddWithValue("@CategoryName", categoryName);
            command.Parameters.AddWithValue("@Description", categoryName + " category");
            command.Parameters.AddWithValue("@ProductGroupID", HerbProductGroupID);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static int GetUnitID(SqlConnection connection, SqlTransaction transaction, string unitName)
        {
            using SqlCommand command = new SqlCommand(
                "SELECT UnitID FROM dbo.ProductUnits WHERE UnitName = @UnitName;",
                connection,
                transaction);
            command.Parameters.AddWithValue("@UnitName", unitName);
            object? result = command.ExecuteScalar();
            if (result == null || result == DBNull.Value)
                throw new InvalidOperationException("The required product unit '" + unitName + "' is missing.");
            return Convert.ToInt32(result);
        }

        private static string CreateProductCode(string productName)
        {
            string normalized = new string(productName
                .ToUpperInvariant()
                .Where(char.IsLetterOrDigit)
                .ToArray());
            return normalized.Length <= 35 ? normalized : normalized[..35];
        }

        private sealed record HerbCatalogItem(
            string CategoryName,
            string ProductName,
            string Size,
            decimal SellingPrice);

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
                        PC.CategoryName AS ProductCategory,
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
                                (PC.CategoryName IN ('Rooster', 'Chick')
                                 AND BC.CategoryName IS NOT NULL)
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

            table.Columns.Add("SellingPrice", typeof(decimal));
            for (int rowIndex = table.Rows.Count - 1; rowIndex >= 0; rowIndex--)
            {
                DataRow row = table.Rows[rowIndex];
                string breedName = Convert.ToString(row["BreedName"]) ?? string.Empty;
                string categoryName = Convert.ToString(row["ProductCategory"]) ?? string.Empty;
                if (!LiveChickenPrices.TryGetValue(breedName, out var prices))
                {
                    table.Rows.RemoveAt(rowIndex);
                    continue;
                }

                decimal? price = categoryName switch
                {
                    "Chick" => prices.Chick,
                    "Layer" => prices.Layer,
                    "Rooster" => prices.Rooster,
                    "Show Chicken" => prices.ShowChicken,
                    _ => null
                };
                if (!price.HasValue)
                {
                    table.Rows.RemoveAt(rowIndex);
                    continue;
                }

                row["SellingPrice"] = price.Value;
            }

            if (productGroupID == 2)
                EnsureLiveChickenProducts(table, categoryID);

            return table;
        }

        private static void EnsureLiveChickenProducts(DataTable breeds, int categoryID)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable);

            breeds.Columns.Add("ProductID", typeof(long));
            breeds.Columns.Add("ProductName", typeof(string));

            try
            {
                foreach (DataRow breed in breeds.Rows)
                {
                    int breedID = Convert.ToInt32(breed["BreedID"]);
                    string breedName = Convert.ToString(breed["BreedName"]) ?? string.Empty;
                    string categoryName = Convert.ToString(breed["ProductCategory"]) ?? string.Empty;
                    string productName = breedName + " - " + categoryName;
                    string productCode = $"LIVE-{breedID}-{categoryID}";
                    decimal sellingPrice = Convert.ToDecimal(breed["SellingPrice"]);

                    using SqlCommand command = new SqlCommand(
                        @"DECLARE @ProductID BIGINT;

                          SELECT @ProductID = ProductID
                          FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                          WHERE ProductCode = @ProductCode;

                          IF @ProductID IS NULL
                          BEGIN
                              INSERT INTO dbo.Products
                                  (ProductCode, ProductGroupID, CategoryID, ProductName,
                                   ProductDescription, InventoryUnitID, SalesUnitID,
                                   SellingPrice, MinimumOrderQuantity, IsActive, IsPublished, IsArchived)
                              VALUES
                                  (@ProductCode, 2, @CategoryID, @ProductName,
                                   @ProductDescription, 1, 1, @SellingPrice, 1, 1, 1, 0);
                              SET @ProductID = CONVERT(BIGINT, SCOPE_IDENTITY());
                          END
                          ELSE
                          BEGIN
                              UPDATE dbo.Products
                              SET ProductName = @ProductName,
                                  ProductDescription = @ProductDescription,
                                  SellingPrice = @SellingPrice
                              WHERE ProductID = @ProductID;
                          END;

                          IF NOT EXISTS (
                              SELECT 1 FROM dbo.ProductInventory WITH (UPDLOCK, HOLDLOCK)
                              WHERE ProductID = @ProductID
                          )
                          BEGIN
                              INSERT INTO dbo.ProductInventory
                                  (ProductID, QuantityOnHand, QuantityReserved)
                              VALUES (@ProductID, 20, 0);
                          END;

                          SELECT @ProductID;",
                        connection,
                        transaction);
                    command.Parameters.AddWithValue("@ProductCode", productCode);
                    command.Parameters.AddWithValue("@CategoryID", categoryID);
                    command.Parameters.AddWithValue("@ProductName", productName);
                    command.Parameters.AddWithValue("@ProductDescription", categoryName + " live chicken - " + breedName);
                    command.Parameters.AddWithValue("@SellingPrice", sellingPrice);
                    long productID = Convert.ToInt64(command.ExecuteScalar());
                    breed["ProductID"] = productID;
                    breed["ProductName"] = productName;
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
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

        public DataTable GetProductStockCategories()
        {
            const string query = @"
                SELECT PC.CategoryID, PC.CategoryName
                FROM dbo.ProductCategories AS PC
                INNER JOIN dbo.ProductGroupClassifications AS PGC
                    ON PGC.CategoryID = PC.CategoryID
                INNER JOIN dbo.ProductGroups AS PG
                    ON PG.ProductGroupID = PGC.ProductGroupID
                WHERE PC.IsActive = 1 AND PG.IsActive = 1
                GROUP BY PC.CategoryID, PC.CategoryName
                ORDER BY
                    MIN(CASE PGC.ProductGroupID
                        WHEN 2 THEN 1
                        WHEN 3 THEN 2
                        WHEN 4 THEN 3
                        WHEN 5 THEN 4
                        ELSE 5
                    END),
                    PC.CategoryName;";
            return ExecuteTable(query);
        }

        public DataTable GetProductStockItems(int? categoryID = null)
        {
            const string query = @"
                SELECT
                    P.ProductID,
                    P.ProductCode,
                    P.ProductName,
                    PG.GroupName,
                    PC.CategoryName,
                    P.ProductDescription,
                    SU.UnitName AS SalesUnit,
                    P.SellingPrice,
                    ISNULL(PI.QuantityOnHand, 0) AS QuantityOnHand,
                    ISNULL(PI.QuantityReserved, 0) AS QuantityReserved,
                    ISNULL(PI.QuantityOnHand, 0) - ISNULL(PI.QuantityReserved, 0) AS AvailableStock
                FROM dbo.Products AS P
                INNER JOIN dbo.ProductGroups AS PG ON PG.ProductGroupID = P.ProductGroupID
                INNER JOIN dbo.ProductCategories AS PC ON PC.CategoryID = P.CategoryID
                INNER JOIN dbo.ProductUnits AS SU ON SU.UnitID = P.SalesUnitID
                LEFT JOIN dbo.ProductInventory AS PI ON PI.ProductID = P.ProductID
                WHERE P.IsActive = 1 AND P.IsArchived = 0
                  AND (@CategoryID IS NULL OR P.CategoryID = @CategoryID)
                ORDER BY PG.GroupName, PC.CategoryName, P.ProductName;";

            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CategoryID", categoryID.HasValue
                ? categoryID.Value
                : DBNull.Value);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable products = new DataTable();
            adapter.Fill(products);
            return products;
        }

        public DataTable GetProductUnits()
        {
            return ExecuteTable("SELECT UnitID, UnitName FROM dbo.ProductUnits ORDER BY UnitName;");
        }

        public void AddProductStock(long productID, decimal quantity)
        {
            if (productID <= 0)
                throw new ArgumentOutOfRangeException(nameof(productID));
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Stock quantity must be greater than zero.");

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                using SqlCommand command = new SqlCommand(
                    @"IF NOT EXISTS (
                          SELECT 1 FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                          WHERE ProductID = @ProductID AND IsActive = 1 AND IsArchived = 0
                      )
                          THROW 50001, 'The selected product is no longer active.', 1;

                      IF EXISTS (
                          SELECT 1 FROM dbo.ProductInventory WITH (UPDLOCK, HOLDLOCK)
                          WHERE ProductID = @ProductID
                      )
                          UPDATE dbo.ProductInventory
                          SET QuantityOnHand = ISNULL(QuantityOnHand, 0) + @Quantity
                          WHERE ProductID = @ProductID;
                      ELSE
                          INSERT INTO dbo.ProductInventory (ProductID, QuantityOnHand, QuantityReserved)
                          VALUES (@ProductID, @Quantity, 0);",
                    connection,
                    transaction);
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool UpdateProductPrice(long productID, decimal price)
        {
            if (productID <= 0)
                throw new ArgumentOutOfRangeException(nameof(productID));
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlCommand command = new SqlCommand(
                @"UPDATE dbo.Products SET SellingPrice = @Price
                  WHERE ProductID = @ProductID AND IsActive = 1 AND IsArchived = 0;",
                connection);
            command.Parameters.AddWithValue("@ProductID", productID);
            command.Parameters.AddWithValue("@Price", price);
            return command.ExecuteNonQuery() == 1;
        }

        public bool UpdateProductDetails(
            long productID,
            int categoryID,
            string productCode,
            string productName,
            string description,
            int unitID)
        {
            if (productID <= 0)
                throw new ArgumentOutOfRangeException(nameof(productID));
            if (categoryID <= 0 || unitID <= 0)
                throw new ArgumentOutOfRangeException(nameof(categoryID), "Select a valid category and unit.");
            if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product code and name are required.");

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                using SqlCommand command = new SqlCommand(
                    @"DECLARE @ProductGroupID INT;
                      SELECT TOP (1) @ProductGroupID = PGC.ProductGroupID
                      FROM dbo.ProductGroupClassifications AS PGC
                      INNER JOIN dbo.ProductGroups AS PG ON PG.ProductGroupID = PGC.ProductGroupID
                      INNER JOIN dbo.ProductCategories AS PC ON PC.CategoryID = PGC.CategoryID
                      WHERE PGC.CategoryID = @CategoryID AND PG.IsActive = 1 AND PC.IsActive = 1
                      ORDER BY PGC.ProductGroupID;

                      IF @ProductGroupID IS NULL
                          THROW 50002, 'The selected category is not linked to an active product group.', 1;
                      IF EXISTS (
                          SELECT 1 FROM dbo.Products
                          WHERE ProductCode = @ProductCode AND ProductID <> @ProductID
                      )
                          THROW 50003, 'A product with this code already exists.', 1;

                      UPDATE dbo.Products
                      SET ProductCode = @ProductCode,
                          ProductGroupID = @ProductGroupID,
                          CategoryID = @CategoryID,
                          ProductName = @ProductName,
                          ProductDescription = @Description,
                          InventoryUnitID = @UnitID,
                          SalesUnitID = @UnitID
                      WHERE ProductID = @ProductID AND IsActive = 1 AND IsArchived = 0;",
                    connection,
                    transaction);
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@CategoryID", categoryID);
                command.Parameters.AddWithValue("@ProductCode", productCode.Trim());
                command.Parameters.AddWithValue("@ProductName", productName.Trim());
                command.Parameters.AddWithValue("@Description", description?.Trim() ?? string.Empty);
                command.Parameters.AddWithValue("@UnitID", unitID);
                bool updated = command.ExecuteNonQuery() == 1;
                transaction.Commit();
                return updated;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void CreateProduct(
            int categoryID,
            string productCode,
            string productName,
            string description,
            int unitID,
            decimal price,
            decimal initialStock)
        {
            if (categoryID <= 0 || unitID <= 0)
                throw new ArgumentOutOfRangeException(nameof(categoryID), "Select a valid category and unit.");
            if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product code and name are required.");
            if (price < 0 || initialStock < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Price and initial stock cannot be negative.");

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                using SqlCommand command = new SqlCommand(
                    @"DECLARE @ProductGroupID INT;
                      SELECT TOP (1) @ProductGroupID = PGC.ProductGroupID
                      FROM dbo.ProductGroupClassifications AS PGC
                      INNER JOIN dbo.ProductGroups AS PG ON PG.ProductGroupID = PGC.ProductGroupID
                      INNER JOIN dbo.ProductCategories AS PC ON PC.CategoryID = PGC.CategoryID
                      WHERE PGC.CategoryID = @CategoryID AND PG.IsActive = 1 AND PC.IsActive = 1
                      ORDER BY PGC.ProductGroupID;

                      IF @ProductGroupID IS NULL
                          THROW 50002, 'The selected category is not linked to an active product group.', 1;
                      IF EXISTS (SELECT 1 FROM dbo.Products WHERE ProductCode = @ProductCode)
                          THROW 50003, 'A product with this code already exists.', 1;

                      INSERT INTO dbo.Products
                          (ProductCode, ProductGroupID, CategoryID, ProductName, ProductDescription,
                           InventoryUnitID, SalesUnitID, SellingPrice, MinimumOrderQuantity,
                           IsActive, IsPublished, IsArchived)
                      VALUES
                          (@ProductCode, @ProductGroupID, @CategoryID, @ProductName, @Description,
                           @UnitID, @UnitID, @Price, 1, 1, 1, 0);
                      DECLARE @ProductID BIGINT = CONVERT(BIGINT, SCOPE_IDENTITY());
                      INSERT INTO dbo.ProductInventory (ProductID, QuantityOnHand, QuantityReserved)
                      VALUES (@ProductID, @InitialStock, 0);",
                    connection,
                    transaction);
                command.Parameters.AddWithValue("@CategoryID", categoryID);
                command.Parameters.AddWithValue("@ProductCode", productCode.Trim());
                command.Parameters.AddWithValue("@ProductName", productName.Trim());
                command.Parameters.AddWithValue("@Description", description?.Trim() ?? string.Empty);
                command.Parameters.AddWithValue("@UnitID", unitID);
                command.Parameters.AddWithValue("@Price", price);
                command.Parameters.AddWithValue("@InitialStock", initialStock);
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool ArchiveProduct(long productID)
        {
            if (productID <= 0)
                throw new ArgumentOutOfRangeException(nameof(productID));

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                using SqlCommand command = new SqlCommand(
                    @"DECLARE @Archived INT = 0;

                      UPDATE dbo.Products
                      SET IsActive = 0, IsArchived = 1
                      WHERE ProductID = @ProductID AND IsActive = 1 AND IsArchived = 0;
                      SET @Archived = @@ROWCOUNT;

                      IF @Archived = 1
                      BEGIN
                          UPDATE PI
                          SET QuantityReserved = 0
                          FROM dbo.ProductInventory AS PI
                          WHERE PI.ProductID = @ProductID;
                      END;

                      SELECT @Archived;",
                    connection,
                    transaction);
                command.Parameters.AddWithValue("@ProductID", productID);
                bool archived = Convert.ToInt32(command.ExecuteScalar()) == 1;
                transaction.Commit();
                return archived;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static DataTable ExecuteTable(string query)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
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
