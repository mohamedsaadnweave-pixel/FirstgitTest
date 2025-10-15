using Gamer.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }
        public DbSet<GamerName> Gamers { get; set; }
    }
}
