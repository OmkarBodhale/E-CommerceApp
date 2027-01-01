namespace E_Commerce.OrderService.DTO
{
    public class ConfirmOrderResponseDto
    {
        public int OrderId { get; set; }
        public string? OrderStatus { get; set; }
        public string? errorMessage { get; set; }
    }
}
