using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class MaritalBonasTbl
{
    public decimal MBonasId { get; set; }

    public string? MBonasCode { get; set; }

    public string? MBonasName { get; set; }

    public decimal? MBonas { get; set; }

    public bool? MBonasState { get; set; }

    public string? MBonasNote { get; set; }

    public virtual ICollection<EmployeeMapTbl> EmployeeMapTbls { get; set; } = new List<EmployeeMapTbl>();
}
