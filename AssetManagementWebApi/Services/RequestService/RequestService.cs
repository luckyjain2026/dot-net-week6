using AssetManagementSystem.Enums;
using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.DataAccess;
namespace AssetManagementWebApi.Services.RequestService
{
    public class RequestService : IRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        public RequestService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Employee requests an asset
        public async Task RequestAssetAsync(int userId,RequestAssetDto dto)
        {
            // 1. Check whether asset exists
            var asset = await _unitOfWork.Assets.GetByIdAsync(dto.AssetId);

            if (asset == null)
                throw new KeyNotFoundException(Constant.AssetNotFound);

            // 2. Check whether asset is available
            if (asset.Status != AssetStatus.Available)
                throw new InvalidOperationException(Constant.AssetNotAvailable);

            // 3. Check whether user exists
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException(Constant.UserNotFound);

            // 4. Check duplicate pending request
            var existingRequest = await _unitOfWork.AssetRequests.GetPendingRequestAsync(dto.AssetId, userId);

            if (existingRequest != null)
                throw new InvalidOperationException(Constant.AlreadyRequested);

            // 5. Create request
            var request = new AssetRequest
            {
                AssetId = dto.AssetId,
                UserId = userId,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pending
            };

            // 6. Add request
            await _unitOfWork.AssetRequests.AddAsync(request);

            // 7. Save
            await _unitOfWork.SaveChangesAsync();
        }


        // Employee sees own requests
        public async Task<IEnumerable<AssetRequestResponseDto>>GetMyRequestsAsync(int userId)
        {
            var requests = await _unitOfWork.AssetRequests.GetByUserIdAsync(userId);

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestId = r.Id,
                AssetId = r.AssetId,
                AssetName = r.Asset.Name,
                UserId = r.UserId,
                UserName = r.User.Name,
                RequestDate = r.RequestDate,
                Status = r.Status.ToString()
            });
        }


        // Admin sees all pending requests
        public async Task<IEnumerable<AssetRequestResponseDto>>GetPendingRequestsAsync()
        {
            var requests = await _unitOfWork.AssetRequests.GetPendingRequestsAsync();

            return requests.Select(r => new AssetRequestResponseDto
            {
                RequestId = r.Id,
                AssetId = r.AssetId,
                AssetName = r.Asset.Name,
                UserId = r.UserId,
                UserName = r.User.Name,
                RequestDate = r.RequestDate,
                Status = r.Status.ToString()
            });
        }


        // Admin approves request
        public async Task ApproveRequestAsync(int requestId)
        {
            // 1. Get request
            var request = await _unitOfWork.AssetRequests.GetByIdAsync(requestId);

            if (request == null)
                throw new KeyNotFoundException(Constant.RequestNotFound);

            // 2. Request must be pending
            if (request.Status != RequestStatus.Pending)
                throw new InvalidOperationException(Constant.RequestAlreadyProcessed);

            // 3. Check asset
            var asset = request.Asset;

            if (asset == null)
                throw new KeyNotFoundException(Constant.AssetNotFound);

            // 4. Asset must still be available
            if (asset.Status != AssetStatus.Available)
                throw new InvalidOperationException(Constant.AssetNoLongerAvailable);

            // 5. Approve request
            request.Status = RequestStatus.Approved;

            // 6. Assign asset
            asset.Status = AssetStatus.Assigned;
            asset.AssignedToId = request.UserId;

            // 7. Save both changes together
            await _unitOfWork.SaveChangesAsync();
        }


        // Admin rejects request
        public async Task RejectRequestAsync(int requestId)
        {
            // 1. Get request
            var request = await _unitOfWork.AssetRequests.GetByIdAsync(requestId);

            if (request == null)
                throw new KeyNotFoundException(Constant.RequestNotFound);

            // 2. Request must be pending
            if (request.Status != RequestStatus.Pending)
                throw new InvalidOperationException(Constant.RequestAlreadyProcessed);

            // 3. Reject request
            request.Status = RequestStatus.Rejected;

            // 4. Save
            await _unitOfWork.SaveChangesAsync();
        }
    }
}