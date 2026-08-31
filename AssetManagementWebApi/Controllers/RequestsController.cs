using AssetManagementWebApi.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.Services.RequestService;
namespace AssetManagementWebApi.Controllers
{
    /// <summary>
    /// Handles HTTP requests related to asset requests.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;
        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }


        /// <summary>
        /// Allows an employee to request an asset.
        /// </summary>
        /// <param name="dto">
        /// The asset request details.
        /// </param>
        /// <returns> A 201 Created response when the asset request is successfully created. </returns>
        [HttpPost]
        [Authorize(Roles = Constant.Employee)]
        public async Task<IActionResult> RequestAsset([FromBody] RequestAssetDto dto)
        {
            if (dto.AssetId <= 0)
                return BadRequest(Constant.InvalidAssetId);

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(Constant.InvalidRequestId);
            await _requestService.RequestAssetAsync(userId, dto);
            return StatusCode(StatusCodes.Status201Created, Constant.AssetRequestCreated);
        }


        /// <summary>
        /// Retrieves all asset requests made by the currently authenticated employee.
        /// </summary>
        /// <returns> A list of asset requests belonging to the current employee </returns>
        [HttpGet("my")]
        [Authorize(Roles = Constant.Employee)]
        public async Task<IActionResult> GetMyAssetRequests()
        {
            var userIdClaim =  User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(Constant.InvalidUserIdentity);

            var requests = await _requestService.GetMyRequestsAsync(userId);
            return Ok(requests);
        }


        /// <summary>
        /// Retrieves all pending asset requests.
        /// </summary>
        /// <returns> A list of pending asset requests. </returns>
        [HttpGet("pending")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> GetPendingAssetRequests()
        {
            var requests =  await _requestService.GetPendingRequestsAsync();

            return Ok(requests);
        }


        /// <summary>
        /// Approves an asset request and assigns the requested asset.
        /// </summary>
        /// <param name="requestId">
        /// The ID of the asset request to approve.
        /// </param>
        /// <returns>A confirmation message when the request is successfully approved. </returns>
        [HttpPut("{requestId}/approve")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> ApproveAssetRequest(int requestId)
        {
            if (requestId <= 0)
                return BadRequest(Constant.InvalidRequestId);
             await _requestService.ApproveRequestAsync(requestId);
            return Ok("Asset request approved and asset assigned successfully.");
        }


        /// <summary>
        /// Rejects an asset request.
        /// </summary>
        /// <param name="requestId">
        /// The ID of the asset request to reject.
        /// </param>
        /// <returns>A confirmation message when the request is successfully rejected. </returns>
        [HttpPut("{requestId}/reject")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> RejectAssetRequest(int requestId)
        {
            if (requestId <= 0)
                return BadRequest(Constant.InvalidRequestId);

              await _requestService.RejectRequestAsync(requestId);

            return Ok(Constant.AssetRequestRejected);
        }
    }
}