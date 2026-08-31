using AssetManagementWebApi.Dto;
namespace AssetManagementWebApi.Services.AssignmentService
{
    public interface IAssignmentService
    {
        Task AssignAssetAsync(int assetId, AssignAssetDto dto);

        Task UnassignAssetAsync(int assetId);
    }
}