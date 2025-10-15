using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class InvoiceTbl
{
    public decimal InvId { get; set; }

    public string? InvCode { get; set; }

    public DateOnly? InvDate { get; set; }

    public TimeOnly? InvTime { get; set; }

    public decimal? InvPrice { get; set; }

    public decimal? InvDiscount { get; set; }

    public decimal? InvTotal { get; set; }

    public bool? InvState { get; set; }

    public string? InvNote { get; set; }

    public decimal? CustId { get; set; }

    public decimal? ContractId { get; set; }

    public virtual CustomerTbl? Cust { get; set; }

    public virtual ICollection<CustomerBillTbl> CustomerBillTbls { get; set; } = new List<CustomerBillTbl>();
}
