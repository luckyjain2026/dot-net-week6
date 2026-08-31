using AssetManagementWebApi.Dto;

namespace AssetManagementWebApi.Services.RequestService
{
    public interface IRequestService
    {
        Task RequestAssetAsync(int userId,RequestAssetDto dto);

        Task<IEnumerable<AssetRequestResponseDto>> GetMyRequestsAsync(
            int userId);

        Task<IEnumerable<AssetRequestResponseDto>> GetPendingRequestsAsync();

        Task ApproveRequestAsync(int requestId);

        Task RejectRequestAsync(int requestId);
    }
}