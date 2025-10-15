using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrSalaryIssueDetail
{
    public int SalaryIssuDetailId { get; set; }

    public int? SalaryIssuDocId { get; set; }

    public int? SalaryTypId { get; set; }

    public decimal? ElementCount { get; set; }

    public string? ElementCountDesc { get; set; }

    public decimal? ElementUnitValue { get; set; }

    public decimal? AddValue { get; set; }

    public decimal? DeductValue { get; set; }

    public decimal? OtherValue { get; set; }

    public int? DebitAccountId { get; set; }

    public int? CreditAccountId { get; set; }

    public int? DebitCostcenterId { get; set; }

    public int? CreditCostCenterId { get; set; }

    public int? DebitEmpAccountId { get; set; }

    public int? CreditEmpAccountId { get; set; }

    public int? StoreIdDim { get; set; }

    public int? AccDimId1 { get; set; }

    public int? AccDimId2 { get; set; }

    public int? AccDimId3 { get; set; }

    public virtual HrSalaryIssueDoc? SalaryIssuDoc { get; set; }
}
