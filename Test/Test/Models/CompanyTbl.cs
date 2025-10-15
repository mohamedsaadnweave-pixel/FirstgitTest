using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class CompanyTbl
{
    public decimal CompanyId { get; set; }

    public string? CompanyCode { get; set; }

    public string? CompanyName { get; set; }

    public string? CompanyTitel { get; set; }

    public string? CompanyAddress { get; set; }

    public string? CompanyMobile { get; set; }

    public string? CompanyPhone { get; set; }

    public string? CompanyFax { get; set; }

    public string? CompanyNote { get; set; }

    public string? CompanyEmail { get; set; }

    public bool? CompanyState { get; set; }

    public virtual ICollection<CustomerTbl> CustomerTbls { get; set; } = new List<CustomerTbl>();

    public virtual ICollection<EmployeeMapTbl> EmployeeMapTbls { get; set; } = new List<EmployeeMapTbl>();

    public virtual ICollection<EmployeeStateTbl> EmployeeStateTbls { get; set; } = new List<EmployeeStateTbl>();

    public virtual ICollection<EmployeeTbl> EmployeeTbls { get; set; } = new List<EmployeeTbl>();

    public virtual ICollection<UsersTbl> UsersTbls { get; set; } = new List<UsersTbl>();
}
