using System;
using System.Collections.Generic;

namespace TradeCore_APIs.Entities;

public partial class Wallet
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Currency { get; set; } = null!;

    public decimal Balance { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User User { get; set; } = null!;
}
