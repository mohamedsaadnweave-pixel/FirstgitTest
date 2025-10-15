using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeExpriansTbl
{
    public decimal EmpExpId { get; set; }

    public string? EmpExpCode { get; set; }

    public string? EmpExpName { get; set; }

    public DateOnly? EmpExpDate { get; set; }

    public string? EmpExpLenth { get; set; }

    public string? EmpExpAddress { get; set; }

    public string? EmpExpEmpExpMajor { get; set; }

    public bool? EmpExpState { get; set; }

    public string? EmpExpNote { get; set; }

    public decimal? EmpId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }
}
