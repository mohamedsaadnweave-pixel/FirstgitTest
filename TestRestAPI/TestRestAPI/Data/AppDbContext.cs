using Microsoft.EntityFrameworkCore;
using TestRestAPI.Data.Models;

namespace TestRestAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<Category> Categories { get; set; }
    }
}
