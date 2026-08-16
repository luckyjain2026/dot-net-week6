using AssetManagementSystem.Enums;
using AssetManagementWebApi.DataContext;
using AssetManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementWebApi.Repositories
{
    public class AssetRequestRepository : IAssetRequestRepository
    {
        private readonly AssetDbContext _context;

        public AssetRequestRepository(AssetDbContext context)
        {
            _context = context;
        }

        public async Task<AssetRequest?> GetByIdAsync(int id)
        {
            return await _context.AssetRequests
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<AssetRequest>> GetByAssetIdAsync(
            int assetId)
        {
            return await _context.AssetRequests
                .Where(r => r.AssetId == assetId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetRequest>> GetByUserIdAsync(
            int userId)
        {
            return await _context.AssetRequests
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(AssetRequest request)
        {
            await _context.AssetRequests.AddAsync(request);
        }

        public void Update(AssetRequest request)
        {
            _context.AssetRequests.Update(request);
        }

        public async Task<AssetRequest?> GetPendingRequestAsync(
    int assetId,
    int userId)
        {
            return await _context.AssetRequests
                .FirstOrDefaultAsync(r =>
                    r.AssetId == assetId &&
                    r.UserId == userId &&
                    r.Status == RequestStatus.Pending);
        }
    }
}