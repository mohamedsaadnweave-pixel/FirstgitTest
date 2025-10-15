using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class DepartmentsTbl
{
    public int DepId { get; set; }

    public string? DepName { get; set; }

    public string? DepLocation { get; set; }

    public virtual ICollection<DoctorsTbl> DoctorsTbl { get; set; } = new List<DoctorsTbl>();

    public virtual ICollection<StaffTbl> StaffTbl { get; set; } = new List<StaffTbl>();
}
