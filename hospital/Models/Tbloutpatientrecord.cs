using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbloutpatientrecord
{
    public int Outpatientrecordid { get; set; }

    public int? Medicalexaminationid { get; set; }

    public string? Prescription { get; set; }

    public string? Doctoradvice { get; set; }

    public DateOnly? Followupdate { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Tblmedicalexamination? Medicalexamination { get; set; }
}
