using AssetManagementSystem.Enums;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.DataAccess;
using AssetManagementWebApi.Dto;
namespace AssetManagementWebApi.Services.AssignmentService
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AssignmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Assign an asset
        public async Task  AssignAssetAsync(int assetId, AssignAssetDto dto)
        {
            // 1. Check asset exists
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);
            if (asset == null)
                throw new KeyNotFoundException(Constant.AssetNotFound);

            // 2. Check user exists
            var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new KeyNotFoundException(Constant.UserNotFound);
            // 3. Assign asset to user
            asset.AssignedToId = dto.UserId;

            // 4. Change asset status
            asset.Status = AssetStatus.Assigned;

            // 5. Update asset
            _unitOfWork.Assets.Update(asset);

            // 6. Save changes
            await _unitOfWork.SaveChangesAsync();
        }

        // Unassign an asset
        public async Task UnassignAssetAsync(int assetId)
        {
            // 1. Check asset exists
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);

            if (asset == null)
                throw new KeyNotFoundException(Constant.AssetNotFound);
            // 2. Remove assigned user
            asset.AssignedToId = null;

            // 3. Make asset available
            asset.Status = AssetStatus.Available;

            // 4. Update asset
            _unitOfWork.Assets.Update(asset);

            // 5. Save changes
            await _unitOfWork.SaveChangesAsync();
        }
    }
}