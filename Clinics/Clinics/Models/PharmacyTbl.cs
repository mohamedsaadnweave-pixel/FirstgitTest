using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class PharmacyTbl
{
    public int MedicionId { get; set; }

    public string? MedicionName { get; set; }

    public decimal? MedicionQuantity { get; set; }

    public DateOnly? ExpiryDate { get; set; }
}
