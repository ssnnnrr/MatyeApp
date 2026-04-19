using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class Master
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? Qualification { get; set; }

    public virtual ICollection<MasterCallback> MasterCallbacks { get; set; } = new List<MasterCallback>();

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();

    public virtual ICollection<QualificationRequest> QualificationRequests { get; set; } = new List<QualificationRequest>();

    public virtual User? User { get; set; }
}
