using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public int? RoleId { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Master? Master { get; set; }

    public virtual ICollection<MasterCallback> MasterCallbacks { get; set; } = new List<MasterCallback>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<ServiceCallback> ServiceCallbacks { get; set; } = new List<ServiceCallback>();
}
