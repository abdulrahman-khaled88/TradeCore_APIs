namespace TradeCore_APIs.DTOs.Transactions
{
    public class TransactionCreateDto
    {
        public string Type { get; set; } = null!;

        public decimal Amount { get; set; }
    }
}
