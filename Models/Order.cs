using System;
using System.Collections.Generic;

namespace Train.Models;

public partial class Order
{
    public long Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public long PickUpPointId { get; set; }

    public long ClientId { get; set; }

    public int Code { get; set; }

    public long StatusId { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual PickUpPoint PickUpPoint { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;
}
