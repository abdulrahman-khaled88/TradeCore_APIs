namespace TradeCore_APIs.DTOs.Transactions
{
    public class TransactionDto
    {
        public int Id { get; set; }

        public int WalletId { get; set; }

        public string Type { get; set; } = null!;

        public decimal Amount { get; set; }

        public DateOnly CreatedAt { get; set; }

        public string Status { get; set; } = null!;
    }
}
