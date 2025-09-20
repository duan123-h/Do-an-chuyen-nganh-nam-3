using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblmedicalexamination
{
    public int Medicalexaminationid { get; set; }

    public int? Outpatientregistrationid { get; set; }

    public double? Temperature { get; set; }

    public string? Bloodpressure { get; set; }

    public int? Heartrate { get; set; }

    public double? Height { get; set; }

    public double? Weight { get; set; }

    public double? Bmi { get; set; }

    public string? Generalexam { get; set; }

    public string? Bodypartexam { get; set; }

    public string? Labresults { get; set; }

    public int? Diseaseid { get; set; }

    public string? Diagnosis { get; set; }

    public string? Diseasename { get; set; }

    public int Doctorid { get; set; }

    public int? Treatmenttypeid { get; set; }

    public virtual Tbldisease? Disease { get; set; }

    public virtual Tbldoctor Doctor { get; set; } = null!;

    public virtual Tbloutpatientregistration? Outpatientregistration { get; set; }

    public virtual ICollection<Tblprescription> Tblprescriptions { get; set; } = new List<Tblprescription>();

    public virtual ICollection<Tblservicerequest> Tblservicerequests { get; set; } = new List<Tblservicerequest>();

    public virtual Tblpatienttreatmenttype? Treatmenttype { get; set; }
}
