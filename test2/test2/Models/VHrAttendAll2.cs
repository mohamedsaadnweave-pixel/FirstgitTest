using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VHrAttendAll2
{
    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public TimeOnly? LogOutTime { get; set; }

    public decimal? Countleate { get; set; }

    public decimal? Countearlypure { get; set; }

    public decimal? Countovertim { get; set; }

    public decimal? Countearly { get; set; }

    public int? RolId { get; set; }
}
