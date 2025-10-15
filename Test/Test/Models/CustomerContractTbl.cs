using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class CustomerContractTbl
{
    public decimal ContractId { get; set; }

    public string? ContractCode { get; set; }

    public string? ContractName { get; set; }

    public DateOnly? ContractDate { get; set; }

    public DateOnly? ContractSDate { get; set; }

    public DateOnly? ContractEDate { get; set; }

    public decimal? ContractValue { get; set; }

    public int? ContractEmp { get; set; }

    public decimal? ContractEmpValue { get; set; }

    public bool? ContractState { get; set; }

    public string? ContractNote { get; set; }

    public decimal? CostComId { get; set; }

    public decimal? CustId { get; set; }

    public virtual CustomerCompanyTbl? CostCom { get; set; }

    public virtual CustomerTbl? Cust { get; set; }
}
