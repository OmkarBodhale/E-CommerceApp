using E_Commerce.OrderService.DTO;

namespace E_Commerce.OrderService.IService
{
    public interface IOrder
    {
        public Task<CreateOrderResponseDto> CreateOrder(CreateOrderRequestDto orderRequest);
        public Task<ConfirmOrderResponseDto> ConfirmOrder(ConfirmOrderRequestDto confirmOrderRequest);
    }
}
