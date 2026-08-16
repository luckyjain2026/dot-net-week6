using AssetManagementWebApi.Dto;

namespace AssetManagementWebApi.Services
{
    public interface IRequestService
    {
        Task<string> RequestAssetAsync(RequestAssetDto dto);
    }
}