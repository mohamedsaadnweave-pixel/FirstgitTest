using System;
using System.Collections.Generic;
using Clinics.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Data;

public partial class ClinicsContext : DbContext
{
    public ClinicsContext()
    {
    }

    public ClinicsContext(DbContextOptions<ClinicsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppointmentsTbl> AppointmentsTbl { get; set; }

    public virtual DbSet<BillingTbl> BillingTbl { get; set; }

    public virtual DbSet<DepartmentsTbl> DepartmentsTbl { get; set; }

    public virtual DbSet<DoctorsTbl> DoctorsTbl { get; set; }

    public virtual DbSet<InsuranceTbl> InsuranceTbl { get; set; }

    public virtual DbSet<InventoryTbl> InventoryTbl { get; set; }

    public virtual DbSet<MedicalRecordsTbl> MedicalRecordsTbl { get; set; }

    public virtual DbSet<PatientTbl> PatientTbl { get; set; }

    public virtual DbSet<PharmacyTbl> PharmacyTbl { get; set; }

    public virtual DbSet<StaffTbl> StaffTbl { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Integrated Security=SSPI;Data Source=DESKTOP-DT20NFH;DataBase=Clinics;Encrypt=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppointmentsTbl>(entity =>
        {
            entity.HasKey(e => e.AppoId);

            entity.ToTable("Appointments_TBL");

            entity.Property(e => e.AppoId).HasColumnName("Appo_ID");
            entity.Property(e => e.AppoDate).HasColumnName("Appo__Date");
            entity.Property(e => e.AppoStatus).HasColumnName("Appo_Status");
            entity.Property(e => e.AppoTime).HasColumnName("Appo_Time");
            entity.Property(e => e.DorId).HasColumnName("Dor_ID");
            entity.Property(e => e.PatId).HasColumnName("Pat_ID");

            entity.HasOne(d => d.Dor).WithMany(p => p.AppointmentsTbl)
                .HasForeignKey(d => d.DorId)
                .HasConstraintName("FK_Appointments_TBL_Doctors_TBL");

            entity.HasOne(d => d.Pat).WithMany(p => p.AppointmentsTbl)
                .HasForeignKey(d => d.PatId)
                .HasConstraintName("FK_Appointments_TBL_Patient_TBL");
        });

        modelBuilder.Entity<BillingTbl>(entity =>
        {
            entity.HasKey(e => e.BilId);

            entity.ToTable("Billing_TBL");

            entity.Property(e => e.BilId).HasColumnName("Bil_ID");
            entity.Property(e => e.BilAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Bil_Amount");
            entity.Property(e => e.BilDate).HasColumnName("Bil_Date");
            entity.Property(e => e.BilStatus).HasColumnName("Bil_Status");
            entity.Property(e => e.BilTime).HasColumnName("Bil_Time");
            entity.Property(e => e.PatId).HasColumnName("Pat_ID");

            entity.HasOne(d => d.Pat).WithMany(p => p.BillingTbl)
                .HasForeignKey(d => d.PatId)
                .HasConstraintName("FK_Billing_TBL_Patient_TBL");
        });

        modelBuilder.Entity<DepartmentsTbl>(entity =>
        {
            entity.HasKey(e => e.DepId);

            entity.ToTable("Departments_TBL");

            entity.Property(e => e.DepId).HasColumnName("Dep_ID");
            entity.Property(e => e.DepLocation).HasColumnName("Dep_location");
            entity.Property(e => e.DepName)
                .HasMaxLength(50)
                .HasColumnName("Dep_Name");
        });

        modelBuilder.Entity<DoctorsTbl>(entity =>
        {
            entity.HasKey(e => e.DorId);

            entity.ToTable("Doctors_TBL");

            entity.Property(e => e.DorId).HasColumnName("Dor_ID");
            entity.Property(e => e.DepId).HasColumnName("Dep_ID");
            entity.Property(e => e.DorAddress)
                .HasMaxLength(100)
                .HasColumnName("Dor_Address");
            entity.Property(e => e.DorContactInfo)
                .HasMaxLength(20)
                .HasColumnName("Dor_ContactInfo");
            entity.Property(e => e.DorName)
                .HasMaxLength(50)
                .HasColumnName("Dor_Name");
            entity.Property(e => e.DorSpecialization)
                .HasMaxLength(100)
                .HasColumnName("Dor_Specialization");

            entity.HasOne(d => d.Dep).WithMany(p => p.DoctorsTbl)
                .HasForeignKey(d => d.DepId)
                .HasConstraintName("FK_Doctors_TBL_Departments_TBL");
        });

        modelBuilder.Entity<InsuranceTbl>(entity =>
        {
            entity.HasKey(e => e.InsId);

            entity.ToTable("Insurance_TBL");

            entity.Property(e => e.InsId).HasColumnName("Ins_ID");
        });

        modelBuilder.Entity<InventoryTbl>(entity =>
        {
            entity.HasKey(e => e.ItemId);

            entity.ToTable("Inventory_TBL");

            entity.Property(e => e.ItemId).HasColumnName("Item_ID");
            entity.Property(e => e.ItemExpiryDate).HasColumnName("Item_ExpiryDate");
            entity.Property(e => e.ItemName)
                .HasMaxLength(50)
                .HasColumnName("Item_Name");
            entity.Property(e => e.ItemQuantity)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Item_Quantity");
        });

        modelBuilder.Entity<MedicalRecordsTbl>(entity =>
        {
            entity.HasKey(e => e.MedReId);

            entity.ToTable("Medical Records_TBL");

            entity.Property(e => e.MedReId).HasColumnName("MedRe_ID");
            entity.Property(e => e.Diagnosis).HasMaxLength(50);
            entity.Property(e => e.DorId).HasColumnName("Dor_ID");
            entity.Property(e => e.MedReDate).HasColumnName("MedRe_Date");
            entity.Property(e => e.MedReTime).HasColumnName("MedRe_Time");
            entity.Property(e => e.MedReTreatment).HasColumnName("MedRe_Treatment");
            entity.Property(e => e.PatId).HasColumnName("Pat_ID");

            entity.HasOne(d => d.Dor).WithMany(p => p.MedicalRecordsTbl)
                .HasForeignKey(d => d.DorId)
                .HasConstraintName("FK_Medical Records_TBL_Doctors_TBL");

            entity.HasOne(d => d.Pat).WithMany(p => p.MedicalRecordsTbl)
                .HasForeignKey(d => d.PatId)
                .HasConstraintName("FK_Medical Records_TBL_Patient_TBL");
        });

        modelBuilder.Entity<PatientTbl>(entity =>
        {
            entity.HasKey(e => e.PatId).HasName("PK_Patient");

            entity.ToTable("Patient_TBL");

            entity.Property(e => e.PatId).HasColumnName("Pat_ID");
            entity.Property(e => e.InsId).HasColumnName("Ins_ID");
            entity.Property(e => e.PatAddress)
                .HasMaxLength(10)
                .HasColumnName("Pat_Address");
            entity.Property(e => e.PatContactInfo)
                .HasMaxLength(10)
                .HasColumnName("Pat_ContactInfo");
            entity.Property(e => e.PatDateOfbirth)
                .HasColumnType("datetime")
                .HasColumnName("Pat_DateOfbirth");
            entity.Property(e => e.PatGender)
                .HasMaxLength(5)
                .HasColumnName("Pat_Gender");
            entity.Property(e => e.PatName)
                .HasMaxLength(50)
                .HasColumnName("Pat_Name");

            entity.HasOne(d => d.Ins).WithMany(p => p.PatientTbl)
                .HasForeignKey(d => d.InsId)
                .HasConstraintName("FK_Patient_TBL_Insurance_TBL");
        });

        modelBuilder.Entity<PharmacyTbl>(entity =>
        {
            entity.HasKey(e => e.MedicionId);

            entity.ToTable("Pharmacy_TBL");

            entity.Property(e => e.MedicionId).HasColumnName("Medicion_ID");
            entity.Property(e => e.MedicionName)
                .HasMaxLength(50)
                .HasColumnName("Medicion_Name");
            entity.Property(e => e.MedicionQuantity)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("Medicion_Quantity");
        });

        modelBuilder.Entity<StaffTbl>(entity =>
        {
            entity.HasKey(e => e.StafId);

            entity.ToTable("Staff_TBL");

            entity.Property(e => e.StafId).HasColumnName("Staf_ID");
            entity.Property(e => e.DepId).HasColumnName("Dep_ID");
            entity.Property(e => e.StafContactInfo)
                .HasMaxLength(20)
                .HasColumnName("Staf_ContactInfo");
            entity.Property(e => e.StafName)
                .HasMaxLength(50)
                .HasColumnName("Staf_Name");
            entity.Property(e => e.StafRole)
                .HasMaxLength(50)
                .HasColumnName("Staf_Role");

            entity.HasOne(d => d.Dep).WithMany(p => p.StaffTbl)
                .HasForeignKey(d => d.DepId)
                .HasConstraintName("FK_Staff_TBL_Departments_TBL");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
