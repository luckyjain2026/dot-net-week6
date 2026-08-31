using AssetManagementWebApi.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.Services.AssignmentService;
namespace AssetManagementWebApi.Controllers
{

    /// <summary>
    /// Handles HTTP requests related to asset assignments.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Constant.Admin)]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        public AssignmentsController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        /// <summary>
        /// Assigns an asset to a user.
        /// </summary>
        /// <param name="assetId">The ID of the asset to assign.</param>
        /// <param name="dto">The data containing the user to whom the asset will be assigned.</param>
        /// <returns>A confirmation message when the asset is successfully assigned.</returns>
        [HttpPost("{assetId:int}")]
        public async Task<IActionResult> AssignAsset(int assetId, [FromBody] AssignAssetDto dto)
        {
            if (assetId <= 0)
                return BadRequest(Constant.InvalidAssetId);

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            await _assignmentService.AssignAssetAsync(assetId, dto);
            return Ok(Constant.AssetAssigned);
        }


        /// <summary>
        /// Removes the assignment of an asset from a user.
        /// </summary>
        /// <param name="assetId">The ID of the asset to unassign.</param>
        /// <returns>No content when the asset is successfully unassigned.</returns>
        [HttpDelete("Unassign/{assetId:int}")]
        public async Task<IActionResult> UnassignAsset(int assetId)
        {
            if (assetId <= 0)
                return BadRequest(Constant.InvalidAssetId);
            await _assignmentService.UnassignAssetAsync(assetId);
            return NoContent();
        }
    }
}