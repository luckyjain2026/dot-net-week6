using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AssetManagementWebApi.Constants;
namespace AssetManagementWebApi.Controllers
{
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


        // POST: api/AssetRequests
        // Employee requests an asset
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


        // GET: api/AssetRequests/my
        // Employee sees own requests
        [HttpGet("my")]
        [Authorize(Roles = Constant.Employee)]
        public async Task<IActionResult> GetMyRequests()
        {
            var userIdClaim =  User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(Constant.InvalidUserIdentity);

            var requests = await _requestService.GetMyRequestsAsync(userId);
            return Ok(requests);
        }


        // GET: api/AssetRequests/pending
        // Admin sees pending requests
        [HttpGet("pending")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> GetPendingRequests()
        {
            var requests =  await _requestService.GetPendingRequestsAsync();

            return Ok(requests);
        }


        // PUT: api/AssetRequests/{requestId}/approve
        // Admin approves request
        [HttpPut("{requestId}/approve")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> ApproveRequest(int requestId)
        {
            if (requestId <= 0)
                return BadRequest(Constant.InvalidRequestId);
             await _requestService.ApproveRequestAsync(requestId);
            return Ok("Asset request approved and asset assigned successfully.");
        }


        // PUT: api/AssetRequests/{requestId}/reject
        // Admin rejects request
        [HttpPut("{requestId}/reject")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            if (requestId <= 0)
                return BadRequest(Constant.InvalidRequestId);

              await _requestService.RejectRequestAsync(requestId);

            return Ok(Constant.AssetRequestRejected);
        }
    }
}