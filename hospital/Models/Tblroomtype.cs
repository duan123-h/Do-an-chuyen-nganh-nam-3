using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblroomtype
{
    public int Roomtypeid { get; set; }

    public string? Name { get; set; }

    public decimal? Price { get; set; }

    public virtual ICollection<Tblroom> Tblrooms { get; set; } = new List<Tblroom>();
}
