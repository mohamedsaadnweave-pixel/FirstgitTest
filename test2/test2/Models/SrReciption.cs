using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class SrReciption
{
    public int ReciptionId { get; set; }

    public int? StoreId { get; set; }

    public int? TrNo { get; set; }

    public DateTime? TrDate { get; set; }

    public int? CustId { get; set; }

    public int? ItemCardId { get; set; }

    public int? Vid { get; set; }

    public decimal? MileAge { get; set; }

    public string? Address { get; set; }

    public string? Remarks { get; set; }

    public int? RecevedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public int? ShiftId { get; set; }

    public virtual ICollection<SrJobOrder> SrJobOrders { get; set; } = new List<SrJobOrder>();

    public virtual ICollection<SrReceptionImage> SrReceptionImages { get; set; } = new List<SrReceptionImage>();

    public virtual ICollection<SrReciptionDetail> SrReciptionDetails { get; set; } = new List<SrReciptionDetail>();
}
