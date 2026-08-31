using AssetManagementWebApi.Models;

namespace AssetManagementWebApi.Repositories.AssetRepository
{
    public interface IAssetRepository
    {
        Task<IEnumerable<Asset>> GetAllAsync();

        Task<IEnumerable<Asset>> GetAvailableAsync();

        Task<Asset?> GetByIdAsync(int id);

        Task<IEnumerable<Asset>> SearchAsync(string search);

        Task AddAsync(Asset asset);

        void Update(Asset asset);

        void Delete(Asset asset);
    }
}