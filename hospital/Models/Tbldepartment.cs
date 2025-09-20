using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldepartment
{
    public int Departmentid { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Tbldoctor> Tbldoctors { get; set; } = new List<Tbldoctor>();

    public virtual ICollection<Tbloutpatientclinic> Tbloutpatientclinics { get; set; } = new List<Tbloutpatientclinic>();

    public virtual ICollection<Tbloutpatientregistration> Tbloutpatientregistrations { get; set; } = new List<Tbloutpatientregistration>();

    public virtual ICollection<Tblroom> Tblrooms { get; set; } = new List<Tblroom>();
}
