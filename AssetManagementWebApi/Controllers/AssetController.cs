using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Interfaces;
using AssetManagementWebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssetManagementWebApi.Constants;
namespace AssetManagementWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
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
            return Ok(asset);
        }

        // GET: api/Asset/search?search=Harry
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return BadRequest(Constant.SearchRequired);

            var assets = await _assetService.SearchAssetAsync(search);
            return Ok(assets);
        }

        // POST: api/Asset
        [HttpPost]
        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> Create(CreateAssetDto dto)
        {
            var asset = await _assetService.CreateAssetAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = asset.Id }, asset);
        }

        // PUT: api/Asset/5
        [HttpPut("{id}")]

        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> Update(int id, UpdateAssetDto dto)
        {
             await _assetService.UpdateAssetAsync(id, dto);
            return Ok(Constant.AssetUpdated);
        }

        // DELETE: api/Asset/5
        [HttpDelete("{id:int}")]

        [Authorize(Roles = Constant.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(Constant.InvalidAssetId);
             await _assetService.DeleteAssetAsync(id);
            return NoContent();
        }
    }
}