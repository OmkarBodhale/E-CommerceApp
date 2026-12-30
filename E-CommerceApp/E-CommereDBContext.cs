using E_CommerceApp.Models;
using Microsoft.EntityFrameworkCore;
namespace E_CommerceApp
{
    public class E_CommereDBContext(DbContextOptions<E_CommereDBContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}
