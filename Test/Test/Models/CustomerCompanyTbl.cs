using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class CustomerCompanyTbl
{
    public decimal CustComId { get; set; }

    public string? CustComCode { get; set; }

    public string? CustComName { get; set; }

    public string? CustComPlace { get; set; }

    public string? CustComTime { get; set; }

    public string? CustComMajor { get; set; }

    public bool? CustComState { get; set; }

    public string? CustComNote { get; set; }

    public decimal? CustId { get; set; }

    public virtual CustomerTbl? Cust { get; set; }

    public virtual ICollection<CustomerContractTbl> CustomerContractTbls { get; set; } = new List<CustomerContractTbl>();
}
