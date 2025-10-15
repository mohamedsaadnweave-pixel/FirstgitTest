using Microsoft.EntityFrameworkCore;
using TestCategory.Data.Models;

namespace TestCategory.Data
{
    public class AppDbcontext :DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        { 
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryType> CategoriesType { get; set; }
    }
}
