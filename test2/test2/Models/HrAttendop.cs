using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrAttendop
{
    public int Id { get; set; }

    public int? Code { get; set; }

    public string? Name { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? Timeat { get; set; }

    public int? Mode { get; set; }

    public int? DevId { get; set; }
}
