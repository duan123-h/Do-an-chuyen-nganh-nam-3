using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblservicerequest
{
    public int Servicerequestid { get; set; }

    public int? Medicalexaminationid { get; set; }

    public int? Doctorid { get; set; }

    public int Patientid { get; set; }

    public DateTime? Requesttime { get; set; }

    public virtual Tbldoctor? Doctor { get; set; }

    public virtual Tblmedicalexamination? Medicalexamination { get; set; }

    public virtual Tblpatient Patient { get; set; } = null!;

    public virtual ICollection<Tblservicerequestdetail> Tblservicerequestdetails { get; set; } = new List<Tblservicerequestdetail>();
}
