using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblhamlet
{
    public int Hamletid { get; set; }

    public string? Name { get; set; }

    public int? Communeid { get; set; }

    public virtual Tblcommune? Commune { get; set; }

    public virtual ICollection<Tblpatient> Tblpatients { get; set; } = new List<Tblpatient>();
}
