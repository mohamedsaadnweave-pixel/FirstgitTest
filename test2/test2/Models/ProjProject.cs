using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class ProjProject
{
    public int ProjectId { get; set; }

    public int? Aid { get; set; }

    public int? CurrencyId { get; set; }

    public int? CountryId { get; set; }

    public string? ProjectCode { get; set; }

    public string? ProjectName1 { get; set; }

    public string? ProjectName2 { get; set; }

    public string? Description1 { get; set; }

    public string? Description2 { get; set; }

    public string? Remarks { get; set; }

    public int? ParentProjectId { get; set; }

    public int? BuildTypeId { get; set; }

    public int? BuildStatusId { get; set; }

    public decimal? ProjectValue { get; set; }

    public decimal? PaidCapital { get; set; }

    public decimal? RemainExpense { get; set; }

    public decimal? RemainExpensePercent { get; set; }

    public DateTime? ContractDate { get; set; }

    public DateTime? ProjectStartDate { get; set; }

    public DateTime? ProjectExpectedStartDate { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public byte? FundSource { get; set; }

    public decimal? CompanyShare { get; set; }

    public int? BuildDegreeId { get; set; }

    public int? BuildFinishLevelId { get; set; }

    public int? LandId { get; set; }

    public int? CityId { get; set; }

    public int? RegionId { get; set; }

    public int? SubRegionClassId { get; set; }

    public int? ContractTypeId { get; set; }

    public int? LastFloorUnitCount { get; set; }

    public int? FirstFloorUnitCount { get; set; }

    public int? FloorUnitCount { get; set; }

    public int? PostalCodId { get; set; }

    public int? RentCaseId { get; set; }

    public int? CostCenterId1 { get; set; }

    public int? CostCenterId2 { get; set; }

    public int? CostCenterId3 { get; set; }

    public bool? ProjectStopped { get; set; }

    public int? ProjectStoppedbyUserId { get; set; }

    public string? StreetNo { get; set; }

    public string? LandNo { get; set; }

    public int? FloorsCount { get; set; }

    public long? WaterCounter { get; set; }

    public long? ElectricityCounter { get; set; }

    public decimal? Landarea { get; set; }

    public decimal? BuildingArea { get; set; }

    public decimal? LandMeterPrice { get; set; }

    public decimal? BuildingMeterPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? NorthBoundary { get; set; }

    public string? SouthBoundary { get; set; }

    public string? WestBoundary { get; set; }

    public string? EastBoundary { get; set; }

    public decimal? PaidCapitalPercent { get; set; }

    public decimal? ExpectedExpense { get; set; }

    public decimal? ActualExpense { get; set; }

    public decimal? ActualExpensePercent { get; set; }

    public decimal? CompanySharePercent { get; set; }

    public bool? CommissionIsPercent { get; set; }

    public decimal? CommissionValue { get; set; }

    public int? ProjectManagerId { get; set; }

    public decimal? ParkArea { get; set; }

    public decimal? ParkMeterPrice { get; set; }

    public decimal? RoofArea { get; set; }

    public decimal? RoofMeterPrice { get; set; }

    public decimal? GardenArea { get; set; }

    public decimal? GardenMeterPrice { get; set; }

    public decimal? BaseMentArea { get; set; }

    public decimal? BasementMeterPrice { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? CalcAllMeters { get; set; }

    public bool? CanSaleUnits { get; set; }

    public bool? CanRentUnits { get; set; }

    public virtual ICollection<ProjAccount> ProjAccounts { get; set; } = new List<ProjAccount>();

    public virtual ICollection<ProjEstimateItem> ProjEstimateItems { get; set; } = new List<ProjEstimateItem>();

    public virtual ICollection<ProjExpense> ProjExpenses { get; set; } = new List<ProjExpense>();

    public virtual ICollection<ProjFund> ProjFunds { get; set; } = new List<ProjFund>();

    public virtual ICollection<ProjProjDocument> ProjProjDocuments { get; set; } = new List<ProjProjDocument>();

    public virtual ICollection<ProjProjExploitJoin> ProjProjExploitJoins { get; set; } = new List<ProjProjExploitJoin>();

    public virtual ICollection<ProjProjInsurance> ProjProjInsurances { get; set; } = new List<ProjProjInsurance>();

    public virtual ICollection<ProjProjOccupTypeJoin> ProjProjOccupTypeJoins { get; set; } = new List<ProjProjOccupTypeJoin>();

    public virtual ICollection<ProjProjOwnerJoin> ProjProjOwnerJoins { get; set; } = new List<ProjProjOwnerJoin>();

    public virtual ICollection<ProjProjParkingJoin> ProjProjParkingJoins { get; set; } = new List<ProjProjParkingJoin>();

    public virtual ICollection<ProjProjPermitActivityJoin> ProjProjPermitActivityJoins { get; set; } = new List<ProjProjPermitActivityJoin>();

    public virtual ICollection<ProjProjPerspectiveJoin> ProjProjPerspectiveJoins { get; set; } = new List<ProjProjPerspectiveJoin>();

    public virtual ICollection<ProjProjPicture> ProjProjPictures { get; set; } = new List<ProjProjPicture>();

    public virtual ICollection<ProjProjUnit> ProjProjUnits { get; set; } = new List<ProjProjUnit>();

    public virtual ICollection<ProjProjectItemsJoin> ProjProjectItemsJoins { get; set; } = new List<ProjProjectItemsJoin>();

    public virtual ICollection<ProjRealItem> ProjRealItems { get; set; } = new List<ProjRealItem>();
}
