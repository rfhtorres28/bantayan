using System;
using System.Collections.Generic;

namespace AIR_DR_UtilitySystem.Models;

public partial class ClaimsDrmaster
{
    public string Drno { get; set; } = null!;

    public DateTime? Drdate { get; set; }

    public string? Brancode { get; set; }

    public string? Location { get; set; }

    public string? Referenceno { get; set; }

    public DateTime? Referencedate { get; set; }

    public string? Transactiontype { get; set; }

    public string? Isroro { get; set; }

    public string? Plateno { get; set; }

    public string? Customercode { get; set; }

    public string? Customername { get; set; }

    public string? Customeraddress { get; set; }

    public string? Consigneecode { get; set; }

    public string? Consigneename { get; set; }

    public string? Consigneeaddress { get; set; }

    public string? Cargomode { get; set; }

    public string? Vanno { get; set; }

    public string? Sealno { get; set; }

    public string? Vsssreference { get; set; }

    public DateTime? Incidentdate { get; set; }

    public DateTime? Pickupdate { get; set; }

    public DateTime? Strippeddate { get; set; }

    public DateTime? Csrduedate { get; set; }

    public DateTime? Deliverydate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? Whereabouts { get; set; }

    public string? Subconcode { get; set; }

    public string? Subconname { get; set; }

    public string? Attestedby { get; set; }

    public string? Liabilityconfby { get; set; }

    public string? Reviewedby { get; set; }

    public string? Remarks { get; set; }

    public string? Processby { get; set; }

    public string? Status { get; set; }

    public string? Importno { get; set; }

    public string? Isposted { get; set; }

    public string? AcknowledgeBy { get; set; }

    public DateTime? AcknowledgeDt { get; set; }

    public string? CreaBy { get; set; }

    public DateTime? CreaDt { get; set; }

    public string? ModiBy { get; set; }

    public DateTime? ModiDt { get; set; }

    public DateTime? Investigationdate { get; set; }

    public string? Clnno { get; set; }

    public string? Ibclnno { get; set; }

    public DateTime? Clndate { get; set; }

    public DateTime? Ibclndate { get; set; }

    public string? Claimdescription { get; set; }

    public string? Arrangement { get; set; }

    public string? Isclaimable { get; set; }

    public decimal? Amount { get; set; }

    public string? Tsarno { get; set; }

    public string? Investigationdetails { get; set; }

    public string? InvmodiBy { get; set; }

    public DateTime? InvmodiDt { get; set; }

    public string? AdjudicatedBy { get; set; }

    public DateTime? AdjudicatedDt { get; set; }

    public string? Isadjudicated { get; set; }

    public string? Adjudicationremarks { get; set; }

    public string? Orno { get; set; }

    public DateTime? Ordate { get; set; }

    public decimal? Oramount { get; set; }

    public string? Sapreference { get; set; }

    public string? Stockistransmitted { get; set; }

    public DateTime? Stockistransmitteddate { get; set; }

    public string? Operationsapprover { get; set; }

    public string? OperationsapproverIsemail { get; set; }

    public DateTime? OperationsapproverEmaildate { get; set; }

    public string? Claimsapprover { get; set; }

    public string? ClaimsapproverIsemail { get; set; }

    public DateTime? ClaimsapproverEmaildate { get; set; }
}
