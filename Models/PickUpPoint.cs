using System;
using System.Collections.Generic;

namespace Train.Models;

public partial class PickUpPoint
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
