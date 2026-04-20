using System;
using System.Collections.Generic;

namespace Train.Models;

public partial class Name
{
    public long Id { get; set; }

    public string Name1 { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
