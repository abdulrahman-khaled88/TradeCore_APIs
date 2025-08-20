using System;
using System.Collections.Generic;

namespace TradeCore_APIs.Entities;

public partial class Trade
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public decimal ExecutedPrice { get; set; }

    public decimal? ExecutedQuantity { get; set; }

    public DateOnly? ExecutedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
