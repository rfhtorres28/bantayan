using System;
using System.Collections.Generic;

namespace AIR_DR_UtilitySystem.Models;

public partial class ClaimsDrdetail
{
    public string Drno { get; set; } = null!;

    public int Seqno { get; set; }

    public string? Custeference { get; set; }

    public int? Quantity { get; set; }

    public string? Uom { get; set; }

    public string? Description { get; set; }

    public decimal? Unitprice { get; set; }

    public int? Nature { get; set; }

    public string? Remarks { get; set; }

    public string? Csrremarks { get; set; }

    public string? Remarksby { get; set; }

    public string? Remarksstatus { get; set; }

    public DateTime? Ramarksdate { get; set; }

    public string? Accountedto { get; set; }

    public string? Chargeable { get; set; }

    public string? CreaBy { get; set; }

    public DateTime? CreaDt { get; set; }

    public string? ModiBy { get; set; }

    public DateTime? ModiDt { get; set; }

    public string? Stockistransmitted { get; set; }

    public decimal? Stockqtyperoum { get; set; }

    public DateTime? Stockexpirydate { get; set; }

    public decimal? Stockqtyinpcs { get; set; }

    public string? OperationsapproverStatus { get; set; }

    public string? ClaimsapproverStatus { get; set; }
}
