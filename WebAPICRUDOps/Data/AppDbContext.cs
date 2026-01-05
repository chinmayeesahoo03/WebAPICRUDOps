using Microsoft.EntityFrameworkCore;
using WebAPICRUDOps.Models;
namespace WebAPICRUDOps.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products => Set<Product>();
    }
}
