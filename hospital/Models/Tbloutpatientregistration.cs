using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbloutpatientregistration
{
    public int Outpatientregistrationid { get; set; }

    public int Patientid { get; set; }

    public DateTime? Registrationtime { get; set; }

    public DateTime? Examinationstarttime { get; set; }

    public DateTime? Examinationendtime { get; set; }

    public int Departmentid { get; set; }

    public int Outpatientclinicid { get; set; }

    public int Queueorder { get; set; }

    public int? Examinationstatusid { get; set; }

    public virtual Tbldepartment Department { get; set; } = null!;

    public virtual Tblexaminationstatus? Examinationstatus { get; set; }

    public virtual Tbloutpatientclinic Outpatientclinic { get; set; } = null!;

    public virtual Tblpatient Patient { get; set; } = null!;

    public virtual ICollection<Tblmedicalexamination> Tblmedicalexaminations { get; set; } = new List<Tblmedicalexamination>();
}
