using System;
using System.Collections.Generic;
using AIR_DR_UtilitySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AIR_DR_UtilitySystem.Data;

public partial class HrisdbContext : DbContext
{
    public HrisdbContext()
    {
    }

    public HrisdbContext(DbContextOptions<HrisdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<VHrisEmployee> VHrisEmployees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=150.200.19.209;Database=HRISDB;User Id=tmsuser;Password=tmspass!;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VHrisEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_hrisEMPLOYEE");

            entity.Property(e => e.Agencycode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("AGENCYCODE");
            entity.Property(e => e.Agencyname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("AGENCYNAME");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("BIRTHDAY");
            entity.Property(e => e.Bloodtype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BLOODTYPE");
            entity.Property(e => e.Branch)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BRANCH");
            entity.Property(e => e.Brancharea)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("BRANCHAREA");
            entity.Property(e => e.Branchname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("BRANCHNAME");
            entity.Property(e => e.Citizenship)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CITIZENSHIP");
            entity.Property(e => e.Civilstatus)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("CIVILSTATUS");
            entity.Property(e => e.Civilstatusdesc)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("CIVILSTATUSDESC");
            entity.Property(e => e.Class)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("CLASS");
            entity.Property(e => e.Contractenddate)
                .HasColumnType("datetime")
                .HasColumnName("CONTRACTENDDATE");
            entity.Property(e => e.Corporate)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("CORPORATE");
            entity.Property(e => e.CorporateName)
                .HasMaxLength(70)
                .IsUnicode(false);
            entity.Property(e => e.Createdby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CREATEDBY");
            entity.Property(e => e.Createddate)
                .HasColumnType("datetime")
                .HasColumnName("CREATEDDATE");
            entity.Property(e => e.Datehired)
                .HasColumnType("datetime")
                .HasColumnName("DATEHIRED");
            entity.Property(e => e.Days)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("DAYS");
            entity.Property(e => e.Department)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DEPARTMENT");
            entity.Property(e => e.Departmentname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DEPARTMENTNAME");
            entity.Property(e => e.Desiredremarks)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESIREDREMARKS");
            entity.Property(e => e.Distmark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DISTMARK");
            entity.Property(e => e.District)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Ecola)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("ECOLA");
            entity.Property(e => e.Effectivitydate)
                .HasColumnType("datetime")
                .HasColumnName("EFFECTIVITYDATE");
            entity.Property(e => e.Emailadd)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMAILADD");
            entity.Property(e => e.Emailnotification)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("EMAILNOTIFICATION");
            entity.Property(e => e.EmerAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMER_ADDRESS");
            entity.Property(e => e.EmerContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EMER_CONTACT");
            entity.Property(e => e.EmerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMER_NAME");
            entity.Property(e => e.EmerRelation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMER_RELATION");
            entity.Property(e => e.EmplBirthBarangay)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("EMPL_BIRTH_BARANGAY");
            entity.Property(e => e.EmplBirthCity)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("EMPL_BIRTH_CITY");
            entity.Property(e => e.EmplBirthProvince)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("EMPL_BIRTH_PROVINCE");
            entity.Property(e => e.EmplCostClassification)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("EMPL_COST_CLASSIFICATION");
            entity.Property(e => e.EmplEthnicity)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("EMPL_ETHNICITY");
            entity.Property(e => e.EmplId)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("EMPL_ID");
            entity.Property(e => e.EmplNpano)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("EMPL_NPANO");
            entity.Property(e => e.EmplPresZipcode).HasColumnName("EMPL_PRES_ZIPCODE");
            entity.Property(e => e.EmplReligion)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("EMPL_RELIGION");
            entity.Property(e => e.EmplSuperiorid)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("EMPL_SUPERIORID");
            entity.Property(e => e.EmployeeHomeAddress)
                .HasMaxLength(355)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeName)
                .HasMaxLength(153)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeName2)
                .HasMaxLength(108)
                .IsUnicode(false);
            entity.Property(e => e.EmployeePresentAddress)
                .HasMaxLength(339)
                .IsUnicode(false);
            entity.Property(e => e.EmployeePresentContactNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("EmployeePresentContactNO");
            entity.Property(e => e.Exitinterview).HasColumnName("EXITINTERVIEW");
            entity.Property(e => e.Eyecolor)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("EYECOLOR");
            entity.Property(e => e.Fifthmonthnotifdate)
                .HasColumnType("datetime")
                .HasColumnName("FIFTHMONTHNOTIFDATE");
            entity.Property(e => e.Fname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FNAME");
            entity.Property(e => e.Gsis)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GSIS");
            entity.Property(e => e.Haircolor)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("HAIRCOLOR");
            entity.Property(e => e.Hdmf)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HDMF");
            entity.Property(e => e.Height)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HEIGHT");
            entity.Property(e => e.HomeContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HOME_CONTACT");
            entity.Property(e => e.ImmediateBday)
                .HasColumnType("datetime")
                .HasColumnName("ImmediateBDay");
            entity.Property(e => e.ImmediateBranch)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateDepartment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateDhired)
                .HasColumnType("datetime")
                .HasColumnName("ImmediateDHired");
            entity.Property(e => e.ImmediateEmail)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateId)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("ImmediateID");
            entity.Property(e => e.ImmediateLevel)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateName)
                .HasMaxLength(104)
                .IsUnicode(false);
            entity.Property(e => e.ImmediatePosition)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateSbu)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("ImmediateSBU");
            entity.Property(e => e.ImmediateSection)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImmediateStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsBlacklisted).HasColumnName("Is_BLACKLISTED");
            entity.Property(e => e.Isdesired).HasColumnName("ISDESIRED");
            entity.Property(e => e.Isparent)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISPARENT");
            entity.Property(e => e.JobLevelGroup)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Lastpicupdated)
                .HasColumnType("smalldatetime")
                .HasColumnName("LASTPICUPDATED");
            entity.Property(e => e.Levelcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("LEVELCODE");
            entity.Property(e => e.Levelname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LEVELNAME");
            entity.Property(e => e.Lname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LNAME");
            entity.Property(e => e.Marriagedate)
                .HasColumnType("datetime")
                .HasColumnName("MARRIAGEDATE");
            entity.Property(e => e.Mname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("MNAME");
            entity.Property(e => e.Modifiedby)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("MODIFIEDBY");
            entity.Property(e => e.Modifieddate)
                .HasColumnType("datetime")
                .HasColumnName("MODIFIEDDATE");
            entity.Property(e => e.Months)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("MONTHS");
            entity.Property(e => e.PayrollType)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("PAYROLL_TYPE");
            entity.Property(e => e.Philhealth)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHILHEALTH");
            entity.Property(e => e.PicturePath)
                .HasMaxLength(31)
                .IsUnicode(false);
            entity.Property(e => e.Position)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("POSITION");
            entity.Property(e => e.Positionname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("POSITIONNAME");
            entity.Property(e => e.Rateclass)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("RATECLASS");
            entity.Property(e => e.Region)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Religion)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("RELIGION");
            entity.Property(e => e.Salary)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("SALARY");
            entity.Property(e => e.Sea)
                .HasColumnType("numeric(15, 2)")
                .HasColumnName("SEA");
            entity.Property(e => e.Section)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SECTION");
            entity.Property(e => e.Sectionname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SECTIONNAME");
            entity.Property(e => e.SeparatedDate)
                .HasColumnType("datetime")
                .HasColumnName("SEPARATED_DATE");
            entity.Property(e => e.Separationtdesc)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SEPARATIONTDESC");
            entity.Property(e => e.Separationtype)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("SEPARATIONTYPE");
            entity.Property(e => e.Sex)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("SEX");
            entity.Property(e => e.Shirtsize)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("SHIRTSIZE");
            entity.Property(e => e.Shoessize)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SHOESSIZE");
            entity.Property(e => e.Sixmonthabovenotifdate)
                .HasColumnType("datetime")
                .HasColumnName("SIXMONTHABOVENOTIFDATE");
            entity.Property(e => e.Sixmonthnotifdate)
                .HasColumnType("datetime")
                .HasColumnName("SIXMONTHNOTIFDATE");
            entity.Property(e => e.Sss)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SSS");
            entity.Property(e => e.Status)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.Statusname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("STATUSNAME");
            entity.Property(e => e.Statusnameext)
                .HasMaxLength(153)
                .IsUnicode(false)
                .HasColumnName("STATUSNAMEEXT");
            entity.Property(e => e.Thirdmonthnotifdate)
                .HasColumnType("datetime")
                .HasColumnName("THIRDMONTHNOTIFDATE");
            entity.Property(e => e.Tin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TIN");
            entity.Property(e => e.Type)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("TYPE");
            entity.Property(e => e.Typedescription)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("TYPEDESCRIPTION");
            entity.Property(e => e.Weight)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("WEIGHT");
            entity.Property(e => e.Wtaxstatus)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("WTAXSTATUS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
