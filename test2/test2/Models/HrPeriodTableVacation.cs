using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrPeriodTableVacation
{
    public int PeriodVacatId { get; set; }

    public int? PeriodTableId { get; set; }

    public DateTime? VacationDate { get; set; }

    public string? Name1 { get; set; }

    public string? Name2 { get; set; }

    public virtual HrPeriodsTable? PeriodTable { get; set; }
}
