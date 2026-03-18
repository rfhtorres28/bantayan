using System;
using System.Collections.Generic;

namespace AIR_DR_UtilitySystem.Models;

public partial class VHrisEmployee
{
    public string EmplId { get; set; } = null!;

    public string EmployeeName { get; set; } = null!;

    public string? EmployeeName2 { get; set; }

    public string Lname { get; set; } = null!;

    public string Fname { get; set; } = null!;

    public string? Mname { get; set; }

    public DateTime? Birthday { get; set; }

    public string? Status { get; set; }

    public string? Statusname { get; set; }

    public string? Statusnameext { get; set; }

    public string? Religion { get; set; }

    public string Sex { get; set; } = null!;

    public string Civilstatus { get; set; } = null!;

    public string? Civilstatusdesc { get; set; }

    public string? Bloodtype { get; set; }

    public string? Emailadd { get; set; }

    public DateTime? Datehired { get; set; }

    public DateTime Effectivitydate { get; set; }

    public decimal? Months { get; set; }

    public decimal? Days { get; set; }

    public string? Corporate { get; set; }

    public string CorporateName { get; set; } = null!;

    public string? Branch { get; set; }

    public string Branchname { get; set; } = null!;

    public string? Brancharea { get; set; }

    public string? Position { get; set; }

    public string? Positionname { get; set; }

    public string? Department { get; set; }

    public string? Departmentname { get; set; }

    public string Section { get; set; } = null!;

    public string? Sectionname { get; set; }

    public string? Levelcode { get; set; }

    public string? Levelname { get; set; }

    public string? JobLevelGroup { get; set; }

    public string? Class { get; set; }

    public string? Type { get; set; }

    public string Typedescription { get; set; } = null!;

    public string? Rateclass { get; set; }

    public decimal? Salary { get; set; }

    public decimal? Ecola { get; set; }

    public string? Tin { get; set; }

    public string? Sss { get; set; }

    public string? Gsis { get; set; }

    public string? Hdmf { get; set; }

    public string? Philhealth { get; set; }

    public string? Wtaxstatus { get; set; }

    public string EmployeePresentAddress { get; set; } = null!;

    public string EmployeeHomeAddress { get; set; } = null!;

    public string? EmployeePresentContactNo { get; set; }

    public string? Height { get; set; }

    public string? Weight { get; set; }

    public string? Shoessize { get; set; }

    public string? Shirtsize { get; set; }

    public string? Haircolor { get; set; }

    public string? Eyecolor { get; set; }

    public string? Distmark { get; set; }

    public string? Citizenship { get; set; }

    public DateTime? Marriagedate { get; set; }

    public string? HomeContact { get; set; }

    public string? EmerName { get; set; }

    public string? EmerAddress { get; set; }

    public string? EmerRelation { get; set; }

    public string? EmerContact { get; set; }

    public string? Agencycode { get; set; }

    public string? Agencyname { get; set; }

    public string? Separationtype { get; set; }

    public string? Separationtdesc { get; set; }

    public DateTime? Lastpicupdated { get; set; }

    public string? ImmediateId { get; set; }

    public string? ImmediateName { get; set; }

    public DateTime? ImmediateBday { get; set; }

    public string? ImmediateStatus { get; set; }

    public string? ImmediateEmail { get; set; }

    public DateTime? ImmediateDhired { get; set; }

    public string? ImmediateSbu { get; set; }

    public string? ImmediateBranch { get; set; }

    public string? ImmediatePosition { get; set; }

    public string? ImmediateDepartment { get; set; }

    public string? ImmediateSection { get; set; }

    public string? ImmediateLevel { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }

    public string? Modifiedby { get; set; }

    public DateTime? Modifieddate { get; set; }

    public string PicturePath { get; set; } = null!;

    public string? EmplReligion { get; set; }

    public DateTime? SeparatedDate { get; set; }

    public string? Emailnotification { get; set; }

    public byte? IsBlacklisted { get; set; }

    public DateTime? Contractenddate { get; set; }

    public decimal? Sea { get; set; }

    public byte? Exitinterview { get; set; }

    public byte? Isdesired { get; set; }

    public string? Desiredremarks { get; set; }

    public string? PayrollType { get; set; }

    public string? EmplNpano { get; set; }

    public string? EmplBirthBarangay { get; set; }

    public string? EmplBirthCity { get; set; }

    public string? EmplBirthProvince { get; set; }

    public string? District { get; set; }

    public string? EmplSuperiorid { get; set; }

    public DateTime? Thirdmonthnotifdate { get; set; }

    public DateTime? Sixmonthnotifdate { get; set; }

    public DateTime? Fifthmonthnotifdate { get; set; }

    public DateTime? Sixmonthabovenotifdate { get; set; }

    public string? Region { get; set; }

    public string? EmplCostClassification { get; set; }

    public string? EmplEthnicity { get; set; }

    public int? EmplPresZipcode { get; set; }

    public string? Isparent { get; set; }
}
