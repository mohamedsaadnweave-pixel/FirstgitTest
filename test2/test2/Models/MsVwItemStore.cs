using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class MsVwItemStore
{
    public string StoreCode { get; set; } = null!;

    public string? StoreDescA { get; set; }

    public string? StoreDescE { get; set; }

    public int StoreId { get; set; }

    public int ItemCardId { get; set; }
}
