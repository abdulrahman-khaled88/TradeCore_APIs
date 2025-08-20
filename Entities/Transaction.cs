using System;
using System.Collections.Generic;

namespace TradeCore_APIs.Entities;

public partial class Transaction
{
    public int Id { get; set; }

    public int WalletId { get; set; }

    public string Type { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    public virtual Wallet Wallet { get; set; } = null!;
}
