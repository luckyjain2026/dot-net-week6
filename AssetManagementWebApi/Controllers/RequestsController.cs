using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;
        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        // POST: api/Requests
        [HttpPost]
        public async Task<IActionResult> RequestAsset([FromBody] RequestAssetDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = await _requestService.RequestAssetAsync(dto);

            if (result == "AssetNotFound")
                return NotFound("Asset not found.");

            if (result == "UserNotFound")
                return NotFound("User not found.");

            if (result == "AlreadyRequested")
                return Conflict("You already have a pending request for this asset.");

            return StatusCode(StatusCodes.Status201Created,"Asset requested successfully.");
        }
    }
}