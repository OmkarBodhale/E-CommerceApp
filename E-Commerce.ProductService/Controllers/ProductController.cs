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
    public class ProductController(IProducts productsService) : ControllerBase
    {
        [HttpPost("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await productsService.GetAllProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("GetProductById")]
        public async Task<IActionResult> GetProductById([FromBody] int productId)
        {
            try
            {
                var product = await productsService.GetProductById(productId);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("GetProductsByCategory")]
        public async Task<IActionResult> GetProductsByCategory([FromBody] CategoryMasterDto category)
        {
            try
            {
                var products = await productsService.GetProductsByCategory(category);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
