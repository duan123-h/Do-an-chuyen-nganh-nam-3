using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbloutpatientvisit
{
    public int Outpatientvisitid { get; set; }

    public int Patientid { get; set; }

    public DateTime? Visitdate { get; set; }

    public DateTime? Enddate { get; set; }

    public int Departmentid { get; set; }

    public int Outpatientclinicid { get; set; }

    public int Queueorder { get; set; }

    public string? Status { get; set; }

    public virtual Tbldepartment Department { get; set; } = null!;

    public virtual Tbloutpatientclinic Outpatientclinic { get; set; } = null!;

    public virtual Tblpatient Patient { get; set; } = null!;

    public virtual ICollection<Tblmedicalexamination> Tblmedicalexaminations { get; set; } = new List<Tblmedicalexamination>();
}
