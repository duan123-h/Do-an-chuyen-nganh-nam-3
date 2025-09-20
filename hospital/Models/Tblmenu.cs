using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblmenu
{
    public int Menuid { get; set; }

    public string? Title { get; set; }

    public bool Isactive { get; set; }

    public string? Link { get; set; }

    public int? Levels { get; set; }

    public int? Parentid { get; set; }

    public int? Position { get; set; }

    public DateTime? Createddate { get; set; }

    public DateTime? Modifieddate { get; set; }
}
