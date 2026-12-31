using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace E_Commerce.ProductService.Models
{
    public class InventoryDetails
    {
        [Key]
        public int InventoryDetailId { get; set; }

        // Foreign Key to InventoryMaster
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public int WareHouseId { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        // Navigation property
        [ForeignKey(nameof(InventoryId))]
        [JsonIgnore]
        public InventoryMaster? InventoryMaster { get; set; } = null!;
    }
}
