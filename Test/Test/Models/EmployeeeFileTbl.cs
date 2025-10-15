using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeeFileTbl
{
    public decimal EmpFId { get; set; }

    public string? EmpFCode { get; set; }

    public string? EmpFName { get; set; }

    public string? EmpFType { get; set; }

    public string? EmpFPath { get; set; }

    public bool? EmpFState { get; set; }

    public string? EmpFNote { get; set; }

    public decimal? EmpId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }
}
