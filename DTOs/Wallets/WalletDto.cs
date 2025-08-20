namespace TradeCore_APIs.DTOs.Wallets
{
    public class WalletDto
    {
        public int UserId { get; set; }
        public string Currency { get; set; }
        public decimal Balance { get; set; }
    }
}
