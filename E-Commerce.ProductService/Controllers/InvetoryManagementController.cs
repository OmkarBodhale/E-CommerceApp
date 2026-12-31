using E_Commerce.ProductService.DTO;
using E_Commerce.ProductService.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvetoryManagementController(IInventoryManagement inventoryService) : ControllerBase
    {
        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductsDto product)
        {
            try
            {
                var createdProduct = await inventoryService .CreateProduct(product);
                if (createdProduct == null)
                {
                    return BadRequest("Product creation failed.");
                }
                else
                {
                    return Ok(createdProduct);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("CreateInventory")]
        public async Task<IActionResult> CreateInventory([FromBody] InventoryMasterDto inventory)
        {
            try
            {
                var createdInventory = await inventoryService.CreateInventory(inventory);
                if (createdInventory == null)
                {
                    return BadRequest("Inventory creation failed.");
                }
                else
                {
                    return Ok(createdInventory);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryMasterDto category)
        {
            try
            {
                var createdCategory = await inventoryService.CreateCategory(category);
                if (createdCategory == null)
                {
                    return BadRequest("Category creation failed.");
                }
                else
                {
                    return Ok(createdCategory);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
