using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblprescriptiondetail
{
    public int Prescriptiondetailid { get; set; }

    public int? Prescriptionid { get; set; }

    public int? Medicineid { get; set; }

    public int? Quantity { get; set; }

    public int? Morningdose { get; set; }

    public int? Noondose { get; set; }

    public int? Afternoondose { get; set; }

    public int? Eveningdose { get; set; }

    public string? Usageinstructions { get; set; }

    public virtual Tblmedicine? Medicine { get; set; }

    public virtual Tblprescription? Prescription { get; set; }
}
