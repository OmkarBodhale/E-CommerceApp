using E_Commerce.ProductService.Models;

namespace E_Commerce.ProductService.DTO
{
    public class InventoryMasterDto
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public ICollection<InventoryDetails>? InventoryDetails { get; set; } = new List<InventoryDetails>();
    }
}
