using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class SysRemotBranchesLog
{
    public long LogId { get; set; }

    public string? TableCode { get; set; }

    public int? TableEntityId { get; set; }

    public DateTime? LogTime { get; set; }

    public int? StoreId { get; set; }

    /// <summary>
    /// 1 insert,2 update,3 delete
    /// </summary>
    public byte? LogType { get; set; }

    public int? UserId { get; set; }

    public byte[]? LogTimStamp { get; set; }

    public bool? RemotExecuted { get; set; }

    public bool? IsMasterFile { get; set; }

    public virtual ICollection<SysRemoteBranchesLogDetaile> SysRemoteBranchesLogDetailes { get; set; } = new List<SysRemoteBranchesLogDetaile>();
}
