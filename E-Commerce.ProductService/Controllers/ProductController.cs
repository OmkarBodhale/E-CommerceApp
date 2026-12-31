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
        
    }
}
