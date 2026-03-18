using System;
using System.Collections.Generic;

namespace AIR_DR_UtilitySystem.Models;

public partial class AppUser
{
    public string UserId { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public DateTime? UserDate { get; set; }

    public float? Tenure { get; set; }

    public string? Status { get; set; }

    public string? UserType { get; set; }

    public string? UserConnect { get; set; }

    public DateTime? LoginDate { get; set; }

    public string? UserPassword { get; set; }

    public string? UserDescription { get; set; }

    public DateTime? PictureFileDate { get; set; }

    public byte[]? PictureFile { get; set; }

    public string? UserHost { get; set; }

    public string? UserIpaddress { get; set; }

    public string? PictureType { get; set; }

    public string? MobileNo { get; set; }

    public int? Tmsuserid { get; set; }

    public string? SapUserid { get; set; }

    public string? SapPassword { get; set; }
}
