using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class CalAccountChart
{
    public int AccountId { get; set; }

    public long? AccountCode { get; set; }

    public string? AccountNameA { get; set; }

    public string? AccountNameE { get; set; }

    public int? MainAccountId { get; set; }

    public int? AccountLevel { get; set; }

    public byte? AccountType { get; set; }

    public byte? AccountNature { get; set; }

    public byte? AccountGroup { get; set; }

    public byte? AccCashFlow { get; set; }

    public bool? CalcMethod { get; set; }

    public int? CurrencyId { get; set; }

    public int? Aid { get; set; }

    public int? AccBulkAccount { get; set; }

    public int? AccountCategory { get; set; }

    public bool? CostCentersDistribute { get; set; }

    public bool? CurrencyReevaluation { get; set; }

    public bool? AccountStopped { get; set; }

    public string? RemarksA { get; set; }

    public string? RemarksE { get; set; }

    public decimal? OpenningBalanceDepit { get; set; }

    public decimal? OpenningBalanceCredit { get; set; }

    public decimal? AccCurrTrancDepit { get; set; }

    public decimal? AccCurrTrancCredit { get; set; }

    public decimal? AccTotalDebit { get; set; }

    public decimal? AccTotaCredit { get; set; }

    public decimal? BalanceDebitLocal { get; set; }

    public decimal? BalanceCreditLocal { get; set; }

    public decimal? OpenningBalanceDepitCurncy { get; set; }

    public decimal? OpenningBalanceCreditCurncy { get; set; }

    public decimal? AccCurrTrancDepitCurncy { get; set; }

    public decimal? AccCurrTrancCreditCurncy { get; set; }

    public decimal? AccTotalDebitCurncy { get; set; }

    public decimal? AccTotaCreditCurncy { get; set; }

    public decimal? BalanceDebitCurncy { get; set; }

    public decimal? BalanceCreditCurncy { get; set; }

    public decimal? AccApproxim { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public byte? CostCenterOption { get; set; }

    public byte[]? LastUpdateTime { get; set; }

    public bool? IsServerEntity { get; set; }

    public int? MainServerId { get; set; }

    public int? StoreId { get; set; }

    public int? AccountCatId { get; set; }

    public int? AccountClassId { get; set; }

    public int? AccDimId1 { get; set; }

    public int? AccDimId2 { get; set; }

    public int? AccDimId3 { get; set; }

    public bool? StoreIdIsMust { get; set; }

    public bool? AccDimId1IsMust { get; set; }

    public bool? AccDimId2IsMust { get; set; }

    public bool? AccDimId3IsMust { get; set; }

    public virtual SysAnalyticalCode? AidNavigation { get; set; }

    public virtual ICollection<CalAccChrtDailyAssist> CalAccChrtDailyAssists { get; set; } = new List<CalAccChrtDailyAssist>();

    public virtual ICollection<CalAccountClaasiJoin> CalAccountClaasiJoins { get; set; } = new List<CalAccountClaasiJoin>();

    public virtual ICollection<CalAccountUser> CalAccountUsers { get; set; } = new List<CalAccountUser>();

    public virtual ICollection<CalCostCenterAccount> CalCostCenterAccounts { get; set; } = new List<CalCostCenterAccount>();

    public virtual ICollection<CalEmpAccount> CalEmpAccounts { get; set; } = new List<CalEmpAccount>();

    public virtual ICollection<CalJurnalDetail> CalJurnalDetails { get; set; } = new List<CalJurnalDetail>();

    public virtual ICollection<CodDailyAssistance> CodDailyAssistances { get; set; } = new List<CodDailyAssistance>();

    public virtual ICollection<StockPortfolioAccount> StockPortfolioAccounts { get; set; } = new List<StockPortfolioAccount>();
}
