using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class UserTypeTbl
{
    public decimal UserTId { get; set; }

    public string? UserTCode { get; set; }

    public string? UserTName { get; set; }

    public bool? UserTState { get; set; }

    public string? UserTNote { get; set; }

    public virtual ICollection<UsersTbl> UsersTbls { get; set; } = new List<UsersTbl>();
}
