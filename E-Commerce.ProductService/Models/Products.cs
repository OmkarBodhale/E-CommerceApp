using System.ComponentModel.DataAnnotations;

namespace E_Commerce.ProductService.Models
{
    public class Products
    {
        [Key]
        public int ProductId { get; set; }
        [MaxLength(50)]
        public string? ProductName { get; set; }
        public decimal Price { get; set; } = 00.00m;
        [MaxLength(1000)]
        public string? ProductDescription { get; set; }
        [MaxLength(1000)]
        public string? ProductDetails { get; set; }
        public int? ProductCategoryId { get; set; }
        [MaxLength(100)]
        public string? ProductCategory { get; set; }
    }
}
