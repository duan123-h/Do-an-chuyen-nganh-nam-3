using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbluser
{
    public int Userid { get; set; }

    public string? Avatar { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? Phonenumber { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public int? Roleid { get; set; }

    public string? Email { get; set; }

    public DateTime? Createddate { get; set; }

    public bool? IsActive { get; set; }

    public virtual TblRole? Role { get; set; }

    public virtual ICollection<Tblblog> Tblblogs { get; set; } = new List<Tblblog>();
}
