using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblservice
{
    public int Serviceid { get; set; }

    public int? Servicecategoryid { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public bool? Isactive { get; set; }

    public virtual Tblservicecategory? Servicecategory { get; set; }

    public virtual ICollection<Tblservicelocation> Tblservicelocations { get; set; } = new List<Tblservicelocation>();

    public virtual ICollection<Tblservicerequestdetail> Tblservicerequestdetails { get; set; } = new List<Tblservicerequestdetail>();
}
