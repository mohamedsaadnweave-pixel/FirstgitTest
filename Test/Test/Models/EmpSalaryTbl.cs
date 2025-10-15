using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpSalaryTbl
{
    public decimal EmpSalaryId { get; set; }

    public string? EmpSalaryCode { get; set; }

    public string? EmpSalaryName { get; set; }

    public decimal? EmpSalary { get; set; }

    public string? EmpSalaryNote { get; set; }

    public decimal? EmpMId { get; set; }

    public virtual EmployeeMapTbl? EmpM { get; set; }

    public virtual ICollection<EmpMonthSalaryTbl> EmpMonthSalaryTbls { get; set; } = new List<EmpMonthSalaryTbl>();
}
