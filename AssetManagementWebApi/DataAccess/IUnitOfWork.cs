using AssetManagementWebApi.Repositories.AssetRepository;
using AssetManagementWebApi.Repositories.AssetRequestRepository;
using AssetManagementWebApi.Repositories.UserRepository;

namespace AssetManagementWebApi.DataAccess;

public interface IUnitOfWork
{
    IAssetRepository Assets { get; }

    IUserRepository Users { get; }

    IAssetRequestRepository AssetRequests { get; }

    Task<int> SaveChangesAsync();
}