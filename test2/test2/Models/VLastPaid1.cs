using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VLastPaid1
{
    public int? EmpId { get; set; }

    public decimal? PaidPrice { get; set; }

    public DateOnly? CreatedAt { get; set; }
}
