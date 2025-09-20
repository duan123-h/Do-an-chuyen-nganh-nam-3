using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblslider
{
    public int Sliderid { get; set; }

    public string? Imagepath { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public bool? Isactive { get; set; }

    public int? Displayorder { get; set; }

    public DateTime? Createddate { get; set; }
}
