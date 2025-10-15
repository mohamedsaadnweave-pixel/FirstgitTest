using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VwGetCustomersRank
{
    public long? RowRank { get; set; }

    public int CustomerId { get; set; }

    public string CustomerCode { get; set; } = null!;
}
