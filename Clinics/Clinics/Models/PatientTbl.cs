using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class PatientTbl
{
    public int PatId { get; set; }

    public string? PatName { get; set; }

    public DateTime? PatDateOfbirth { get; set; }

    public string? PatGender { get; set; }

    public string? PatContactInfo { get; set; }

    public string? PatAddress { get; set; }

    public int? InsId { get; set; }

    public virtual ICollection<AppointmentsTbl> AppointmentsTbl { get; set; } = new List<AppointmentsTbl>();

    public virtual ICollection<BillingTbl> BillingTbl { get; set; } = new List<BillingTbl>();

    public virtual InsuranceTbl? Ins { get; set; }

    public virtual ICollection<MedicalRecordsTbl> MedicalRecordsTbl { get; set; } = new List<MedicalRecordsTbl>();
}
