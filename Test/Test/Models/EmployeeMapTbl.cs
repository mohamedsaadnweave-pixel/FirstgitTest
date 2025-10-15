using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeMapTbl
{
    public decimal EmpMId { get; set; }

    public string? EmpMCode { get; set; }

    public string? EmpMClass { get; set; }

    public string? EmpMLevel { get; set; }

    public decimal? EmpMBonas { get; set; }

    public decimal? EmpMBlus { get; set; }

    public decimal? EmpMYear { get; set; }

    public decimal? EmpMSalary { get; set; }

    public decimal? CompanyId { get; set; }

    public decimal? MBonasId { get; set; }

    public virtual CompanyTbl? Company { get; set; }

    public virtual ICollection<EmpSalaryTbl> EmpSalaryTbls { get; set; } = new List<EmpSalaryTbl>();

    public virtual ICollection<EmployeeTbl> EmployeeTbls { get; set; } = new List<EmployeeTbl>();

    public virtual MaritalBonasTbl? MBonas { get; set; }
}
