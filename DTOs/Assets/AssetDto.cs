namespace TradeCore_APIs.DTOs.Assets
{
    public class AssetDto
    {
        public int Id { get; set; }

        public string Symbol { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string AssetType { get; set; } = null!;

        public DateOnly CreatedAt { get; set; }
    }
}
