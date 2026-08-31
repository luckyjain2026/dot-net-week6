using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Services.AssetService
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync();

        Task<IEnumerable<AssetResponseDto>> GetAvailableAssetsAsync();

        Task<AssetResponseDto> GetAssetByIdAsync(int id);

        Task<IEnumerable<AssetResponseDto>> SearchAssetAsync(string search);

        Task<Asset> CreateAssetAsync(CreateAssetDto dto);

        Task UpdateAssetAsync(int id, UpdateAssetDto dto);

        Task DeleteAssetAsync(int id);
    }
}