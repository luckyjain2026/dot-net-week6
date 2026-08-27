using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssetManagementWebApi.Constants;
namespace AssetManagementWebApi.Controllers
{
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

        // POST: api/Assignments/5
        // Assign Asset
        [HttpPost("{assetId:int}")]
        public async Task<IActionResult> Assign(int assetId, [FromBody] AssignAssetDto dto)
        {
            if (assetId <= 0)
                return BadRequest(Constant.InvalidAssetId);

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            await _assignmentService.AssignAssetAsync(assetId, dto);
            return Ok(Constant.AssetAssigned);
        }


        // DELETE: api/Assignments/Unassign/5
        // Unassign Asset
        [HttpDelete("Unassign/{assetId:int}")]
        public async Task<IActionResult> Unassign(int assetId)
        {
            if (assetId <= 0)
                return BadRequest(Constant.InvalidAssetId);
            await _assignmentService.UnassignAssetAsync(assetId);
            return NoContent();
        }
    }
}