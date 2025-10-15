using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class WorkForcQueue
{
    public int Id { get; set; }

    public string? PassportNo { get; set; }

    public DateOnly? Dateat { get; set; }

    public TimeOnly? Timeat { get; set; }

    public int? Rolnum { get; set; }

    public int? Seasonid { get; set; }

    public int? WfpassPortId { get; set; }
}
