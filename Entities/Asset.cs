using System;
using System.Collections.Generic;

namespace TradeCore_APIs.Entities;

public partial class Asset
{
    public int Id { get; set; }

    public string Symbol { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string AssetType { get; set; } = null!;

    public DateOnly CreatedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
