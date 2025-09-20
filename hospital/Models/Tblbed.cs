using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblbed
{
    public int Bedid { get; set; }

    public int? Roomid { get; set; }

    public bool? Isoccupied { get; set; }

    public virtual Tblroom? Room { get; set; }
}
