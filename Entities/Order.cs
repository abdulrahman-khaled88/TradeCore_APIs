using System;
using System.Collections.Generic;

namespace TradeCore_APIs.Entities;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int AssetId { get; set; }

    public string OrderType { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly CreatedAt { get; set; }

    public virtual Asset Asset { get; set; } = null!;

    public virtual ICollection<Trade> Trades { get; set; } = new List<Trade>();

    public virtual User User { get; set; } = null!;
}
