using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class MsKeeperBankDetail
{
    public int KeeperDetailId { get; set; }

    public int? KeeperId { get; set; }

    public int? RectId { get; set; }

    public bool? IsCollected { get; set; }

    public DateTime? CollectDate { get; set; }

    public bool? IsReturned { get; set; }

    public DateTime? ReturnDate { get; set; }

    public string? Remarks { get; set; }

    public bool? IsTransferred { get; set; }

    public DateTime? TransferredAte { get; set; }

    public int? StoreIdDim { get; set; }

    public int? AccDimId1 { get; set; }

    public int? AccDimId2 { get; set; }

    public int? AccDimId3 { get; set; }

    public virtual MsKeeperBank? Keeper { get; set; }
}
