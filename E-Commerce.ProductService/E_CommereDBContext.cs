using E_Commerce.ProductService.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.ProductService
{
    public class E_CommereDBContext(DbContextOptions<E_CommereDBContext> options) : DbContext(options)
    {
        public DbSet<Products> Products { get; set; }
        public DbSet<WareHouseMaster> WareHouseMasters { get; set; }
        public DbSet<InventoryDetails> InventoryDetails { get; set; }
        public DbSet<InventoryMaster> InventoryMaster { get; set; }
        public DbSet<WareHouseMaster> WareHouseMaster { get; set; }
        public DbSet<CategoryMaster> CategoryMaster { get; set; }
    }
}
