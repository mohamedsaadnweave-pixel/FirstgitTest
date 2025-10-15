using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class CustomerTbl
{
    public decimal CustId { get; set; }

    public string? CustCode { get; set; }

    public string? CustName { get; set; }

    public string? CustMobile { get; set; }

    public string? CustPhone { get; set; }

    public string? CustFax { get; set; }

    public string? CustEmail { get; set; }

    public string? CustAddress { get; set; }

    public bool? CustState { get; set; }

    public string? CustNote { get; set; }

    public decimal? CompanyId { get; set; }

    public virtual CompanyTbl? Company { get; set; }

    public virtual ICollection<CustomerCompanyTbl> CustomerCompanyTbls { get; set; } = new List<CustomerCompanyTbl>();

    public virtual ICollection<CustomerContractTbl> CustomerContractTbls { get; set; } = new List<CustomerContractTbl>();

    public virtual ICollection<InvoiceTbl> InvoiceTbls { get; set; } = new List<InvoiceTbl>();
}
