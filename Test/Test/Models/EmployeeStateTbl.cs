using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeStateTbl
{
    public decimal EmpSId { get; set; }

    public string? EmpSCode { get; set; }

    public string? EmpSName { get; set; }

    public bool? EmpSState { get; set; }

    public string? EmpSNote { get; set; }

    public decimal? CompanyId { get; set; }

    public virtual CompanyTbl? Company { get; set; }

    public virtual ICollection<EmployeeTbl> EmployeeTbls { get; set; } = new List<EmployeeTbl>();
}
