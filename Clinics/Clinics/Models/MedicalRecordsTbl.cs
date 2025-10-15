using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class MedicalRecordsTbl
{
    public int MedReId { get; set; }

    public string? MedReTreatment { get; set; }

    public string? Diagnosis { get; set; }

    public DateOnly? MedReDate { get; set; }

    public TimeOnly? MedReTime { get; set; }

    public int? PatId { get; set; }

    public int? DorId { get; set; }

    public virtual DoctorsTbl? Dor { get; set; }

    public virtual PatientTbl? Pat { get; set; }
}
