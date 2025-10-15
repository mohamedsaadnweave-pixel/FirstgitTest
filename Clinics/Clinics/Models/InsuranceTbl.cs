using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class InsuranceTbl
{
    public int InsId { get; set; }

    public int? ProviderNumber { get; set; }

    public int? PolicyNumber { get; set; }

    public string? CoveregeDetails { get; set; }

    public virtual ICollection<PatientTbl> PatientTbl { get; set; } = new List<PatientTbl>();
}
