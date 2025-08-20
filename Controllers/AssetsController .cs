using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs.Assets;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        /// <summary>
        /// Get all assets.
        /// </summary>
        /// <returns>List of all assets</returns>
        [HttpGet]
        [Authorize] 
        public async Task<IActionResult> GetAll()
        {
            var assets = await _assetService.GetAllAsync();
            return Ok(assets);
        }



        /// <summary>
        /// Get an asset by ID.
        /// </summary>
        /// <param name="id">Asset ID</param>
        /// <returns>Asset details</returns>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var asset = await _assetService.GetByIdAsync(id);
            if (asset == null)
                return NotFound();

            return Ok(asset);
        }



        /// <summary>
        /// Create a new asset (Admin only).
        /// </summary>
        /// <param name="dto">Asset data</param>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] AssetCreateDto dto)
        {
            var result = await _assetService.CreateAsync(dto);
            if (!result)
                return BadRequest("Asset could not be created");

            return Ok("Asset created successfully");
        }


        /// <summary>
        /// Update an existing asset (Admin only).
        /// </summary>
        /// <param name="id">Asset ID</param>
        /// <param name="dto">Updated asset data</param>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] AssetCreateDto dto)
        {
            var result = await _assetService.UpdateAsync(id, dto);
            if (!result)
                return NotFound();

            return Ok("Asset updated successfully");
        }


        /// <summary>
        /// Delete an asset (Admin only).
        /// </summary>
        /// <param name="id">Asset ID</param>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _assetService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return Ok("Asset deleted successfully");
        }
    }
}
