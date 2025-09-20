using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblcommune
{
    public int Communeid { get; set; }

    public string? Name { get; set; }

    public int? Districtid { get; set; }

    public virtual Tbldistrict? District { get; set; }

    public virtual ICollection<Tblhamlet> Tblhamlets { get; set; } = new List<Tblhamlet>();

    public virtual ICollection<Tblpatient> Tblpatients { get; set; } = new List<Tblpatient>();
}
