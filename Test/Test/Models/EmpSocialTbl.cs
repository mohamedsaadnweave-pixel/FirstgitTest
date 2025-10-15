using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpSocialTbl
{
    public decimal EmpSsId { get; set; }

    public string? EmpSsCode { get; set; }

    public string? EmpSsNumber { get; set; }

    public DateOnly? EmpSsSDate { get; set; }

    public DateOnly? EmpSsEDate { get; set; }

    public decimal? EmpSsBer { get; set; }

    public decimal? EmpSsEmp { get; set; }

    public decimal? EmpSsCompany { get; set; }

    public bool? EmpSsState { get; set; }

    public string? EmpSsNote { get; set; }

    public decimal? EmpId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }
}
