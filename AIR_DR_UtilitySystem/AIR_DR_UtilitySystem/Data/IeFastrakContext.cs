using System;
using System.Collections.Generic;
using AIR_DR_UtilitySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AIR_DR_UtilitySystem.Data;

public partial class IeFastrakContext : DbContext
{
    public IeFastrakContext()
    {
    }

    public IeFastrakContext(DbContextOptions<IeFastrakContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<ClaimsDrdetail> ClaimsDrdetails { get; set; }

    public virtual DbSet<ClaimsDrmaster> ClaimsDrmasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=150.200.19.209;Database=ieFastrak;User Id=tmsuser;Password=tmspass!;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId)
                .HasName("APP_USERS_x")
                .IsClustered(false);

            entity.ToTable("APP_USERS", tb =>
                {
                    tb.HasTrigger("TRGR_APP_USERSDelete");
                    tb.HasTrigger("TRGR_APP_USERSInsert");
                    tb.HasTrigger("TRGR_APP_USERSUpdate");
                });

            entity.Property(e => e.UserId)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("user_id");
            entity.Property(e => e.LoginDate)
                .HasColumnType("datetime")
                .HasColumnName("login_date");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PictureFile).HasColumnType("image");
            entity.Property(e => e.PictureFileDate).HasColumnType("datetime");
            entity.Property(e => e.PictureType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SapPassword)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("sap_password");
            entity.Property(e => e.SapUserid)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("sap_userid");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.Tenure).HasColumnName("tenure");
            entity.Property(e => e.Tmsuserid).HasColumnName("tmsuserid");
            entity.Property(e => e.UserConnect)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("user_connect");
            entity.Property(e => e.UserDate)
                .HasColumnType("datetime")
                .HasColumnName("user_date");
            entity.Property(e => e.UserDescription)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("user_description");
            entity.Property(e => e.UserHost)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user_host");
            entity.Property(e => e.UserIpaddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user_ipaddress");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user_name");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("user_password");
            entity.Property(e => e.UserType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("user_type");
        });

        modelBuilder.Entity<ClaimsDrdetail>(entity =>
        {
            entity.HasKey(e => new { e.Drno, e.Seqno });

            entity.ToTable("claims_DRDetail");

            entity.Property(e => e.Drno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRNO");
            entity.Property(e => e.Seqno).HasColumnName("SEQNO");
            entity.Property(e => e.Accountedto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ACCOUNTEDTO");
            entity.Property(e => e.Chargeable)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CHARGEABLE");
            entity.Property(e => e.ClaimsapproverStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("O")
                .IsFixedLength()
                .HasColumnName("CLAIMSAPPROVER_STATUS");
            entity.Property(e => e.CreaBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CREA_BY");
            entity.Property(e => e.CreaDt)
                .HasColumnType("datetime")
                .HasColumnName("CREA_DT");
            entity.Property(e => e.Csrremarks)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CSRREMARKS");
            entity.Property(e => e.Custeference)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CUSTEFERENCE");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.ModiBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODI_BY");
            entity.Property(e => e.ModiDt)
                .HasColumnType("datetime")
                .HasColumnName("MODI_DT");
            entity.Property(e => e.Nature).HasColumnName("NATURE");
            entity.Property(e => e.OperationsapproverStatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("O")
                .IsFixedLength()
                .HasColumnName("OPERATIONSAPPROVER_STATUS");
            entity.Property(e => e.Quantity).HasColumnName("QUANTITY");
            entity.Property(e => e.Ramarksdate)
                .HasColumnType("datetime")
                .HasColumnName("RAMARKSDATE");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Remarksby)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARKSBY");
            entity.Property(e => e.Remarksstatus)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("REMARKSSTATUS");
            entity.Property(e => e.Stockexpirydate)
                .HasColumnType("datetime")
                .HasColumnName("STOCKEXPIRYDATE");
            entity.Property(e => e.Stockistransmitted)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKISTRANSMITTED");
            entity.Property(e => e.Stockqtyinpcs)
                .HasColumnType("decimal(20, 6)")
                .HasColumnName("STOCKQTYINPCS");
            entity.Property(e => e.Stockqtyperoum)
                .HasColumnType("decimal(20, 6)")
                .HasColumnName("STOCKQTYPEROUM");
            entity.Property(e => e.Unitprice)
                .HasColumnType("money")
                .HasColumnName("UNITPRICE");
            entity.Property(e => e.Uom)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("UOM");
        });

        modelBuilder.Entity<ClaimsDrmaster>(entity =>
        {
            entity.HasKey(e => e.Drno);

            entity.ToTable("claims_DRMaster");

            entity.Property(e => e.Drno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DRNO");
            entity.Property(e => e.AcknowledgeBy)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("ACKNOWLEDGE_BY");
            entity.Property(e => e.AcknowledgeDt)
                .HasColumnType("datetime")
                .HasColumnName("ACKNOWLEDGE_DT");
            entity.Property(e => e.AdjudicatedBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ADJUDICATED_BY");
            entity.Property(e => e.AdjudicatedDt)
                .HasColumnType("datetime")
                .HasColumnName("ADJUDICATED_DT");
            entity.Property(e => e.Adjudicationremarks)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ADJUDICATIONREMARKS");
            entity.Property(e => e.Amount)
                .HasColumnType("money")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.Arrangement)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ARRANGEMENT");
            entity.Property(e => e.Attestedby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ATTESTEDBY");
            entity.Property(e => e.Brancode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCODE");
            entity.Property(e => e.Cargomode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARGOMODE");
            entity.Property(e => e.Claimdescription)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CLAIMDESCRIPTION");
            entity.Property(e => e.Claimsapprover)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLAIMSAPPROVER");
            entity.Property(e => e.ClaimsapproverEmaildate)
                .HasColumnType("datetime")
                .HasColumnName("CLAIMSAPPROVER_EMAILDATE");
            entity.Property(e => e.ClaimsapproverIsemail)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("CLAIMSAPPROVER_ISEMAIL");
            entity.Property(e => e.Clndate)
                .HasColumnType("datetime")
                .HasColumnName("CLNDATE");
            entity.Property(e => e.Clnno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CLNNO");
            entity.Property(e => e.Consigneeaddress)
                .HasMaxLength(160)
                .IsUnicode(false)
                .HasColumnName("CONSIGNEEADDRESS");
            entity.Property(e => e.Consigneecode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CONSIGNEECODE");
            entity.Property(e => e.Consigneename)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CONSIGNEENAME");
            entity.Property(e => e.CreaBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CREA_BY");
            entity.Property(e => e.CreaDt)
                .HasColumnType("datetime")
                .HasColumnName("CREA_DT");
            entity.Property(e => e.Csrduedate)
                .HasColumnType("datetime")
                .HasColumnName("CSRDUEDATE");
            entity.Property(e => e.Customeraddress)
                .HasMaxLength(160)
                .IsUnicode(false)
                .HasColumnName("CUSTOMERADDRESS");
            entity.Property(e => e.Customercode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CUSTOMERCODE");
            entity.Property(e => e.Customername)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("CUSTOMERNAME");
            entity.Property(e => e.Deliverydate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVERYDATE");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DESTINATION");
            entity.Property(e => e.Drdate)
                .HasColumnType("datetime")
                .HasColumnName("DRDATE");
            entity.Property(e => e.Ibclndate)
                .HasColumnType("datetime")
                .HasColumnName("IBCLNDATE");
            entity.Property(e => e.Ibclnno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IBCLNNO");
            entity.Property(e => e.Importno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IMPORTNO");
            entity.Property(e => e.Incidentdate)
                .HasColumnType("datetime")
                .HasColumnName("INCIDENTDATE");
            entity.Property(e => e.Investigationdate)
                .HasColumnType("datetime")
                .HasColumnName("INVESTIGATIONDATE");
            entity.Property(e => e.Investigationdetails)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("INVESTIGATIONDETAILS");
            entity.Property(e => e.InvmodiBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("INVMODI_BY");
            entity.Property(e => e.InvmodiDt)
                .HasColumnType("datetime")
                .HasColumnName("INVMODI_DT");
            entity.Property(e => e.Isadjudicated)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("N")
                .IsFixedLength()
                .HasColumnName("ISADJUDICATED");
            entity.Property(e => e.Isclaimable)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISCLAIMABLE");
            entity.Property(e => e.Isposted)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("N")
                .HasColumnName("ISPOSTED");
            entity.Property(e => e.Isroro)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISRORO");
            entity.Property(e => e.Liabilityconfby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LIABILITYCONFBY");
            entity.Property(e => e.Location)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LOCATION");
            entity.Property(e => e.ModiBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MODI_BY");
            entity.Property(e => e.ModiDt)
                .HasColumnType("datetime")
                .HasColumnName("MODI_DT");
            entity.Property(e => e.Operationsapprover)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("OPERATIONSAPPROVER");
            entity.Property(e => e.OperationsapproverEmaildate)
                .HasColumnType("datetime")
                .HasColumnName("OPERATIONSAPPROVER_EMAILDATE");
            entity.Property(e => e.OperationsapproverIsemail)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("N")
                .HasColumnName("OPERATIONSAPPROVER_ISEMAIL");
            entity.Property(e => e.Oramount)
                .HasDefaultValue(0m)
                .HasColumnType("money")
                .HasColumnName("ORAMOUNT");
            entity.Property(e => e.Ordate)
                .HasColumnType("datetime")
                .HasColumnName("ORDATE");
            entity.Property(e => e.Origin)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("ORIGIN");
            entity.Property(e => e.Orno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORNO");
            entity.Property(e => e.Pickupdate)
                .HasColumnType("datetime")
                .HasColumnName("PICKUPDATE");
            entity.Property(e => e.Plateno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PLATENO");
            entity.Property(e => e.Processby)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PROCESSBY");
            entity.Property(e => e.Referencedate)
                .HasColumnType("datetime")
                .HasColumnName("REFERENCEDATE");
            entity.Property(e => e.Referenceno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("REFERENCENO");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Reviewedby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("REVIEWEDBY");
            entity.Property(e => e.Sapreference)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SAPREFERENCE");
            entity.Property(e => e.Sealno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SEALNO");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("STATUS");
            entity.Property(e => e.Stockistransmitted)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("STOCKISTRANSMITTED");
            entity.Property(e => e.Stockistransmitteddate)
                .HasColumnType("datetime")
                .HasColumnName("STOCKISTRANSMITTEDDATE");
            entity.Property(e => e.Strippeddate)
                .HasColumnType("datetime")
                .HasColumnName("STRIPPEDDATE");
            entity.Property(e => e.Subconcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SUBCONCODE");
            entity.Property(e => e.Subconname)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("SUBCONNAME");
            entity.Property(e => e.Transactiontype)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("TRANSACTIONTYPE");
            entity.Property(e => e.Tsarno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TSARNO");
            entity.Property(e => e.Vanno)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("VANNO");
            entity.Property(e => e.Vsssreference)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VSSSREFERENCE");
            entity.Property(e => e.Whereabouts)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("WHEREABOUTS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
