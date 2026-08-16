using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Services
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetResponseDto>> GetAllAssetsAsync();

        Task<IEnumerable<AssetResponseDto>> GetAvailableAssetsAsync();

        Task<AssetResponseDto?> GetAssetByIdAsync(int id);

        Task<IEnumerable<AssetResponseDto>> SearchAssetAsync(string search);

        Task<Asset> CreateAssetAsync(CreateAssetDto dto);

        Task<bool> UpdateAssetAsync(int id, UpdateAssetDto dto);

        Task<string> DeleteAssetAsync(int id);
    }
}