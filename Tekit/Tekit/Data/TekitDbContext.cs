using Microsoft.EntityFrameworkCore;
using Tekit.Models;

namespace Tekit.Data
{
    public class TekitDbContext : DbContext
    {
        public TekitDbContext(DbContextOptions<TekitDbContext> options) : base(options) 
        { 
        }
        public DbSet<Equipment> Equipment { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Equipment>().HasData(new Equipment
            {
                Id = 1,
                Name = "WebSite not loding",
                D
            }
                
                
                
                
                );
        }
        
    }
}
