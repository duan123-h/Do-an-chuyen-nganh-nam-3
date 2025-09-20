using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbloutpatientclinic
{
    public int Outpatientclinicid { get; set; }

    public int? Departmentid { get; set; }

    public string? Name { get; set; }

    public bool? Isactive { get; set; }

    public virtual Tbldepartment? Department { get; set; }

    public virtual ICollection<Tbloutpatientregistration> Tbloutpatientregistrations { get; set; } = new List<Tbloutpatientregistration>();

    public virtual ICollection<Tblservicelocation> Tblservicelocations { get; set; } = new List<Tblservicelocation>();

    public virtual ICollection<Tblservicerequestdetail> Tblservicerequestdetails { get; set; } = new List<Tblservicerequestdetail>();
}
