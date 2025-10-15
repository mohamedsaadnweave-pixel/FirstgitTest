using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace test2.Models2;

public partial class GamerContext : DbContext
{
    public GamerContext()
    {
    }

    public GamerContext(DbContextOptions<GamerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Gamer> Gamers { get; set; }

    public virtual DbSet<Type> Types { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Integrated Security=SSPI;Persist Security Info=False;Data Source=DESKTOP-DT20NFH;Trust server certificate=true;database=gamer ");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Gamer>(entity =>
        {
            entity.HasKey(e => e.Gnid);

            entity.Property(e => e.Gnid).HasColumnName("GNId");
            entity.Property(e => e.Gnname).HasColumnName("GNName");
        });

        modelBuilder.Entity<Type>(entity =>
        {
            entity.ToTable("Type");

            entity.Property(e => e.TypeId)
                .ValueGeneratedNever()
                .HasColumnName("Type_Id");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsFixedLength();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
