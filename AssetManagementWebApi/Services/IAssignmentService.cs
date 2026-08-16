using AssetManagementWebApi.Dto;
namespace AssetManagementWebApi.Services
{
    public interface IAssignmentService
    {
        Task<bool> AssignAssetAsync(int assetId, AssignAssetDto dto);

        Task<bool> UnassignAssetAsync(int assetId);
    }
}