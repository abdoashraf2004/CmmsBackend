using CmmsBackend.DTOs;
using CmmsBackend.Models;
using CmmsBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CmmsBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _workOrderService;

    public WorkOrdersController(IWorkOrderService workOrderService)
    {
        _workOrderService = workOrderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetWorkOrders()
    {
        var workOrders = await _workOrderService.GetAllWorkOrdersAsync();
        return Ok(workOrders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderResponseDto>> GetWorkOrder(int id)
    {
        var workOrder = await _workOrderService.GetWorkOrderByIdAsync(id);
        if (workOrder == null)
        {
            return NotFound(new { message = $"Work order with ID {id} not found." });
        }
        return Ok(workOrder);
    }

    [HttpPost]
    public async Task<ActionResult<WorkOrderResponseDto>> CreateWorkOrder(CreateWorkOrderDto dto)
    {
        var created = await _workOrderService.CreateWorkOrderAsync(dto);
        if (created == null)
        {
            return BadRequest(new { message = $"Failed to create work order. Check if Asset ID {dto.AssetId} exists." });
        }
        return CreatedAtAction(nameof(GetWorkOrder), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<WorkOrderResponseDto>> UpdateStatus(int id, UpdateWorkOrderStatusDto dto)
    {
        var updated = await _workOrderService.UpdateWorkOrderStatusAsync(id, dto.Status);
        if (updated == null)
        {
            return NotFound(new { message = $"Work order with ID {id} not found." });
        }
        return Ok(updated);
    }

    [HttpPut("{id:int}/assign")]
    public async Task<ActionResult<WorkOrderResponseDto>> AssignTechnician(int id, AssignTechnicianDto dto)
    {
        var updated = await _workOrderService.AssignTechnicianAsync(id, dto);
        if (updated == null)
        {
            return NotFound(new { message = $"Work order with ID {id} not found." });
        }
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteWorkOrder(int id)
    {
        var deleted = await _workOrderService.DeleteWorkOrderAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Work order with ID {id} not found." });
        }
        return NoContent();
    }
}
