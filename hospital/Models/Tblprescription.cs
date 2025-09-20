using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblprescription
{
    public int Prescriptionid { get; set; }

    public int? Medicalexaminationid { get; set; }

    public int? Doctorid { get; set; }

    public DateTime? Prescriptiondate { get; set; }

    public string? Doctoradvice { get; set; }

    public virtual Tbldoctor? Doctor { get; set; }

    public virtual Tblmedicalexamination? Medicalexamination { get; set; }

    public virtual ICollection<Tblprescriptiondetail> Tblprescriptiondetails { get; set; } = new List<Tblprescriptiondetail>();
}
