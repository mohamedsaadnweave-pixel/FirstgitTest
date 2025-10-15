using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpAttendTbl
{
    public decimal EmpAttId { get; set; }

    public string? EmpAttCode { get; set; }

    public DateOnly? EmpAttDate { get; set; }

    public int? EmpAttHours { get; set; }

    public bool? EmpAttState { get; set; }

    public string? EmpAttNote { get; set; }

    public decimal? EmpId { get; set; }

    public decimal? EmpAttDId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }

    public virtual EmpAttendDayTbl? EmpAttD { get; set; }
}
