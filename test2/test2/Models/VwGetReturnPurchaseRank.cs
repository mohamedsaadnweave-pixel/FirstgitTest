using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VwGetReturnPurchaseRank
{
    public long? RowRank { get; set; }

    public int RetPurchId { get; set; }

    public int? BookId { get; set; }

    public int TrNo { get; set; }
}
