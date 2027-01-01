using System.ComponentModel.DataAnnotations;

namespace E_Commerce.OrderService.DTO
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        [MaxLength(10)]
        public string? OrderStatus { get; set; }
        [MaxLength(10)]
        public string? ProductStatus { get; set; }
        [MaxLength(50)]
        public string? ProductName { get; set; }
        [MaxLength(1000)]
        public string? ProductDescription { get; set; }
    }
}
