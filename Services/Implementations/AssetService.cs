using Microsoft.EntityFrameworkCore;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Assets;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class AssetService : IAssetService
    {
        private readonly TradeCoreDbContext _db;

        public AssetService(TradeCoreDbContext db)
        {
            _db = db;
        }


        public async Task<bool> CreateAsync(AssetCreateDto dto)
        {
            var asset = new Asset
            {
                Name = dto.Name,
                Symbol = dto.Symbol,
                AssetType = dto.AssetType
            };

            _db.Assets.Add(asset);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return false;

            _db.Assets.Remove(asset);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AssetDto>> GetAllAsync()
        {
            return await _db.Assets
                .Select(a => new AssetDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Symbol = a.Symbol,
                    AssetType = a.AssetType,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<AssetDto?> GetByIdAsync(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return null;

            return new AssetDto
            {
                Id = asset.Id,
                Name = asset.Name,
                Symbol = asset.Symbol,
                AssetType = asset.AssetType,
                CreatedAt = asset.CreatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, AssetCreateDto dto)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return false;

            asset.Name = dto.Name;
            asset.Symbol = dto.Symbol;
            asset.AssetType = dto.AssetType;


            await _db.SaveChangesAsync();
            return true;
        }
    }
}
