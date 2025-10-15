using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class Vhrattendtest
{
    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? LogInTime { get; set; }

    public TimeOnly? LogOutTime { get; set; }
}
