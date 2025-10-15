using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VwGetVendorsRank
{
    public long? RowRank { get; set; }

    public int VendorId { get; set; }

    public string VendorCode { get; set; } = null!;
}
