using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblblog
{
    public int Blogid { get; set; }

    public string? Title { get; set; }

    public string? Alias { get; set; }

    public string? Description { get; set; }

    public string? Detail { get; set; }

    public string? Image { get; set; }

    public DateTime? Createddate { get; set; }

    public DateTime? Modifieddate { get; set; }

    public string? Createdby { get; set; }

    public string? Modifiedby { get; set; }

    public int? Userid { get; set; }

    public bool? Isactive { get; set; }

    public string? Keywords { get; set; }

    public virtual Tbluser? User { get; set; }
}
