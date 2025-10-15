using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class EmpAttendDayTbl
{
    public decimal EmpAttDId { get; set; }

    public string? EmpAttDCode { get; set; }

    public DateOnly? EmpAttDDate { get; set; }

    public string? EmpAttDDay { get; set; }

    public bool? EmpAttDState { get; set; }

    public string? EmpAttDNote { get; set; }

    public decimal? EmpAttMId { get; set; }

    public virtual EmpAttendMonthTbl? EmpAttM { get; set; }

    public virtual ICollection<EmpAttendTbl> EmpAttendTbls { get; set; } = new List<EmpAttendTbl>();
}
