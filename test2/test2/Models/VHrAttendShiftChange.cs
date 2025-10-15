using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VHrAttendShiftChange
{
    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public TimeOnly? LogOutTime { get; set; }

    public int? LoginRol { get; set; }

    public int? LogOutRol { get; set; }
}
