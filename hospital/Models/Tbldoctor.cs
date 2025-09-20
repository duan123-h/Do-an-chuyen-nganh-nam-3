using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tbldoctor
{
    public int Doctorid { get; set; }

    public string? Fullname { get; set; }

    public string? Avartar { get; set; }

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateTime? Createdat { get; set; }

    public int? Departmentid { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? Trainingexperience { get; set; }

    public string? Strengthexperience { get; set; }

    public virtual Tbldepartment? Department { get; set; }

    public virtual ICollection<Tblmedicalexamination> Tblmedicalexaminations { get; set; } = new List<Tblmedicalexamination>();

    public virtual ICollection<Tblprescription> Tblprescriptions { get; set; } = new List<Tblprescription>();

    public virtual ICollection<Tblservicerequest> Tblservicerequests { get; set; } = new List<Tblservicerequest>();
}
