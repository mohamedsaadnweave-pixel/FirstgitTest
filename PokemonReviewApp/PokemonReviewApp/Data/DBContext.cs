using Microsoft.EntityFrameworkCore;

namespace PokemonReviewApp.Data
{
    public class DBContext : DbContext

    {
       public DBContext(DbContextOptions<DBContext> options) : base(options) { } 
    }
}
