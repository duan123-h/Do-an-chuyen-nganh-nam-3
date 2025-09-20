using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class TblRole
{
    public int Roleid { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Tbluser> Tblusers { get; set; } = new List<Tbluser>();
}
