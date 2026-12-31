using System.ComponentModel.DataAnnotations;

namespace E_Commerce.ProductService.Models
{
    public class WareHouseMaster
    {
        [Key]
        public int WareHouseId { get; set; }
        [MaxLength(50)]
        public string? WareHouseName { get; set; }
        [MaxLength(50)]
        public string? WareHouseAddress { get; set; }
        [MaxLength(20)]
        public string? WareHouseCity { get; set; }
        [MaxLength(20)]
        public string? WareHouseState { get; set; }
        [MaxLength(20)]
        public string? WareHouseCountry { get; set; }
        [MaxLength(10)]
        public string? WareHouseZipCode { get; set; }
    }
}
