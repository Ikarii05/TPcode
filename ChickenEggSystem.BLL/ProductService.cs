
using System.Data;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.BLL
{
    public class ProductService
    {
        private readonly ProductRepository productRepository =
            new ProductRepository();

        public int SetDressedChickenAvailableStockToTwenty()
        {
            return productRepository.SetDressedChickenAvailableStockToTwenty();
        }

        // Get all active dashboard groups
        public DataTable GetProductGroups()
        {
            return productRepository.GetProductGroups();
        }

        // Get categories belonging to a selected group
        public DataTable GetCategoriesByGroup(int productGroupID)
        {
            if (productGroupID <= 0)
            {
                return new DataTable();
            }

            return productRepository.GetCategoriesByGroup(
                productGroupID);
        }

        public DataTable GetBreedsByProductCategory(
            int productGroupID,
            int categoryID)
        {
            if (productGroupID <= 0 || categoryID <= 0)
            {
                return new DataTable();
            }

            return productRepository.GetBreedsByProductCategory(
                productGroupID,
                categoryID);
        }

        // Get products belonging to a selected group
        public DataTable GetProductsByGroup(int productGroupID)
        {
            if (productGroupID <= 0)
            {
                return new DataTable();
            }

            return productRepository.GetProductsByGroup(
                productGroupID);
        }

        public DataTable GetProductsByCategory(
            int productGroupID,
            int categoryID)
        {
            if (productGroupID <= 0 || categoryID <= 0)
            {
                return new DataTable();
            }

            return productRepository.GetProductsByCategory(
                productGroupID,
                categoryID);
        }

        public DataTable GetProductStockCategories() => productRepository.GetProductStockCategories();

        public DataTable GetProductStockItems(int? categoryID = null) =>
            productRepository.GetProductStockItems(categoryID);

        public DataTable GetProductUnits() => productRepository.GetProductUnits();

        public void AddProductStock(long productID, decimal quantity) =>
            productRepository.AddProductStock(productID, quantity);

        public bool UpdateProductPrice(long productID, decimal price) =>
            productRepository.UpdateProductPrice(productID, price);

        public bool UpdateProductDetails(
            long productID,
            int categoryID,
            string productCode,
            string productName,
            string description,
            int unitID) =>
            productRepository.UpdateProductDetails(
                productID, categoryID, productCode, productName, description, unitID);

        public void CreateProduct(
            int categoryID,
            string productCode,
            string productName,
            string description,
            int unitID,
            decimal price,
            decimal initialStock) =>
            productRepository.CreateProduct(
                categoryID, productCode, productName, description, unitID, price, initialStock);

        public bool ArchiveProduct(long productID) => productRepository.ArchiveProduct(productID);
    }
}
