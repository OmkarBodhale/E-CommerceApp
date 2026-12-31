using E_Commerce.ProductService.DTO;
using E_Commerce.ProductService.IService;
using E_Commerce.ProductService.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.ProductService.BAL
{
    public class ProductOperation(E_CommereDBContext e_CommerceDB) : IProducts
    {
        public async Task<IEnumerable<Products>> GetAllProducts()
        {
            try
            {
                var products = await e_CommerceDB.Products.ToListAsync<Products>();
                return products;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Products> GetProductById(int productId)
        {
            try
            {
                var products = await e_CommerceDB.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                return products;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<Products>> GetProductsByCategory(CategoryMasterDto category)
        {
            try
            {
                var products = await e_CommerceDB.Products.Where(p => p.ProductCategoryId == category.CategoryId).ToListAsync();
                return products;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
