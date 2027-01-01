using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace E_Commerce.OrderService.Models
{
    public class OrderDetails
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }= 00.00M;
        public decimal Discount { get; set; } = 00.00M;
        [MaxLength(10)]
        public string? OrderStatus { get; set; }
        [MaxLength(10)]
        public string? ProductStatus { get; set; }
        [MaxLength(50)]
        public string? ProductName { get; set; }
        [MaxLength(1000)]
        public string? ProductDescription { get; set; }
        // Navigation property
        [ForeignKey(nameof(OrderId))]
        [JsonIgnore]
        public Order? Order { get; set; } = null!;
    }
}
