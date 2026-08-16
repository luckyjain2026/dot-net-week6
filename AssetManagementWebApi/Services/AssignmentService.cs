using AssetManagementWebApi.Dto;
using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly UnitOfWork _unitOfWork;
        public AssignmentService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Assign an asset
        public async Task<bool> AssignAssetAsync(int assetId, AssignAssetDto dto)
        {
            // 1. Check asset exists
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);

            if (asset == null)
                return false;

            // 2. Check user exists
            var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            if (user == null)
                return false;
            // 3. Assign asset to user
            asset.AssignedToId = dto.UserId;

            // 4. Change asset status
            asset.Status = AssetStatus.Assigned;

            // 5. Update asset
            _unitOfWork.Assets.Update(asset);

            // 6. Save changes
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // Unassign an asset
        public async Task<bool> UnassignAssetAsync(int assetId)
        {
            // 1. Check asset exists
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);

            if (asset == null)
                return false;

            // 2. Remove assigned user
            asset.AssignedToId = null;

            // 3. Make asset available
            asset.Status = AssetStatus.Available;

            // 4. Update asset
            _unitOfWork.Assets.Update(asset);

            // 5. Save changes
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}