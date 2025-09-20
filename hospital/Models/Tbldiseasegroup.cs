using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldiseasegroup
{
    public int Diseasegroupid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Tbldisease> Tbldiseases { get; set; } = new List<Tbldisease>();
}
