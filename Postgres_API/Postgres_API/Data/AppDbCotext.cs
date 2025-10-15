using Microsoft.EntityFrameworkCore;
using Postgres_API.Models;

namespace Postgres_API.Data
{
    public class AppDbCotext : DbContext
    {
        public AppDbCotext(DbContextOptions<AppDbCotext> options) : base(options)  
        {
        }
        public DbSet<CSharpCornerArticale> Colors { get; set; }
    }
}
