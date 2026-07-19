using CmmsBackend.DTOs;
using CmmsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CmmsBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SparePartResponseDto>>> GetInventory()
    {
        var parts = await _inventoryService.GetAllPartsAsync();
        return Ok(parts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SparePartResponseDto>> GetPart(int id)
    {
        var part = await _inventoryService.GetPartByIdAsync(id);
        if (part == null)
        {
            return NotFound(new { message = $"Spare part with ID {id} not found." });
        }
        return Ok(part);
    }

    [HttpPost]
    public async Task<ActionResult<SparePartResponseDto>> CreatePart(CreateSparePartDto dto)
    {
        var created = await _inventoryService.CreatePartAsync(dto);
        return CreatedAtAction(nameof(GetPart), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/stock")]
    public async Task<ActionResult<SparePartResponseDto>> UpdateStock(int id, UpdateSparePartStockDto dto)
    {
        try
        {
            var updated = await _inventoryService.UpdateStockAsync(id, dto.QuantityToAddOrDeduct);
            if (updated == null)
            {
                return NotFound(new { message = $"Spare part with ID {id} not found." });
            }
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePart(int id)
    {
        var deleted = await _inventoryService.DeletePartAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Spare part with ID {id} not found." });
        }
        return NoContent();
    }
}
