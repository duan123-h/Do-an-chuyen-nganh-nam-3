using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblroom
{
    public int Roomid { get; set; }

    public int? Departmentid { get; set; }

    public int? Roomtypeid { get; set; }

    public string? Roomnumber { get; set; }

    public int? Capacity { get; set; }

    public bool? Isactive { get; set; }

    public virtual Tbldepartment? Department { get; set; }

    public virtual Tblroomtype? Roomtype { get; set; }

    public virtual ICollection<Tblbed> Tblbeds { get; set; } = new List<Tblbed>();
}
