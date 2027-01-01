using E_Commerce.OrderService.DTO;
using E_Commerce.OrderService.IService;
using E_Commerce.OrderService.Models;

namespace E_Commerce.OrderService.BAL
{
    public class OrderOperation(E_CommereDBContext e_CommereDB) : IOrder
    {
        public async Task<ConfirmOrderResponseDto> ConfirmOrder(ConfirmOrderRequestDto confirmOrderRequest)
        {
            try
            {
                var order = e_CommereDB.Orders.FirstOrDefault(o => o.OrderId == confirmOrderRequest.OrderId && o.UserId == confirmOrderRequest.UserId && o.PaymentReferenceId == confirmOrderRequest.PaymentReferenceId);
                if (order == null)
                {
                    throw new Exception("Order not found");
                }

                //Add logic to validate the OTP Token against the UserId and PaymentReferenceId and check the validity of the OTP Token and is been genrated max 2 mins before

                order.OrderStatus = "1002"; //OrderStatus 1002 means Order is confirmed successfully
                order.ModifiedDateTimeStamp = DateTime.Now;
                e_CommereDB.Orders.Update(order);
                await e_CommereDB.SaveChangesAsync();
                return new ConfirmOrderResponseDto
                {
                    OrderId = order.OrderId,
                    errorMessage = "Order confirmed successfully",
                    OrderStatus = order.OrderStatus
                };
            }
            catch
            {
                throw new Exception("Error while confirming the order");
            }
        }

        public async Task<CreateOrderResponseDto> CreateOrder(CreateOrderRequestDto orderRequest)
        {
            try
            {
                //Validation for OrderRequestDto

                //Validate OTP Token against the UserId and PaymentReferenceId and check the validity of the OTP Token and is been genrated max 2 mins before
                //If OTP is valid then proceed to create the order and save the order details in the database
                var order = new Order
                {
                    UserId = orderRequest.UserId,
                    RequestType = orderRequest.RequestType,
                    TotalAmount = orderRequest.TotalAmount,
                    OrderStatus = "1001",                       //OrderStatus 1001 means Order is placed successfully 
                    DeliveryAddress = orderRequest.DeliveryAddress,
                    PaymentMethod = orderRequest.PaymentMethod,
                    PaymentStatus = "2001",                                   //PaymentStatus 2001 means Payment is Successfull and Order is placed successfully
                    PaymentReferenceId = orderRequest.PaymentReferenceId,
                    OtpVerificationToken = orderRequest.OtpVerificationToken,
                    ExpectedDeliveryDate = DateTime.Now.AddDays(7),
                    OrderDate = DateTime.Now,
                    OrderDetails = orderRequest.OrderDetails.Select(od => new OrderDetails
                    {
                        ProductId = od.ProductId,
                        Quantity = od.Quantity,
                        Price = od.Price,
                        Discount = od.Discount,
                        OrderStatus = "1001",
                        ProductStatus = "3001", //ProductStatus 3001 means Product is in Stock and available for delivery
                        ProductName = od.ProductName,
                        ProductDescription = od.ProductDescription,
                        WareHouseId = od.WareHouseId
                    }).ToList()
                };
                e_CommereDB.Orders.Add(order);
                await e_CommereDB.SaveChangesAsync();
                return new CreateOrderResponseDto
                {
                    OrderId = order.OrderId,
                    UserId = order.UserId,
                    RequestType = order.RequestType,
                    TotalAmount = order.TotalAmount,
                    OrderStatus = order.OrderStatus,
                    DeliveryAddress = order.DeliveryAddress,
                    PaymentMethod = order.PaymentMethod,
                    PaymentStatus = order.PaymentStatus,
                    PaymentReferenceId = order.PaymentReferenceId,
                    OtpVerificationToken = order.OtpVerificationToken,
                    ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                    OrderDate = order.OrderDate,
                    OrderDetails = order.OrderDetails.Select(od => new OrderDetailsDto
                    {
                        ProductId = od.ProductId,
                        Quantity = od.Quantity,
                        Price = od.Price,
                        Discount = od.Discount,
                        OrderStatus = od.OrderStatus,
                        ProductStatus = od.ProductStatus,
                        ProductName = od.ProductName,
                        ProductDescription = od.ProductDescription
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
