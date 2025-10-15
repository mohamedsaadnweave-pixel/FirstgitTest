using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class CalAccountDimension1
{
    public int AccDimId1 { get; set; }

    public int? DimensionCode { get; set; }

    public string? DimensionNameA { get; set; }

    public string? DimensionNameE { get; set; }

    public int? MainDimensionId { get; set; }

    public int? DimensionLevel { get; set; }

    public byte? DimensionCategory { get; set; }

    public byte? DimensionType { get; set; }

    public byte? CashFlowList { get; set; }

    public int? Aid { get; set; }

    public int? AccountId { get; set; }

    public int? CurrencyId { get; set; }

    public string? FunctionDescA { get; set; }

    public string? FunctionDescE { get; set; }

    public decimal? PreviousBalance { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? RemarksA { get; set; }

    public string? RemarksE { get; set; }

    public int? Parent { get; set; }

    public int? MonthlybalanceId { get; set; }

    public byte? JopDesc { get; set; }

    public int? BoxId { get; set; }

    public int? AccCostCenterId { get; set; }

    public decimal? OpenningBalanceDepit { get; set; }

    public decimal? OpenningBalanceCredit { get; set; }

    public decimal? DimensionCurrTrancDepit { get; set; }

    public decimal? DimensionCurrTrancCredit { get; set; }

    public decimal? DimensionTotalDebit { get; set; }

    public decimal? DimensionTotaCredit { get; set; }

    public decimal? BalanceDebitLocal { get; set; }

    public decimal? BalanceCreditLocal { get; set; }

    public decimal? OpenningBalanceDepitCurncy { get; set; }

    public decimal? OpenningBalanceCreditCurncy { get; set; }

    public decimal? DimensionCurrTrancDepitCurncy { get; set; }

    public decimal? DimensionCurrTrancCreditCurncy { get; set; }

    public decimal? DimensionTotalDebitCurncy { get; set; }

    public decimal? DimensionTotaCreditCurncy { get; set; }

    public decimal? BalanceDebitCurncy { get; set; }

    public decimal? BalanceCreditCurncy { get; set; }
}
