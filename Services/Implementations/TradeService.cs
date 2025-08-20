using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Trades;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class TradeService : ITradeService
    {
        private readonly TradeCoreDbContext _db;

        public TradeService(TradeCoreDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<TradeDto>> GetAllTradesAsync()
        {
            return await _db.Trades
                .Select(t => new TradeDto
                {
                    Id = t.Id,
                    OrderId = t.OrderId,
                    ExecutedQuantity = t.ExecutedQuantity,
                    ExecutedPrice = t.ExecutedPrice,
                    ExecutedAt = t.ExecutedAt,
                })
                .ToListAsync();
        }

        public async Task<TradeDto?> GetTradeByIdAsync(int id)
        {
            return await _db.Trades
                .Where(t => t.Id == id)
                .Select(t => new TradeDto
                {
                    Id = t.Id,
                    OrderId = t.OrderId,
                    ExecutedQuantity = t.ExecutedQuantity,
                    ExecutedPrice = t.ExecutedPrice,
                    ExecutedAt = t.ExecutedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<TradeDto>> GetUserTradesAsync(ClaimsPrincipal user)
        {

            // Try to get userId from claims
            if (!int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
            {
                return null;
            }

            return await _db.Trades
                .Where(t => t.Order.UserId == userId) 
                .Select(t => new TradeDto
                {
                    Id = t.Id,
                    OrderId = t.OrderId,
                    ExecutedQuantity = t.ExecutedQuantity,
                    ExecutedPrice = t.ExecutedPrice,
                    ExecutedAt = t.ExecutedAt
                })
                .ToListAsync();
        }

    }
}
