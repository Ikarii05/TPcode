
using System.Data;
using ChickenEggSystem.DAL;

namespace ChickenEggSystem.BLL
{
    public class ProductService
    {
        private readonly ProductRepository productRepository =
            new ProductRepository();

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
    }
}
