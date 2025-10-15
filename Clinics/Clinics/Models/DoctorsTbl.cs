using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class DoctorsTbl
{
    public int DorId { get; set; }

    public string? DorName { get; set; }

    public string? DorSpecialization { get; set; }

    public string? DorContactInfo { get; set; }

    public string? DorAddress { get; set; }

    public int? DepId { get; set; }

    public virtual ICollection<AppointmentsTbl> AppointmentsTbl { get; set; } = new List<AppointmentsTbl>();

    public virtual DepartmentsTbl? Dep { get; set; }

    public virtual ICollection<MedicalRecordsTbl> MedicalRecordsTbl { get; set; } = new List<MedicalRecordsTbl>();
}
