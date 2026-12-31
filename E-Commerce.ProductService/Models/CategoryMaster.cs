using System.ComponentModel.DataAnnotations;

namespace E_Commerce.ProductService.Models
{
    public class CategoryMaster
    {
        [Key]
        public int CategoryId { get; set; }
        [MaxLength(50)]
        public string? CategoryName { get; set; }
    }
}
