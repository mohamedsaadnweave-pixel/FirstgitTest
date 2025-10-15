using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class ProjProjUnitService
{
    public int ProjUnitServiceId { get; set; }

    public int? UnitServId { get; set; }

    public int? ProjUnitId { get; set; }

    public byte? PeriodType { get; set; }

    public byte? PeriodRepeat { get; set; }

    public decimal? ServiceValue { get; set; }

    public int? ReservId { get; set; }

    public bool? PerUnitOrMeter { get; set; }

    public decimal? MeterCount { get; set; }

    public decimal? TotalServiceValue { get; set; }

    public string? Remarks { get; set; }

    public bool? Installed { get; set; }

    public int? UnitConcessionId { get; set; }

    public int? UnitReplacId { get; set; }

    public virtual ProjProjUnit? ProjUnit { get; set; }

    public virtual ProjUnitReservation? Reserv { get; set; }

    public virtual ProjUnitConcession? UnitConcession { get; set; }

    public virtual ProjUnitReplacement? UnitReplac { get; set; }

    public virtual CodUnitService? UnitServ { get; set; }
}
