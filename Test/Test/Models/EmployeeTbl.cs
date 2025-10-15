using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmployeeTbl
{
    public decimal EmpId { get; set; }

    public decimal? EmpCode { get; set; }

    public string? EmpFName { get; set; }

    public string? EmpLName { get; set; }

    public string? EmpNationId { get; set; }

    public DateOnly? EmpBDate { get; set; }

    public int? EmpEge { get; set; }

    public int? EmpGender { get; set; }

    public string? EmpAddress { get; set; }

    public string? EmpPhone { get; set; }

    public string? EmpMobile { get; set; }

    public string? EmpMarital { get; set; }

    public bool? EmpState { get; set; }

    public decimal? EmpSId { get; set; }

    public decimal? EmpMId { get; set; }

    public decimal? CompanyId { get; set; }

    public virtual CompanyTbl? Company { get; set; }

    public virtual ICollection<EmpAttendTbl> EmpAttendTbls { get; set; } = new List<EmpAttendTbl>();

    public virtual EmployeeMapTbl? EmpM { get; set; }

    public virtual ICollection<EmpMonthSalaryTbl> EmpMonthSalaryTbls { get; set; } = new List<EmpMonthSalaryTbl>();

    public virtual ICollection<EmpRetimentTbl> EmpRetimentTbls { get; set; } = new List<EmpRetimentTbl>();

    public virtual EmployeeStateTbl? EmpS { get; set; }

    public virtual ICollection<EmpSocialTbl> EmpSocialTbls { get; set; } = new List<EmpSocialTbl>();

    public virtual ICollection<EmployeeCertificateTbl> EmployeeCertificateTbls { get; set; } = new List<EmployeeCertificateTbl>();

    public virtual ICollection<EmployeeExpriansTbl> EmployeeExpriansTbls { get; set; } = new List<EmployeeExpriansTbl>();

    public virtual ICollection<EmployeeeFileTbl> EmployeeeFileTbls { get; set; } = new List<EmployeeeFileTbl>();
}
