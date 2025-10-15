using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeCertificateTbl
{
    public decimal EmpCId { get; set; }

    public string? EmpCCode { get; set; }

    public string? EmpCName { get; set; }

    public string? EmpCAddress { get; set; }

    public DateOnly? EmpCDate { get; set; }

    public bool? EmpCState { get; set; }

    public string? EmpCNote { get; set; }

    public decimal? EmpId { get; set; }

    public virtual EmployeeTbl? Emp { get; set; }
}
