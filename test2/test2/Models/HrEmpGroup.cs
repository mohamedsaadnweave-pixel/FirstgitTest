using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrEmpGroup
{
    public int HrempGroupId { get; set; }

    public string? GroupCode { get; set; }

    public string? Name1 { get; set; }

    public string? Name2 { get; set; }

    public int? ParentId { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public byte? GroupType { get; set; }

    public bool? IsManager { get; set; }

    public virtual ICollection<HrEmployee> HrEmployees { get; set; } = new List<HrEmployee>();

    public virtual ICollection<HrEmpGroup> InverseParent { get; set; } = new List<HrEmpGroup>();

    public virtual HrEmpGroup? Parent { get; set; }
}
