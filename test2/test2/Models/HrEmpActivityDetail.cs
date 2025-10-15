using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrEmpActivityDetail
{
    public int EmpActivityDetailId { get; set; }

    public int? EmpActivityId { get; set; }

    public int? EmpId { get; set; }

    public virtual HrEmpActivity? EmpActivity { get; set; }

    public virtual ICollection<HrActivityDetailElement> HrActivityDetailElements { get; set; } = new List<HrActivityDetailElement>();
}
