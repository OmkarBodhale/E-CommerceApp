using System.ComponentModel.DataAnnotations;

namespace E_Commerce.OrderService.DTO
{
    public class ConfirmOrderRequestDto
    {
        public int OrderId { get; set; }
        public Guid? UserId { get; set; }        
        [MaxLength(50)]
        public String? PaymentMethod { get; set; }
        [MaxLength(100)]
        public string? PaymentStatus { get; set; }
        [MaxLength(100)]
        public string? PaymentReferenceId { get; set; }
        [MaxLength(1000)]
        public string? OtpVerificationToken { get; set; }
    }
}
