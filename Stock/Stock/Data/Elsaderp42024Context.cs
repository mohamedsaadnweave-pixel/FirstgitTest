using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Stock.Models;

namespace Stock.Data;

public partial class Elsaderp42024Context : DbContext
{
    public Elsaderp42024Context()
    {
    }

    public Elsaderp42024Context(DbContextOptions<Elsaderp42024Context> options)
        : base(options)
    {
    }

    public virtual DbSet<MsCustomerCategory> MsCustomerCategory { get; set; }

    public virtual DbSet<MsItemCard> MsItemCard { get; set; }

    public virtual DbSet<MsItemCategory> MsItemCategory { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("myCon");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_CI_AS");

        modelBuilder.Entity<MsCustomerCategory>(entity =>
        {
            entity.HasKey(e => e.CustomerCatId);

            entity.ToTable("MS_CustomerCategory");

            entity.Property(e => e.CatCode)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CatDescA)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CatDescE)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CreatedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.CreditLimit).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.CreditLimitAllowed).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.DefaultDisc).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.DeletedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.DeletedBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.PeriodType).HasComment("1 day, 2 month, 3 year");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ReportDiscValu).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.UpdateAt).HasColumnType("smalldatetime");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<MsItemCard>(entity =>
        {
            entity.HasKey(e => e.ItemCardId);

            entity.ToTable("MS_ItemCard", tb =>
                {
                    tb.HasTrigger("UpdateItemCatTrNo");
                    tb.HasTrigger("UpdateItemMainServerId");
                });

            entity.Property(e => e.AddField1).HasMaxLength(100);
            entity.Property(e => e.AddField10).HasMaxLength(100);
            entity.Property(e => e.AddField2).HasMaxLength(100);
            entity.Property(e => e.AddField3).HasMaxLength(100);
            entity.Property(e => e.AddField4).HasMaxLength(100);
            entity.Property(e => e.AddField5).HasMaxLength(100);
            entity.Property(e => e.AddField6).HasMaxLength(100);
            entity.Property(e => e.AddField7).HasMaxLength(100);
            entity.Property(e => e.AddField8).HasMaxLength(100);
            entity.Property(e => e.AddField9).HasMaxLength(100);
            entity.Property(e => e.AnimalClass).HasComment("1 animal, 2 food, 3 medicin");
            entity.Property(e => e.BeforLastCost).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.CoastAverage).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Commision).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.CommisionEndDate).HasColumnType("smalldatetime");
            entity.Property(e => e.CreatedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DeletedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.DeletedBy).HasMaxLength(20);
            entity.Property(e => e.Discount).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.FirstPrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.FirstQty).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Height).HasMaxLength(50);
            entity.Property(e => e.ItemCode).HasMaxLength(100);
            entity.Property(e => e.ItemColor).HasMaxLength(50);
            entity.Property(e => e.ItemDescA).HasMaxLength(200);
            entity.Property(e => e.ItemDescE).HasMaxLength(200);
            entity.Property(e => e.ItemLimit).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.ItemMax).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.ItemSize).HasMaxLength(50);
            entity.Property(e => e.ItemType).HasComment("1  Finished product,2 Material,3 non stock Item,4 Manufactured,5 vehicle");
            entity.Property(e => e.Kirat).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LargePrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LargeQty).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LastCost).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LastCostManual).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LastPurchDate).HasColumnType("smalldatetime");
            entity.Property(e => e.LastSalePrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LastUpdateTime)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.LeastProfitMargin).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.LeastSalesPrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Length).HasMaxLength(50);
            entity.Property(e => e.ManualPurchasePrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.OfferDesc)
                .HasMaxLength(255)
                .HasComment("1 day, 2 month, 3 year");
            entity.Property(e => e.OfferFromDate).HasColumnType("smalldatetime");
            entity.Property(e => e.OfferToDate).HasColumnType("smalldatetime");
            entity.Property(e => e.PeriodType).HasComment("1 day, 2 month, 3 year");
            entity.Property(e => e.Price10).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Price5).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Price6).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Price7).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Price8).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Price9).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.ProfitPrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.PurchasePrice).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.QtyInBox).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.QtyInNotebook)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(38, 10)");
            entity.Property(e => e.QtyPartiation)
                .HasDefaultValue(0m)
                .HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Quantity5).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.SecandPrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.SecandQty).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Separator)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.SerialNoPrefix).HasMaxLength(50);
            entity.Property(e => e.ServicePrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.StrCustm5)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("strCustm5");
            entity.Property(e => e.Tax1Rate).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Tax1Style).HasComment("0 Percent , 1 value , 2 Without");
            entity.Property(e => e.Tax2Rate).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Tax2Style).HasComment("0 Percent , 1 value , 2 Without");
            entity.Property(e => e.Tax3Rate).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Tax3Style).HasComment("0 Percent , 1 value , 2 Without");
            entity.Property(e => e.TaxItemCode).HasMaxLength(100);
            entity.Property(e => e.ThirdPrice).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.ThridQty).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.TotalCost).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.UpdateAt).HasColumnType("smalldatetime");
            entity.Property(e => e.UpdateBy).HasMaxLength(20);
            entity.Property(e => e.WarantyPeriodType).HasComment("1 day,2 week, 3 month, 4 year");
            entity.Property(e => e.Wheight).HasColumnType("numeric(38, 10)");
            entity.Property(e => e.Width).HasMaxLength(50);

            entity.HasOne(d => d.ItemCategory).WithMany(p => p.MsItemCard)
                .HasForeignKey(d => d.ItemCategoryId)
                .HasConstraintName("FK_MS_ItemCard_MS_ItemCategory");
        });

        modelBuilder.Entity<MsItemCategory>(entity =>
        {
            entity.HasKey(e => e.ItemCategoryId);

            entity.ToTable("MS_ItemCategory");

            entity.Property(e => e.CategoryImage).HasColumnType("image");
            entity.Property(e => e.CreatedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.DeletedAt).HasColumnType("smalldatetime");
            entity.Property(e => e.DeletedBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ItemCatCode)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ItemCatDescA)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ItemCatDescE)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.UpdateAt).HasColumnType("smalldatetime");
            entity.Property(e => e.UpdateBy)
                .HasMaxLength(20)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.UpdatedAt).HasColumnType("smalldatetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
