using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class ServiceCallback
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? ServiceId { get; set; }

    public string Text { get; set; } = null!;

    public virtual User? User { get; set; }
}
