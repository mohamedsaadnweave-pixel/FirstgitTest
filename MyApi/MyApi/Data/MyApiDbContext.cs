using Microsoft.EntityFrameworkCore;
using MyApi.Models;

namespace MyApi.Data
{
    public class MyApiDbContext : DbContext
    {
        internal readonly object MsItemCards;

        public MyApiDbContext(DbContextOptions<MyApiDbContext> options) : base(options) 
        {
        }
        public DbSet<MsItemCard> Items { get; set; }
    }
}
