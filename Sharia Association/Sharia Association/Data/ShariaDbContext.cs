using Microsoft.EntityFrameworkCore;

namespace Sharia_Association.Data
{
    public class ShariaDbContext : DbContext
    {
      public ShariaDbContext(DbContextOptions<ShariaDbContext> options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
