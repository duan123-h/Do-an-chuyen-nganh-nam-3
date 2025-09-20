using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblprovince
{
    public int Provinceid { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Tbldistrict> Tbldistricts { get; set; } = new List<Tbldistrict>();

    public virtual ICollection<Tblpatient> Tblpatients { get; set; } = new List<Tblpatient>();
}
