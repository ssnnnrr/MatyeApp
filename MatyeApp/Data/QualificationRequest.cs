using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class QualificationRequest
{
    public int Id { get; set; }

    public int? MasterId { get; set; }

    public virtual Master? Master { get; set; }
}
