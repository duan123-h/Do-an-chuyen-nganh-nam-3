using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblservicelocation
{
    public int Servicelocationid { get; set; }

    public int Serviceid { get; set; }

    public int Outpatientclinicid { get; set; }

    public virtual Tbloutpatientclinic Outpatientclinic { get; set; } = null!;

    public virtual Tblservice Service { get; set; } = null!;
}
