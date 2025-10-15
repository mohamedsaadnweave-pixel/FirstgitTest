using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using TekitSystem.Models;

namespace TekitSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Ticet> Tickets { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // Seed initial data
        //    modelBuilder.Entity<Ticet>().HasData(
        //        new Ticet
        //        { 
        //    Id = 1,

        //    Titel = "Website not loading",
        //    Description = "The homepage returns a 500 error",
        //    Status= TicketStatus.Open,
        //    CreatedBy = "user1@example.com",
        //    Priority =PriorityLevel.High

        //   },
        //        new Ticet
        //        {
        //            Id = 2,
        //            Titel= "Login Issue",
        //            Description = "Users can't login with correct credentials",
        //            Status= TicketStatus.InProgress,
        //            CreatedBy="user2@exampel.com",
        //            AssignedTo="Admin@example.com",
        //            Priority=PriorityLevel.Medium
        //        }
        //    );
    //}

    }
}
