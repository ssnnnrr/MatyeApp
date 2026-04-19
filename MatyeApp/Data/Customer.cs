using System;
using System.Collections.Generic;

namespace MatyeApp.Data;

public partial class Customer
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public decimal? Balance { get; set; }

    public virtual User? User { get; set; }
}
