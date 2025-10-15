using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Test.Models;

namespace Test.Data;

public partial class SmartHrSystem2023Context : DbContext
{
    public SmartHrSystem2023Context()
    {
    }

    public SmartHrSystem2023Context(DbContextOptions<SmartHrSystem2023Context> options)
        : base(options)
    {
    }

    public virtual DbSet<CompanyTbl> CompanyTbls { get; set; }

    public virtual DbSet<CustomerBillTbl> CustomerBillTbls { get; set; }

    public virtual DbSet<CustomerCompanyTbl> CustomerCompanyTbls { get; set; }

    public virtual DbSet<CustomerContractTbl> CustomerContractTbls { get; set; }

    public virtual DbSet<CustomerTbl> CustomerTbls { get; set; }

    public virtual DbSet<EmpAttendDayTbl> EmpAttendDayTbls { get; set; }

    public virtual DbSet<EmpAttendMonthTbl> EmpAttendMonthTbls { get; set; }

    public virtual DbSet<EmpAttendTbl> EmpAttendTbls { get; set; }

    public virtual DbSet<EmpMonthSalaryTbl> EmpMonthSalaryTbls { get; set; }

    public virtual DbSet<EmpRetimentTbl> EmpRetimentTbls { get; set; }

    public virtual DbSet<EmpSalaryTbl> EmpSalaryTbls { get; set; }

    public virtual DbSet<EmpSocialTbl> EmpSocialTbls { get; set; }

    public virtual DbSet<EmployeeCertificateTbl> EmployeeCertificateTbls { get; set; }

    public virtual DbSet<EmployeeExpriansTbl> EmployeeExpriansTbls { get; set; }

    public virtual DbSet<EmployeeMapTbl> EmployeeMapTbls { get; set; }

    public virtual DbSet<EmployeeStateTbl> EmployeeStateTbls { get; set; }

    public virtual DbSet<EmployeeTbl> EmployeeTbls { get; set; }

    public virtual DbSet<EmployeeeFileTbl> EmployeeeFileTbls { get; set; }

    public virtual DbSet<InvoiceTbl> InvoiceTbls { get; set; }

    public virtual DbSet<MaritalBonasTbl> MaritalBonasTbls { get; set; }

    public virtual DbSet<UserTypeTbl> UserTypeTbls { get; set; }

