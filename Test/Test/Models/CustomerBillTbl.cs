using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class CustomerBillTbl
{
    public decimal BillId { get; set; }

    public string? BillCode { get; set; }

    public string? BillTixt { get; set; }

    public DateOnly? BillDate { get; set; }

    public TimeOnly? BillTime { get; set; }

    public decimal? BillPrice { get; set; }

    public bool? BillState { get; set; }

    public string? BillNote { get; set; }

    public decimal? InvId { get; set; }

    public virtual InvoiceTbl? Inv { get; set; }
}
