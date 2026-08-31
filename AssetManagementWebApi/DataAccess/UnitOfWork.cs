using AssetManagementWebApi.DataContext;
using AssetManagementWebApi.Repositories.AssetRepository;
using AssetManagementWebApi.Repositories.AssetRequestRepository;
using AssetManagementWebApi.Repositories.UserRepository;
using AssetManagementWebApi.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly AssetDbContext _context;

    public IAssetRepository Assets { get; }
    public IUserRepository Users { get; }
    public IAssetRequestRepository AssetRequests { get; }

    public UnitOfWork(
        AssetDbContext context, IAssetRepository assets,IUserRepository users, IAssetRequestRepository assetRequests)
    {
        _context = context;
        Assets = assets;
        Users = users;
        AssetRequests = assetRequests;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}