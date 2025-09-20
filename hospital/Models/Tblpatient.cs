using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblpatient
{
    public int Patientid { get; set; }

    public string? Fullname { get; set; }

    public DateOnly? Dateofbirth { get; set; }

    public bool? Gender { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateTime? Createdat { get; set; }

    public string? Personalid { get; set; }

    public int? Provinceid { get; set; }

    public int? Districtid { get; set; }

    public int? Communeid { get; set; }

    public int? Hamletid { get; set; }

    public int? Ethnicid { get; set; }

    public virtual Tblcommune? Commune { get; set; }

    public virtual Tbldistrict? District { get; set; }

    public virtual Tblethnicgroup? Ethnic { get; set; }

    public virtual Tblhamlet? Hamlet { get; set; }

    public virtual Tblprovince? Province { get; set; }

    public virtual ICollection<Tbloutpatientregistration> Tbloutpatientregistrations { get; set; } = new List<Tbloutpatientregistration>();

    public virtual ICollection<Tblservicerequest> Tblservicerequests { get; set; } = new List<Tblservicerequest>();
}
