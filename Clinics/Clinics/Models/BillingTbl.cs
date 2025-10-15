using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class BillingTbl
{
    public int BilId { get; set; }

    public DateOnly? BilDate { get; set; }

    public TimeOnly? BilTime { get; set; }

    public decimal? BilAmount { get; set; }

    public double? BilStatus { get; set; }

    public int? PatId { get; set; }

    public virtual PatientTbl? Pat { get; set; }
}
