using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblpatienttreatmenttype
{
    public int Treatmenttypeid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tblmedicalexamination> Tblmedicalexaminations { get; set; } = new List<Tblmedicalexamination>();
}
