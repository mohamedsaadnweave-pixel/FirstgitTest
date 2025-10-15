using Invoices.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Invoices.Data
{
    public class TekitDbContext : DbContext
    {
        public TekitDbContext(DbContextOptions<TekitDbContext> options) : base(options) { }

        public DbSet<Equipment> Equipment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure your model here
           
        }
    }
}
