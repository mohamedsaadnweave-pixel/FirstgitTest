using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VHrAttendAllChangeshift
{
    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public TimeOnly? LogOutTime { get; set; }

    public int? RolId { get; set; }

    public int? DevId { get; set; }

    public string? Ip { get; set; }

    public string? Namedev { get; set; }

    public int? LoginRol { get; set; }

    public int? LogOutRol { get; set; }
}
