using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VHrAttend2
{
    public DateOnly? ActualDate { get; set; }

    public string? EmpCode { get; set; }

    public string? EmpName { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public TimeOnly? LogOutTime { get; set; }

    public bool? DayType { get; set; }

    public string? ShiftName { get; set; }

    public string ShiftDay { get; set; } = null!;

    public string? Ip { get; set; }

    public string? Namedev { get; set; }
}
