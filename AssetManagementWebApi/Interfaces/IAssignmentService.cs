using AssetManagementWebApi.Dto;
namespace AssetManagementWebApi.Interfaces
{
    public interface IAssignmentService
    {
        Task AssignAssetAsync(int assetId, AssignAssetDto dto);

        Task UnassignAssetAsync(int assetId);
    }
}