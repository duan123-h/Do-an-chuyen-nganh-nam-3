using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldistrict
{
    public int Districtid { get; set; }

    public string? Name { get; set; }

    public int? Provinceid { get; set; }

    public virtual Tblprovince? Province { get; set; }

    public virtual ICollection<Tblcommune> Tblcommunes { get; set; } = new List<Tblcommune>();

    public virtual ICollection<Tblpatient> Tblpatients { get; set; } = new List<Tblpatient>();
}
