using E_Commerce.OrderService.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.OrderService
{
    public class E_CommereDBContext(DbContextOptions<E_CommereDBContext> options) : DbContext(options)
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
    }
}
