using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpAttendMonthTbl
{
    public decimal EmpAttMId { get; set; }

    public string? EmpAttMCode { get; set; }

    public string? EmpAttMName { get; set; }

    public DateOnly? EmpAttMDate { get; set; }

    public decimal? EmpAttMMonth { get; set; }

    public bool? EmpAttMState { get; set; }

    public string? EmpAttMNote { get; set; }

    public int? EmpAttMDayCount { get; set; }

    public virtual ICollection<EmpAttendDayTbl> EmpAttendDayTbls { get; set; } = new List<EmpAttendDayTbl>();
}
