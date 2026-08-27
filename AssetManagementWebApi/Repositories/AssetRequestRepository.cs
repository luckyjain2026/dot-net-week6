using AssetManagementSystem.Enums;
using AssetManagementWebApi.DataContext;
using AssetManagementWebApi.Interfaces;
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
                .Include(r => r.Asset)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<AssetRequest>> GetByAssetIdAsync(int assetId)
        {
            return await _context.AssetRequests
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Where(r => r.AssetId == assetId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetRequest>> GetByUserIdAsync(int userId)
        {
            return await _context.AssetRequests
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetRequest>> GetPendingRequestsAsync()
        {
            return await _context.AssetRequests
                .Include(r => r.Asset)
                .Include(r => r.User)
                .Where(r => r.Status == RequestStatus.Pending)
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

        public async Task<AssetRequest?> GetPendingRequestAsync(int assetId, int userId)
        {
            return await _context.AssetRequests
                .FirstOrDefaultAsync(r =>
                    r.AssetId == assetId &&
                    r.UserId == userId &&
                    r.Status == RequestStatus.Pending);
        }
    }
}