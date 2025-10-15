using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpMonthSalaryTbl
{
    public decimal EmpMSalaryId { get; set; }

    public string? EmpMSalaryCode { get; set; }

    public string? EmpMSalaryName { get; set; }

    public DateOnly? EmpMSalaryDate { get; set; }

    public decimal? EmpMSalary { get; set; }

    public decimal? EmpMSalaryBonas { get; set; }

    public decimal? EmpMSalaryMinos { get; set; }

    public decimal? EmpMSalarySsMinous { get; set; }

    public decimal? EmpMSalaryTotal { get; set; }

    public bool? EmpMSalaryState { get; set; }

    public string? EmpMSalaryNote { get; set; }

    public decimal? EmpId { get; set; }

    public decimal? EmpSalaryId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }

    public virtual EmpSalaryTbl? EmpSalary { get; set; }
}
