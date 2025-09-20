using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblservicerequestdetail
{
    public int Servicerequestdetailid { get; set; }

    public int Servicerequestid { get; set; }

    public int Serviceid { get; set; }

    public int? Outpatientclinicid { get; set; }

    public DateTime? Starttime { get; set; }

    public DateTime? Endtime { get; set; }

    public int? Status { get; set; }

    public string? Result { get; set; }

    public string? Resultimage { get; set; }

    public int Queueorder { get; set; }

    public virtual Tbloutpatientclinic? Outpatientclinic { get; set; }

    public virtual Tblservice Service { get; set; } = null!;

    public virtual Tblservicerequest Servicerequest { get; set; } = null!;
}
