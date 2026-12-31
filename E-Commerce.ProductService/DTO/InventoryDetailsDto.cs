namespace E_Commerce.ProductService.DTO
{
    public class InventoryDetailsDto
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public int Quantity { get; set; }
    }
}
