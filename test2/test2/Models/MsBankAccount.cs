using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class MsBankAccount
{
    public int AccountId { get; set; }

    public string? AcountCode { get; set; }

    public string? AcounntNameA { get; set; }

    public string? AcounntNameE { get; set; }

    public virtual ICollection<MsBoxCurrency> MsBoxCurrencies { get; set; } = new List<MsBoxCurrency>();
}
