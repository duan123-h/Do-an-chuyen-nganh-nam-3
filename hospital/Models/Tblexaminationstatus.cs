using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblexaminationstatus
{
    public int Examinationstatusid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tbloutpatientregistration> Tbloutpatientregistrations { get; set; } = new List<Tbloutpatientregistration>();
}
