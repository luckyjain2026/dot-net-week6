using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;
using AssetManagementSystem.Enums;

namespace AssetManagementWebApi.Services
{
    public class RequestService : IRequestService
    {
        private readonly UnitOfWork _unitOfWork;

        public RequestService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> RequestAssetAsync(RequestAssetDto dto)
        {
            // 1. Check whether asset exists
            var asset = await _unitOfWork.Assets
                .GetByIdAsync(dto.AssetId);

            if (asset == null)
                return "AssetNotFound";


            // 2. Check whether user exists
            var user = await _unitOfWork.Users
                .GetByIdAsync(dto.UserId);

            if (user == null)
                return "UserNotFound";


            // 3. Check duplicate pending request
            var existingRequest = await _unitOfWork.AssetRequests
                .GetPendingRequestAsync(
                    dto.AssetId,
                    dto.UserId);

            if (existingRequest != null)
                return "AlreadyRequested";


            // 4. Create new request
            var request = new AssetRequest
            {
                AssetId = dto.AssetId,
                UserId = dto.UserId,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pending
            };


            // 5. Add request
            await _unitOfWork.AssetRequests
                .AddAsync(request);


            // 6. Save changes
            await _unitOfWork.SaveChangesAsync();

            return "Created";
        }
    }
}