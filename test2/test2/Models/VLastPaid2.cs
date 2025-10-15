using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VLastPaid2
{
    public int? Empid { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public decimal? PaidPrice { get; set; }
}
