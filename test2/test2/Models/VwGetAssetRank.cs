using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VwGetAssetRank
{
    public long? RowRank { get; set; }

    public int AssetId { get; set; }

    public string? AssetCode { get; set; }
}
