using System.ComponentModel.DataAnnotations;

namespace E_Commerce.ProductService.DTO
{
    public class CategoryMasterDto
    {
        public int CategoryId { get; set; }
        [MaxLength(50)]
        public string? CategoryName { get; set; }
    }
}
