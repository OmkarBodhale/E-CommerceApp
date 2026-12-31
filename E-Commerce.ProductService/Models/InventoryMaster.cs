using System.ComponentModel.DataAnnotations;

namespace E_Commerce.ProductService.Models
{
    public class InventoryMaster
    {
        [Key]
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        // Navigation property (One-to-Many)
        public ICollection<InventoryDetails> InventoryDetails { get; set; } = new List<InventoryDetails>();
    }
}
