using System;
using System.Collections.Generic;

namespace Test.Models;

public partial class UsersTbl
{
    public decimal UserId { get; set; }

    public string? UserCode { get; set; }

    public string? UserName { get; set; }

    public string? UserPassword { get; set; }

    public decimal? UserTId { get; set; }

    public bool? UserState { get; set; }

    public string? UserNote { get; set; }

    public decimal? CompanyId { get; set; }

    public virtual CompanyTbl? Company { get; set; }

    public virtual UserTypeTbl? UserT { get; set; }
}
