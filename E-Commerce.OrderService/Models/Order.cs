using System.ComponentModel.DataAnnotations;

namespace E_Commerce.OrderService.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public Guid? UserId { get; set; }
        [MaxLength(100)]
        public String? RequestType { get; set; }
        public Decimal? TotalAmount { get; set; } = 00.00M;
        [MaxLength(10)]
        public string? OrderStatus { get; set; }
        [MaxLength(1000)]
        public String? DeliveryAddress { get; set; }
        [MaxLength(50)]
        public String? PaymentMethod { get; set; }
        [MaxLength(100)]
        public string? PaymentStatus { get; set; }
        [MaxLength(100)]
        public string? PaymentReferenceId { get; set; }
        [MaxLength(1000)]
        public string? OtpVerificationToken { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? ModifiedDateTimeStamp { get; set; }
        public  IList<OrderDetails>? OrderDetails { get; set; }
    }
}
