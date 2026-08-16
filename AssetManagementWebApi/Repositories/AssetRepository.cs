using AssetManagementWebApi.DataContext;
using AssetManagementWebApi.Models;
using AssetManagementSystem.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementWebApi.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AssetDbContext _context;

        public AssetRepository(AssetDbContext context)
        {
            _context = context;
        }

        // Get all assets
        public async Task<IEnumerable<Asset>> GetAllAsync()
        {
            return await _context.Assets
                .Include(a => a.AssignedTo)
                .ToListAsync();
        }

        // Get only available assets
        public async Task<IEnumerable<Asset>> GetAvailableAsync()
        {
            return await _context.Assets
                .Include(a => a.AssignedTo)
                .Where(a => a.Status == AssetStatus.Available)
                .ToListAsync();
        }

        // Get asset by ID
        public async Task<Asset?> GetByIdAsync(int id)
        {
            return await _context.Assets
                .Include(a => a.AssignedTo)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        // Search asset
        public async Task<IEnumerable<Asset>> SearchAsync(string search)
        {
            return await _context.Assets
                .Where(a =>
                    a.Name.Contains(search) ||
                    a.SerialNumber.ToString().Contains(search) ||
                    a.AssetType.ToString().Contains(search))
                .ToListAsync();
        }

        // Add asset
        public async Task AddAsync(Asset asset)
        {
            await _context.Assets.AddAsync(asset);
        }

        // Update asset
        public void Update(Asset asset)
        {
            _context.Assets.Update(asset);
        }

        // Delete asset
        public void Delete(Asset asset)
        {
            _context.Assets.Remove(asset);
        }


    }
}