using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblethnicgroup
{
    public int Ethnicid { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Tblpatient> Tblpatients { get; set; } = new List<Tblpatient>();
}
