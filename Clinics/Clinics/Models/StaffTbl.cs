using System;
using System.Collections.Generic;

namespace Clinics.Models;

public partial class StaffTbl
{
    public int StafId { get; set; }

    public string? StafName { get; set; }

    public string? StafRole { get; set; }

    public string? StafContactInfo { get; set; }

    public int? DepId { get; set; }

    public virtual DepartmentsTbl? Dep { get; set; }
}
