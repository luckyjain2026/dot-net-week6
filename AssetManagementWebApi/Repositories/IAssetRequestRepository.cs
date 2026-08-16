using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Repositories
{
    public interface IAssetRequestRepository
    {
        Task<AssetRequest?> GetByIdAsync(int id);

        Task<IEnumerable<AssetRequest>> GetByAssetIdAsync(int assetId);

        Task<IEnumerable<AssetRequest>> GetByUserIdAsync(int userId);

        Task AddAsync(AssetRequest request);

        void Update(AssetRequest request);
        Task<AssetRequest?> GetPendingRequestAsync(int assetId, int userId);
    }
}