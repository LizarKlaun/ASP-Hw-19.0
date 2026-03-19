using ASP_Hw_19._0.Domain;
using Microsoft.EntityFrameworkCore;

namespace ASP_Hw_19._0.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
    }
}
