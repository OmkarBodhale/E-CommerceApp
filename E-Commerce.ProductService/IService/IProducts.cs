using E_Commerce.ProductService.DTO;
using E_Commerce.ProductService.Models;

namespace E_Commerce.ProductService.IService
{
    public interface IProducts
    {
       public Task<Products> GetProductById(int productId);
        public Task<IEnumerable<Products>> GetAllProducts();
        public Task<IEnumerable<Products>> GetProductsByCategory(CategoryMasterDto category);
    }
}
