using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class MasterCallback
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? MasterId { get; set; }

    public virtual Master? Master { get; set; }

    public virtual User? User { get; set; }
}
