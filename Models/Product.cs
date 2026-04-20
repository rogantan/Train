using System;
using System.Collections.Generic;

namespace Train.Models;

public partial class Product
{
    public long Id { get; set; }

    public string Articul { get; set; } = null!;

    public long NameId { get; set; }

    public long UnitId { get; set; }

    public double Price { get; set; }

    public int MaxDiscount { get; set; }

    public long CreatorId { get; set; }

    public long SupplierId { get; set; }

    public long CategoryId { get; set; }

    public int Discount { get; set; }

    public int Count { get; set; }

    public string Description { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Creator Creator { get; set; } = null!;

    public virtual Name Name { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;
}
