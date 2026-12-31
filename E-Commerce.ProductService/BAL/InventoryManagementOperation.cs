using E_Commerce.ProductService.DTO;
using E_Commerce.ProductService.IService;
using E_Commerce.ProductService.Models;

namespace E_Commerce.ProductService.BAL
{
    public class InventoryManagementOperation(E_CommereDBContext e_CommereDB):IInventoryManagement
    {
        public async Task<CategoryMaster> CreateCategory(CategoryMasterDto category)
        {
            try
            {
                //Check if the Category already exists in the database
                var existingCategory = e_CommereDB.CategoryMaster.FirstOrDefault(c => c.CategoryName == category.CategoryName);
                if (existingCategory != null)
                {
                    throw new Exception("Category already exists.");
                }
                else
                {
                    var newCategory = new CategoryMaster
                    {
                        CategoryName = category.CategoryName,
                        CategoryId = category.CategoryId
                    };
                    e_CommereDB.CategoryMaster.Add(newCategory);
                    await e_CommereDB.SaveChangesAsync();
                    return newCategory;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<InventoryMaster> CreateInventory(InventoryMasterDto inventory)
        {
            try
            {
                //Check if the Inventory already exists in the database
                var existingInventory = e_CommereDB.InventoryMaster.FirstOrDefault(i => i.ProductId == inventory.ProductId && i.WareHouseId == inventory.WareHouseId);
                if (existingInventory != null)
                {
                    throw new Exception("Inventory already exists.");
                }
                else
                {
                    var newInventory = new InventoryMaster
                    {
                        InventoryId = inventory.InventoryId,
                        ProductId = inventory.ProductId,
                        WareHouseId = inventory.WareHouseId,
                        InventoryDetails = inventory.InventoryDetails
                    };
                    e_CommereDB.InventoryMaster.Add(newInventory);
                    await e_CommereDB.SaveChangesAsync();
                    return newInventory;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<Products> CreateProduct(ProductsDto product)
        {
            try
            {
                //Check if the product already exists in the database
                var existingProduct = e_CommereDB.Products.FirstOrDefault(p => p.ProductName == product.ProductName);
                if (existingProduct != null)
                {
                    throw new Exception("Product already exists.");
                }
                else
                {
                    var newProduct = new Products
                    {
                        ProductName = product.ProductName,
                        ProductDescription = product.ProductDescription,
                        Price = product.Price,
                        ProductDetails = product.ProductDetails,
                        ProductCategory = product.ProductCategory,
                        ProductCategoryId = product.ProductCategoryId
                    };
                    e_CommereDB.Products.Add(newProduct);
                    await e_CommereDB.SaveChangesAsync();
                    return newProduct;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
        }
    }
}
