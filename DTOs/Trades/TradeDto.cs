namespace TradeCore_APIs.DTOs.Trades
{
    public class TradeDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public decimal ExecutedPrice { get; set; }

        public decimal? ExecutedQuantity { get; set; }

        public DateOnly? ExecutedAt { get; set; }
    }
}
