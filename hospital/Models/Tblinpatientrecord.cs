using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblinpatientrecord
{
    public int Inpatientid { get; set; }

    public int? Medicalexaminationid { get; set; }

    public DateTime? Admissiondate { get; set; }

    public DateOnly? Expecteddischargedate { get; set; }

    public DateOnly? Actualdischargedate { get; set; }

    public int? Bedid { get; set; }

    public int? Bednumber { get; set; }

    public string? Treatmentdetails { get; set; }

    public string? Treatmentmethod { get; set; }

    public bool? Isundertreatment { get; set; }

    public virtual Tblbed? Bed { get; set; }

    public virtual Tblmedicalexamination? Medicalexamination { get; set; }
}
