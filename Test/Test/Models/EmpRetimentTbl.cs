using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpRetimentTbl
{
    public decimal EmpRetId { get; set; }

    public string? EmpRetCode { get; set; }

    public string? EmpRetName { get; set; }

    public DateOnly? EmpRetDate { get; set; }

    public string? EmpRetReson { get; set; }

    public decimal? EmpRetSalary { get; set; }

    public bool? EmpRetState { get; set; }

    public string? EmpRetNote { get; set; }

    public decimal? EmpId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }
}
