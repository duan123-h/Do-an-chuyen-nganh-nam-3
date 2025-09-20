using System;
using System.Collections.Generic;

namespace hospital.Models;

public partial class Tblstaff
{
    public int Staffid { get; set; }

    public string? Fullname { get; set; }

    public string? Position { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateTime? Createdat { get; set; }
}
