using E_Commerce.ProductService.DTO;
using E_Commerce.ProductService.Models;

namespace E_Commerce.ProductService.IService
{
    public interface IInventoryManagement
    {
        public Task<Products> CreateProduct(ProductsDto product);
        public Task<InventoryMaster> CreateInventory(InventoryMasterDto inventory);
        public Task<CategoryMaster> CreateCategory(CategoryMasterDto category);
    }
}
