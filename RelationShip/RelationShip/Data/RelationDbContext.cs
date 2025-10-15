using Microsoft.EntityFrameworkCore;
using RelationShip.Model;

namespace RelationShip.Data
{
    public class RelationDbContext : DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        //    options.UseSqlServer(options"myCon");
        //{
        //    base.OnConfiguring(optionsBuilder);
        //}
        public RelationDbContext(DbContextOptions<RelationDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        ////{
        //    //base.OnModelCreating(modelBuilder);
        {
            modelBuilder.Entity<Items>()
                .HasKey(i => i.Item_Id);
            modelBuilder.Entity<Invoices>()
               .HasKey(i => i.Invoice_Id);
            modelBuilder.Entity<Invoices>()
                .HasOne(i => i.Items)
                .WithMany(i => i.Invoices)
                .HasForeignKey(i => i.Item_Id);


        //Stock
            modelBuilder.Entity<Stock>()
                .HasKey(i =>i.Stk_Id);
            modelBuilder.Entity<Stock>()
                .HasMany(i => i.Items)
                .WithOne(s => s.Stock)
                .HasForeignKey(i => i.stk_id);

            //Suplier
            modelBuilder.Entity<Suplaier>()
                .HasKey(s =>s.Sup_Id);
            modelBuilder.Entity<Suplaier>()
                .HasMany(i => i.Items)
                .WithOne(s => s.Suplaier)
                .HasForeignKey(s => s.Sup_Id);

            //Client
            modelBuilder.Entity<Client>()
                .HasKey(c => c.Cli_Id);
            modelBuilder.Entity<Client>()
                //.HasKey(i => i.Invoice_Id);
                //modelBuilder.Entity<Invoices>()
                //./*HasOne(c => c.Cli_Id)*/
                .WithMany(i => i.invoices)
                .HasMany(i => i.Invoice_Id);
                





        }

        //}
        public DbSet<Post> Posts { get; set; }

        public DbSet<Car> Cars { get; set; }

        public DbSet<Items> Items { get; set; }
        public DbSet<Invoices> Invoices { get; set; }
        public DbSet<Stock> Stocks { get; set; }

        public DbSet<Suplaier> Suplairs { get; set; }
        public DbSet<Client> Clients { get; set; }
        
    }
}
