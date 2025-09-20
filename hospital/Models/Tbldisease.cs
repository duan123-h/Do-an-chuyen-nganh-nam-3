using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldisease
{
    public int Diseaseid { get; set; }

    public string Diseasename { get; set; } = null!;

    public int? Diseasegroupid { get; set; }

    public virtual Tbldiseasegroup? Diseasegroup { get; set; }

    public virtual ICollection<Tblmedicalexamination> Tblmedicalexaminations { get; set; } = new List<Tblmedicalexamination>();
}
