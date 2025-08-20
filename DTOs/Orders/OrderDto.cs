using TradeCore_APIs.Entities;

namespace TradeCore_APIs.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int AssetId { get; set; }

        public string OrderType { get; set; } = null!;

        public decimal Quantity { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = null!;
    }
}
