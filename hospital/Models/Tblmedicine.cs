using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblmedicine
{
    public int Medicineid { get; set; }

    public string Name { get; set; } = null!;

    public string Activeingredients { get; set; } = null!;

    public int Dosageformid { get; set; }

    public string Indications { get; set; } = null!;

    public string Dosage { get; set; } = null!;

    public string? Contraindications { get; set; }

    public string? Precautions { get; set; }

    public string? Pregnancybreastfeeding { get; set; }

    public string? Drivingmachineuse { get; set; }

    public string? Interactions { get; set; }

    public string? Sideeffects { get; set; }

    public string? Overdosetreatment { get; set; }

    public string? Packaging { get; set; }

    public string? Storageconditions { get; set; }

    public DateOnly Expirationdate { get; set; }

    public string? Qualitystandards { get; set; }

    public string Manufacturername { get; set; } = null!;

    public string Manufactureraddress { get; set; } = null!;

    public virtual Tbldosageform Dosageform { get; set; } = null!;

    public virtual ICollection<Tblprescriptiondetail> Tblprescriptiondetails { get; set; } = new List<Tblprescriptiondetail>();
}
