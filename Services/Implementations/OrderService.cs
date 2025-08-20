using System;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Orders;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class OrderService : IOrderService
    {

        private readonly TradeCoreDbContext _db;

        public OrderService(TradeCoreDbContext db)
        {
            _db = db;
        }


        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null)
            {
                return false;
            }
                

            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            return await _db.Orders
                
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    AssetId = o.AssetId,
                    OrderType = o.OrderType,
                    Quantity = o.Quantity,
                    Price = o.Price,
                    Status = o.Status,
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(ClaimsPrincipal user)
        {
            // Try to get userId from claims
            if (!int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
            {
                return null;
            }

            return await _db.Orders
                .Where(o => o.UserId == userId)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    AssetId = o.AssetId,
                    OrderType = o.OrderType,
                    Quantity = o.Quantity,
                    Price = o.Price,
                    Status = o.Status,
                })
                .ToListAsync();
        }


        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null)
            {
                return null;
            }
                

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                AssetId = order.AssetId,
                OrderType = order.OrderType,
                Quantity = order.Quantity,
                Price = order.Price,
                Status = order.Status,
            };
        }

        public async Task<CreateOredrDto?> CreateOrderAsync(ClaimsPrincipal user, CreateOredrDto dto)
        {
            // Try to get userId from claims
            if (!int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
            {
                return null;
            }

            var order = new Order
            {
                UserId = userId,
                AssetId = dto.AssetId,
                OrderType = dto.OrderType,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Status = "pending"

            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Now create the Trade related to this Order
            var trade = new Trade
            {
                OrderId = order.Id,
                ExecutedPrice = dto.Price,
                ExecutedQuantity = dto.Quantity
            };

            _db.Trades.Add(trade);
            await _db.SaveChangesAsync();

            return dto;
        }
    }
}
