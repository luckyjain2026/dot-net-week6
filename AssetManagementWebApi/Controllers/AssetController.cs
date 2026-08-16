using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Models;
using AssetManagementWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetController : ControllerBase
    {
        private readonly IAssetService _assetService;
        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        // GET: api/Asset
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assets = await _assetService.GetAllAssetsAsync();
            return Ok(assets);
        }
        // GET: api/Assets/available
        // List all available assets
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            var assets = await _assetService.GetAvailableAssetsAsync();
            return Ok(assets);
        }

        // GET: api/Asset/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);
            if (asset == null)
                return NotFound("Asset not found.");

            return Ok(asset);
        }

        // GET: api/Asset/search?search=Harry
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return BadRequest("Search value is required.");

            var assets = await _assetService.SearchAssetAsync(search);
            return Ok(assets);
        }

        // POST: api/Asset
        [HttpPost]
        public async Task<IActionResult> Create(CreateAssetDto dto)
        {
            var asset = await _assetService.CreateAssetAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = asset.Id }, asset);
        }

        // PUT: api/Asset/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAssetDto dto)
        {
            var result = await _assetService.UpdateAssetAsync(id, dto);
            if (!result)
                return NotFound("Asset not found.");

            return Ok("Asset updated successfully.");
        }

        // DELETE: api/Asset/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid asset ID.");

            var result = await _assetService.DeleteAssetAsync(id);

            if (result == "NotFound")
                return NotFound("Asset not found.");

            if (result == "Assigned")
                return Conflict("Asset is currently assigned and cannot be deleted.");

            return NoContent();
        }
    }
}