using CmmsBackend.DTOs;
using CmmsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CmmsBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly IAssetService _assetService;

    public AssetsController(IAssetService assetService)
    {
        _assetService = assetService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetAssets()
    {
        var assets = await _assetService.GetAllAssetsAsync();
        return Ok(assets);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetResponseDto>> GetAsset(int id)
    {
        var asset = await _assetService.GetAssetByIdAsync(id);
        if (asset == null)
        {
            return NotFound(new { message = $"Asset with ID {id} not found." });
        }
        return Ok(asset);
    }

    [HttpPost]
    public async Task<ActionResult<AssetResponseDto>> CreateAsset(CreateAssetDto dto)
    {
        var created = await _assetService.CreateAssetAsync(dto);
        return CreatedAtAction(nameof(GetAsset), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AssetResponseDto>> UpdateAsset(int id, UpdateAssetDto dto)
    {
        var updated = await _assetService.UpdateAssetAsync(id, dto);
        if (updated == null)
        {
            return NotFound(new { message = $"Asset with ID {id} not found." });
        }
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var deleted = await _assetService.DeleteAssetAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Asset with ID {id} not found." });
        }
        return NoContent();
    }
}
