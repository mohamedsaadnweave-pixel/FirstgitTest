using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class InventoryTbl
{
    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public decimal? ItemQuantity { get; set; }

    public DateOnly? ItemExpiryDate { get; set; }
}
