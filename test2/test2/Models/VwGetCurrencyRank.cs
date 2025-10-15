using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class VwGetCurrencyRank
{
    public long? RowRank { get; set; }

    public int CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = null!;
}
