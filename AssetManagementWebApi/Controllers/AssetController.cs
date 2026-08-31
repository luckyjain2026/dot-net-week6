using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.Services.AssetService;
namespace AssetManagementWebApi.Controllers
{
    /// <summary>
    /// Handles HTTP requests related to asset management.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _assetService;
        /// <summary>
        /// Initializes a new instance of the <see cref="AssetController"/> class.
        /// </summary>
        /// <param name="assetService">
        /// The service used to perform asset-related operations.
        /// </param>
        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }
        /// <summary>
        /// Retrieves all assets.
        /// </summary>
        /// <returns>A list of all assets.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllAssets()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }
        /// <summary>
        /// Retrieves all currently available assets.
        /// </summary>
        /// <returns>A list of available assets.</returns>
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableAssets()
        {
            var assets = await _assetService.GetAvailableAssetsAsync();
            return Ok(assets);
        }
        /// <summary>
        /// Retrieves an asset by its ID.
        /// </summary>
        /// <param name="id">The ID of the asset to retrieve.</param>
        /// <returns>The asset matching the specified ID.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssetById(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);
            return Ok(asset);
        }
        /// <summary>
        /// Searches for assets based on the provided search term.
        /// </summary>
        /// <param name="search">The search term used to find assets.</param>
        /// <returns>A list of assets matching the search term.</returns>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAssets([FromQuery] string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return BadRequest(Constant.SearchRequired);

            var assets = await _assetService.SearchAssetAsync(search);
            return Ok(assets);
        }

        /// <summary>
        /// Creates a new asset.
        /// </summary>
        /// <param name="dto">The data required to create the asset.</param>
        /// <returns>The newly created asset.</returns>
        [HttpPost]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> CreateAsset(CreateAssetDto dto)
        {
            var asset = await _assetService.CreateAssetAsync(dto);
            return CreatedAtAction(nameof(GetAssetById), new { id = asset.Id }, asset);
        }

        /// <summary>
        /// Updates an existing asset.
        /// </summary>
        /// <param name="id">The ID of the asset to update.</param>
        /// <param name="dto">The updated asset data.</param>
        /// <returns>A confirmation message indicating that the asset was updated.</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> UpdateAsset(int id, UpdateAssetDto dto)
        {
             await _assetService.UpdateAssetAsync(id, dto);
            return Ok(Constant.AssetUpdated);
        }

        /// <summary>
        /// Deletes an existing asset.
        /// </summary>
        /// <param name="id">The ID of the asset to delete.</param>
        /// <returns>No content if the asset is successfully deleted.</returns>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            if (id <= 0)
                return BadRequest(Constant.InvalidAssetId);
             await _assetService.DeleteAssetAsync(id);
            return NoContent();
        }
    }
}