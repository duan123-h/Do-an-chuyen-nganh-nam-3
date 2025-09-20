using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldosageform
{
    public int Dosageformid { get; set; }

    public string Dosageformname { get; set; } = null!;

    public virtual ICollection<Tblmedicine> Tblmedicines { get; set; } = new List<Tblmedicine>();
}
