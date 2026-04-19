using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Image { get; set; }

    public decimal Price { get; set; }

    public DateTime? ChangeTime { get; set; }

    public string? Collection { get; set; }

    public virtual ICollection<MasterService> MasterServices { get; set; } = new List<MasterService>();
}
