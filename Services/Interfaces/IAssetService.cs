using TradeCore_APIs.DTOs.Assets;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetDto>> GetAllAsync();
        Task<AssetDto> GetByIdAsync(int id);
        Task<bool> CreateAsync(AssetCreateDto dto);
        Task<bool> UpdateAsync(int id, AssetCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