    public virtual DbSet<UsersTbl> UsersTbls { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("server=DESKTOP-DT20NFH;Trust Server Certificate=true;database=Smart_HR_System2023;user id =alex\\administrator;password=PAsswOrd**20;integrated security=true;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyTbl>(entity =>
        {
            entity.HasKey(e => e.CompanyId);

            entity.ToTable("Company_TBL");

            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CompanyAddress)
                .IsUnicode(false)
                .HasColumnName("Company_Address");
            entity.Property(e => e.CompanyCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Company_Code");
            entity.Property(e => e.CompanyEmail)
                .IsUnicode(false)
                .HasColumnName("Company_Email");
            entity.Property(e => e.CompanyFax)
                .IsUnicode(false)
                .HasColumnName("Company_Fax");
            entity.Property(e => e.CompanyMobile)
                .IsUnicode(false)
                .HasColumnName("Company_Mobile");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Company_Name");
            entity.Property(e => e.CompanyNote)
                .IsUnicode(false)
                .HasColumnName("Company_Note");
            entity.Property(e => e.CompanyPhone)
                .IsUnicode(false)
                .HasColumnName("Company_Phone");
            entity.Property(e => e.CompanyState).HasColumnName("Company_State");
            entity.Property(e => e.CompanyTitel)
                .IsUnicode(false)
                .HasColumnName("Company_Titel");
        });

        modelBuilder.Entity<CustomerBillTbl>(entity =>
        {
            entity.HasKey(e => e.BillId);

            entity.ToTable("Customer_Bill_TBL");

            entity.Property(e => e.BillId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Bill_ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Bill_Code");
            entity.Property(e => e.BillDate).HasColumnName("Bill_Date");
            entity.Property(e => e.BillNote)
                .IsUnicode(false)
                .HasColumnName("Bill_Note");
            entity.Property(e => e.BillPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Bill_Price");
            entity.Property(e => e.BillState).HasColumnName("Bill_State");
            entity.Property(e => e.BillTime).HasColumnName("Bill_Time");
            entity.Property(e => e.BillTixt)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Bill_Tixt");
            entity.Property(e => e.InvId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Inv_ID");

            entity.HasOne(d => d.Inv).WithMany(p => p.CustomerBillTbls)
                .HasForeignKey(d => d.InvId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Customer_Bill_TBL_Invoice_TBL");
        });

        modelBuilder.Entity<CustomerCompanyTbl>(entity =>
        {
            entity.HasKey(e => e.CustComId);

            entity.ToTable("Customer_Company_TBL");

            entity.HasIndex(e => new { e.CustComId, e.CustId }, "Cust_Com_Name_INDEX").IsUnique();

            entity.Property(e => e.CustComId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cust_Com_ID");
            entity.Property(e => e.CustComCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Code");
            entity.Property(e => e.CustComMajor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Major");
            entity.Property(e => e.CustComName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Name");
            entity.Property(e => e.CustComNote)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Note");
            entity.Property(e => e.CustComPlace)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Place");
            entity.Property(e => e.CustComState).HasColumnName("Cust_Com_State");
            entity.Property(e => e.CustComTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Com_Time");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cust_ID");

            entity.HasOne(d => d.Cust).WithMany(p => p.CustomerCompanyTbls)
                .HasForeignKey(d => d.CustId)
                .HasConstraintName("FK_Customer_Company_TBL_Customer_TBL");
        });

        modelBuilder.Entity<CustomerContractTbl>(entity =>
        {
            entity.HasKey(e => e.ContractId);

            entity.ToTable("Customer_Contract_TBL");

            entity.Property(e => e.ContractId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Contract_ID");
            entity.Property(e => e.ContractCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Contract_Code");
            entity.Property(e => e.ContractDate).HasColumnName("Contract_Date");
            entity.Property(e => e.ContractEDate).HasColumnName("Contract_E_Date");
            entity.Property(e => e.ContractEmp).HasColumnName("Contract_Emp");
            entity.Property(e => e.ContractEmpValue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Contract_Emp_Value");
            entity.Property(e => e.ContractName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Contract_Name");
            entity.Property(e => e.ContractNote)
                .IsUnicode(false)
                .HasColumnName("Contract_Note");
            entity.Property(e => e.ContractSDate).HasColumnName("Contract_S_Date");
            entity.Property(e => e.ContractState).HasColumnName("Contract_State");
            entity.Property(e => e.ContractValue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Contract_Value");
            entity.Property(e => e.CostComId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cost_Com_ID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cust_ID");

            entity.HasOne(d => d.CostCom).WithMany(p => p.CustomerContractTbls)
                .HasForeignKey(d => d.CostComId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Customer_Contract_TBL_Customer_Company_TBL");

            entity.HasOne(d => d.Cust).WithMany(p => p.CustomerContractTbls)
                .HasForeignKey(d => d.CustId)
                .HasConstraintName("FK_Customer_Contract_TBL_Customer_TBL");
        });

        modelBuilder.Entity<CustomerTbl>(entity =>
        {
            entity.HasKey(e => e.CustId);

            entity.ToTable("Customer_TBL");

            entity.HasIndex(e => e.CustName, "Customer_Name_INDEX").IsUnique();

            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cust_ID");
            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.CustAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Address");
            entity.Property(e => e.CustCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Code");
            entity.Property(e => e.CustEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Email");
            entity.Property(e => e.CustFax)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Fax");
            entity.Property(e => e.CustMobile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Mobile");
            entity.Property(e => e.CustName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Cust_Name");
            entity.Property(e => e.CustNote)
                .IsUnicode(false)
                .HasColumnName("Cust_Note");
            entity.Property(e => e.CustPhone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Cust_Phone");
            entity.Property(e => e.CustState).HasColumnName("Cust_State");

            entity.HasOne(d => d.Company).WithMany(p => p.CustomerTbls)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Customer_TBL_Customer_TBL");
        });

        modelBuilder.Entity<EmpAttendDayTbl>(entity =>
        {
            entity.HasKey(e => e.EmpAttDId);

            entity.ToTable("Emp_Attend_Day_TBL");

            entity.Property(e => e.EmpAttDId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Att_D_ID");
            entity.Property(e => e.EmpAttDCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_D_Code");
            entity.Property(e => e.EmpAttDDate).HasColumnName("Emp_Att_D_Date");
            entity.Property(e => e.EmpAttDDay)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_D_Day");
            entity.Property(e => e.EmpAttDNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_D_Note");
            entity.Property(e => e.EmpAttDState).HasColumnName("Emp_Att_D_State");
            entity.Property(e => e.EmpAttMId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Att_M_ID");

            entity.HasOne(d => d.EmpAttM).WithMany(p => p.EmpAttendDayTbls)
                .HasForeignKey(d => d.EmpAttMId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Attend_Day_TBL_Emp_Attend_Month_TBL");
        });

        modelBuilder.Entity<EmpAttendMonthTbl>(entity =>
        {
            entity.HasKey(e => e.EmpAttMId);

            entity.ToTable("Emp_Attend_Month_TBL");

            entity.HasIndex(e => e.EmpAttMDate, "Emp_Attend_Date_INDEX").IsUnique();

            entity.Property(e => e.EmpAttMId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Att_M_ID");
            entity.Property(e => e.EmpAttMCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_M_Code");
            entity.Property(e => e.EmpAttMDate).HasColumnName("Emp_Att_M_Date");
            entity.Property(e => e.EmpAttMDayCount).HasColumnName("Emp_Att_M__DayCount");
            entity.Property(e => e.EmpAttMMonth)
                .HasColumnType("numeric(2, 0)")
                .HasColumnName("Emp_Att_M_Month");
            entity.Property(e => e.EmpAttMName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_M_Name");
            entity.Property(e => e.EmpAttMNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_M_Note");
            entity.Property(e => e.EmpAttMState).HasColumnName("Emp_Att_M_State");
        });

        modelBuilder.Entity<EmpAttendTbl>(entity =>
        {
            entity.HasKey(e => e.EmpAttId);

            entity.ToTable("Emp_Attend_TBL");

            entity.HasIndex(e => new { e.EmpId, e.EmpAttDId }, "Emp_Att_Date_INDEX").IsUnique();

            entity.Property(e => e.EmpAttId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Att_ID");
            entity.Property(e => e.EmpAttCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_Code");
            entity.Property(e => e.EmpAttDId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Att_D_ID");
            entity.Property(e => e.EmpAttDate).HasColumnName("Emp_Att_Date");
            entity.Property(e => e.EmpAttHours).HasColumnName("Emp_Att_Hours");
            entity.Property(e => e.EmpAttNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Att_Note");
            entity.Property(e => e.EmpAttState).HasColumnName("Emp_Att_State");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");

            entity.HasOne(d => d.EmpAttD).WithMany(p => p.EmpAttendTbls)
                .HasForeignKey(d => d.EmpAttDId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Attend_TBL_Emp_Attend_Day_TBL");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmpAttendTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Attend_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmpMonthSalaryTbl>(entity =>
        {
            entity.HasKey(e => e.EmpMSalaryId);

            entity.ToTable("Emp_Month_Salary_TBL");

            entity.Property(e => e.EmpMSalaryId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_M_Salary_ID");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");
            entity.Property(e => e.EmpMSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary");
            entity.Property(e => e.EmpMSalaryBonas)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary_Bonas");
            entity.Property(e => e.EmpMSalaryCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_M_Salary_Code");
            entity.Property(e => e.EmpMSalaryDate).HasColumnName("Emp_M_Salary_Date");
            entity.Property(e => e.EmpMSalaryMinos)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary_Minos");
            entity.Property(e => e.EmpMSalaryName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Emp_M_Salary_Name");
            entity.Property(e => e.EmpMSalaryNote)
                .IsUnicode(false)
                .HasColumnName("Emp_M_Salary_Note");
            entity.Property(e => e.EmpMSalarySsMinous)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary_SS_Minous");
            entity.Property(e => e.EmpMSalaryState).HasColumnName("Emp_M_Salary_State");
            entity.Property(e => e.EmpMSalaryTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary_Total");
            entity.Property(e => e.EmpSalaryId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Salary_ID");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmpMonthSalaryTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Month_Salary_TBL_Employee_TBL");

            entity.HasOne(d => d.EmpSalary).WithMany(p => p.EmpMonthSalaryTbls)
                .HasForeignKey(d => d.EmpSalaryId)
                .HasConstraintName("FK_Emp_Month_Salary_TBL_Emp_Salary_TBL");
        });

        modelBuilder.Entity<EmpRetimentTbl>(entity =>
        {
            entity.HasKey(e => e.EmpRetId);

            entity.ToTable("Emp_Retiment_TBL");

            entity.HasIndex(e => new { e.EmpRetName, e.EmpId }, "Emp_Ret_ameINDEX").IsUnique();

            entity.Property(e => e.EmpRetId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Ret_ID");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");
            entity.Property(e => e.EmpRetCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Ret_Code");
            entity.Property(e => e.EmpRetDate).HasColumnName("Emp_Ret_Date");
            entity.Property(e => e.EmpRetName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Emp_Ret_Name");
            entity.Property(e => e.EmpRetNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Ret_Note");
            entity.Property(e => e.EmpRetReson)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Emp_Ret_Reson");
            entity.Property(e => e.EmpRetSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_Ret_Salary");
            entity.Property(e => e.EmpRetState).HasColumnName("Emp_Ret_State");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmpRetimentTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Retiment_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmpSalaryTbl>(entity =>
        {
            entity.HasKey(e => e.EmpSalaryId);

            entity.ToTable("Emp_Salary_TBL");

            entity.Property(e => e.EmpSalaryId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Salary_ID");
            entity.Property(e => e.EmpMId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_M_ID");
            entity.Property(e => e.EmpSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_Salary");
            entity.Property(e => e.EmpSalaryCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Salary_Code");
            entity.Property(e => e.EmpSalaryName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Emp_Salary_Name");
            entity.Property(e => e.EmpSalaryNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Salary_Note");

            entity.HasOne(d => d.EmpM).WithMany(p => p.EmpSalaryTbls)
                .HasForeignKey(d => d.EmpMId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Salary_TBL_Employee_Map_TBL");
        });

        modelBuilder.Entity<EmpSocialTbl>(entity =>
        {
            entity.HasKey(e => e.EmpSsId);

            entity.ToTable("Emp_Social_TBL");

            entity.HasIndex(e => new { e.EmpSsNumber, e.EmpId }, "Emp_SS_Number_INDEX").IsUnique();

            entity.Property(e => e.EmpSsId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_SS_ID");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");
            entity.Property(e => e.EmpSsBer)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_SS_Ber");
            entity.Property(e => e.EmpSsCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_SS_Code");
            entity.Property(e => e.EmpSsCompany)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_SS_Company");
            entity.Property(e => e.EmpSsEDate).HasColumnName("Emp_SS_E_Date");
            entity.Property(e => e.EmpSsEmp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_SS_Emp");
            entity.Property(e => e.EmpSsNote)
                .IsUnicode(false)
                .HasColumnName("Emp_SS_Note");
            entity.Property(e => e.EmpSsNumber)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Emp_SS_Number");
            entity.Property(e => e.EmpSsSDate).HasColumnName("Emp_SS_S_Date");
            entity.Property(e => e.EmpSsState).HasColumnName("Emp_SS_State");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmpSocialTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Emp_Social_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmployeeCertificateTbl>(entity =>
        {
            entity.HasKey(e => e.EmpCId).HasName("PK_Employee_certificate_TBL");

            entity.ToTable("Employee_Certificate_TBL");

            entity.HasIndex(e => new { e.EmpCName, e.EmpId }, "Emp_C_Name_ID").IsUnique();

            entity.Property(e => e.EmpCId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_C_ID");
            entity.Property(e => e.EmpCAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_C_Address");
            entity.Property(e => e.EmpCCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_C_Code");
            entity.Property(e => e.EmpCDate).HasColumnName("Emp_C_Date");
            entity.Property(e => e.EmpCName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Emp_C_Name");
            entity.Property(e => e.EmpCNote)
                .IsUnicode(false)
                .HasColumnName("Emp_C_Note");
            entity.Property(e => e.EmpCState).HasColumnName("Emp_C_State");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmployeeCertificateTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Employee_certificate_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmployeeExpriansTbl>(entity =>
        {
            entity.HasKey(e => e.EmpExpId);

            entity.ToTable("Employee_Exprians_TBL");

            entity.Property(e => e.EmpExpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Exp_ID");
            entity.Property(e => e.EmpExpAddress)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp_Address");
            entity.Property(e => e.EmpExpCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp__Code");
            entity.Property(e => e.EmpExpDate).HasColumnName("Emp_Exp_Date");
            entity.Property(e => e.EmpExpEmpExpMajor)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp_\r\nEmp_Exp_Major");
            entity.Property(e => e.EmpExpLenth)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp_Lenth");
            entity.Property(e => e.EmpExpName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp_Name");
            entity.Property(e => e.EmpExpNote)
                .IsUnicode(false)
                .HasColumnName("Emp_Exp_Note");
            entity.Property(e => e.EmpExpState).HasColumnName("Emp_Exp_State");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmployeeExpriansTbls)
                .HasForeignKey(d => d.EmpId)
                .HasConstraintName("FK_Employee_Exprians_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmployeeMapTbl>(entity =>
        {
            entity.HasKey(e => e.EmpMId);

            entity.ToTable("Employee_Map_TBL");

            entity.Property(e => e.EmpMId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_M_ID");
            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpMBlus)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Blus");
            entity.Property(e => e.EmpMBonas)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Bonas");
            entity.Property(e => e.EmpMClass)
                .HasMaxLength(50)
                .HasColumnName("Emp_M_Class");
            entity.Property(e => e.EmpMCode)
                .HasMaxLength(50)
                .HasColumnName("Emp_M_Code");
            entity.Property(e => e.EmpMLevel)
                .HasMaxLength(50)
                .HasColumnName("Emp_M_Level");
            entity.Property(e => e.EmpMSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Salary");
            entity.Property(e => e.EmpMYear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Emp_M_Year");
            entity.Property(e => e.MBonasId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("M_Bonas_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeMapTbls)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Employee_Map_TBL_Company_TBL");

            entity.HasOne(d => d.MBonas).WithMany(p => p.EmployeeMapTbls)
                .HasForeignKey(d => d.MBonasId)
                .HasConstraintName("FK_Employee_Map_TBL_Marital_Bonas_TBL");
        });

        modelBuilder.Entity<EmployeeStateTbl>(entity =>
        {
            entity.HasKey(e => e.EmpSId);

            entity.ToTable("Employee_State_TBL");

            entity.HasIndex(e => new { e.EmpSName, e.CompanyId }, "Emp_State_Company_INDEX");

            entity.Property(e => e.EmpSId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_S_ID");
            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpSCode)
                .HasMaxLength(50)
                .HasColumnName("Emp_S_Code");
            entity.Property(e => e.EmpSName)
                .HasMaxLength(50)
                .HasColumnName("Emp_S_Name");
            entity.Property(e => e.EmpSNote).HasColumnName("Emp_S_Note");
            entity.Property(e => e.EmpSState).HasColumnName("Emp_S_State");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeStateTbls)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Employee_State_TBL_Company_TBL");
        });

        modelBuilder.Entity<EmployeeTbl>(entity =>
        {
            entity.HasKey(e => e.EmpId);

            entity.ToTable("Employee_TBL");

            entity.HasIndex(e => new { e.EmpFName, e.EmpLName }, "Emp_F_Name_Emp_L_Name_INDEX").IsUnique();

            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");
            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.EmpAddress)
                .IsUnicode(false)
                .HasColumnName("Emp_Address");
            entity.Property(e => e.EmpBDate).HasColumnName("Emp__B_Date");
            entity.Property(e => e.EmpCode)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_Code");
            entity.Property(e => e.EmpEge).HasColumnName("Emp_Ege");
            entity.Property(e => e.EmpFName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Name");
            entity.Property(e => e.EmpGender).HasColumnName("Emp_Gender");
            entity.Property(e => e.EmpLName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Emp_L_Name");
            entity.Property(e => e.EmpMId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_M_ID");
            entity.Property(e => e.EmpMarital)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_Marital");
            entity.Property(e => e.EmpMobile)
                .IsUnicode(false)
                .HasColumnName("Emp_Mobile");
            entity.Property(e => e.EmpNationId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Emp_Nation_ID");
            entity.Property(e => e.EmpPhone)
                .IsUnicode(false)
                .HasColumnName("Emp_Phone");
            entity.Property(e => e.EmpSId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_S_ID");
            entity.Property(e => e.EmpState).HasColumnName("Emp_State");

            entity.HasOne(d => d.Company).WithMany(p => p.EmployeeTbls)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Employee_TBL_Company_TBL");

            entity.HasOne(d => d.EmpM).WithMany(p => p.EmployeeTbls)
                .HasForeignKey(d => d.EmpMId)
                .HasConstraintName("FK_Employee_TBL_Employee_Map_TBL");

            entity.HasOne(d => d.EmpS).WithMany(p => p.EmployeeTbls)
                .HasForeignKey(d => d.EmpSId)
                .HasConstraintName("FK_Employee_TBL_Employee_TBL");
        });

        modelBuilder.Entity<EmployeeeFileTbl>(entity =>
        {
            entity.HasKey(e => e.EmpFId);

            entity.ToTable("Employeee_File_TBL");

            entity.Property(e => e.EmpFId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_F_ID");
            entity.Property(e => e.EmpFCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Code");
            entity.Property(e => e.EmpFName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Name");
            entity.Property(e => e.EmpFNote)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Note");
            entity.Property(e => e.EmpFPath)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Path");
            entity.Property(e => e.EmpFState).HasColumnName("Emp_F_State");
            entity.Property(e => e.EmpFType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Emp_F_Type");
            entity.Property(e => e.EmpId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Emp_ID");

            entity.HasOne(d => d.Emp).WithMany(p => p.EmployeeeFileTbls)
                .HasForeignKey(d => d.EmpId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Employeee_File_TBL_Employee_TBL");
        });

        modelBuilder.Entity<InvoiceTbl>(entity =>
        {
            entity.HasKey(e => e.InvId);

            entity.ToTable("Invoice_TBL");

            entity.Property(e => e.InvId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Inv_ID");
            entity.Property(e => e.ContractId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Contract_ID");
            entity.Property(e => e.CustId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Cust_ID");
            entity.Property(e => e.InvCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Inv_Code");
            entity.Property(e => e.InvDate).HasColumnName("Inv_Date");
            entity.Property(e => e.InvDiscount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Inv_Discount");
            entity.Property(e => e.InvNote).HasColumnName("Inv_Note");
            entity.Property(e => e.InvPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Inv_Price");
            entity.Property(e => e.InvState).HasColumnName("Inv_State");
            entity.Property(e => e.InvTime).HasColumnName("Inv_Time");
            entity.Property(e => e.InvTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Inv_Total");

            entity.HasOne(d => d.Cust).WithMany(p => p.InvoiceTbls)
                .HasForeignKey(d => d.CustId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Invoice_TBL_Invoice_TBL");
        });

        modelBuilder.Entity<MaritalBonasTbl>(entity =>
        {
            entity.HasKey(e => e.MBonasId);

            entity.ToTable("Marital_Bonas_TBL");

            entity.HasIndex(e => e.MBonasName, "M_B0nas_Name_INDEX");

            entity.Property(e => e.MBonasId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("M_Bonas_ID");
            entity.Property(e => e.MBonas)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("M_Bonas");
            entity.Property(e => e.MBonasCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("M_Bonas_Code");
            entity.Property(e => e.MBonasName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("M_Bonas_Name");
            entity.Property(e => e.MBonasNote)
                .IsUnicode(false)
                .HasColumnName("M_Bonas_Note");
            entity.Property(e => e.MBonasState).HasColumnName("M_Bonas_State");
        });

        modelBuilder.Entity<UserTypeTbl>(entity =>
        {
            entity.HasKey(e => e.UserTId);

            entity.ToTable("User_Type_TBL");

            entity.Property(e => e.UserTId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("User_T_ID");
            entity.Property(e => e.UserTCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("User_T_Code");
            entity.Property(e => e.UserTName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("User_T_Name");
            entity.Property(e => e.UserTNote)
                .IsUnicode(false)
                .HasColumnName("User_T_Note");
            entity.Property(e => e.UserTState).HasColumnName("User_T_State");
        });

        modelBuilder.Entity<UsersTbl>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("Users_TBL");

            entity.Property(e => e.UserId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("User_ID");
            entity.Property(e => e.CompanyId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Company_ID");
            entity.Property(e => e.UserCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("User_Code");
            entity.Property(e => e.UserName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("User_Name");
            entity.Property(e => e.UserNote)
                .IsUnicode(false)
                .HasColumnName("User_Note");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("User_Password");
            entity.Property(e => e.UserState).HasColumnName("User_State");
            entity.Property(e => e.UserTId)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("User_T_ID");

            entity.HasOne(d => d.Company).WithMany(p => p.UsersTbls)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Users_TBL_Company_TBL");

            entity.HasOne(d => d.UserT).WithMany(p => p.UsersTbls)
                .HasForeignKey(d => d.UserTId)
                .HasConstraintName("FK_Users_TBL_User_Type_TBL");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
