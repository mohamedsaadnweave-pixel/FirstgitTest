using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VHrAttendLogin
{
    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public DateOnly? ActualLoginDate { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public int? RolId { get; set; }

    public string? Moderol { get; set; }

    public decimal? Countleate { get; set; }

    public decimal? Countearly { get; set; }
}
