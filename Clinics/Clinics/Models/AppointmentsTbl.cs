using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class AppointmentsTbl
{
    public int AppoId { get; set; }

    public DateOnly? AppoDate { get; set; }

    public TimeOnly? AppoTime { get; set; }

    public double? AppoStatus { get; set; }

    public int? PatId { get; set; }

    public int? DorId { get; set; }

    public virtual DoctorsTbl? Dor { get; set; }

    public virtual PatientTbl? Pat { get; set; }
}
