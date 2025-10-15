using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Data
{
    public class SuperHeroAPIContext : DbContext
    {
        public SuperHeroAPIContext (DbContextOptions<SuperHeroAPIContext> options)
            : base(options)
        {
        }

        public DbSet<SuperHeroAPI.Models.SuperH> SuperH { get; set; } = default!;
    }
}
