using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblservicecategory
{
    public int Servicecategoryid { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public bool? Isactive { get; set; }

    public virtual ICollection<Tblservice> Tblservices { get; set; } = new List<Tblservice>();
}
