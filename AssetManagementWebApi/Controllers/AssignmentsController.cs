using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;
        public AssignmentsController(
            IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // POST: api/Assignments/5
        // Assign Asset
        [HttpPost("{assetId:int}")]
        public async Task<IActionResult> Assign(
            int assetId,
            [FromBody] AssignAssetDto dto)
        {
            if (assetId <= 0)
                return BadRequest("Invalid asset ID.");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = await _assignmentService.AssignAssetAsync(assetId, dto);

            if (!result)
                return NotFound("Asset or User not found.");

            return Ok("Asset assigned successfully.");
        }


        // DELETE: api/Assignments/Unassign/5
        // Unassign Asset
        [HttpDelete("Unassign/{assetId:int}")]
        public async Task<IActionResult> Unassign(int assetId)
        {
            if (assetId <= 0)
                return BadRequest("Invalid asset ID.");

            var result = await _assignmentService.UnassignAssetAsync(assetId);
            if (!result)
                return NotFound("Asset not found.");

            return NoContent();
        }
    }
}