using CmmsBackend.Data;
using CmmsBackend.DTOs;
using CmmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CmmsBackend.Services;

public interface IWorkOrderService
{
    Task<IEnumerable<WorkOrderResponseDto>> GetAllWorkOrdersAsync();
    Task<WorkOrderResponseDto?> GetWorkOrderByIdAsync(int id);
    Task<WorkOrderResponseDto?> CreateWorkOrderAsync(CreateWorkOrderDto dto);
    Task<WorkOrderResponseDto?> UpdateWorkOrderStatusAsync(int id, WorkOrderStatus status);
    Task<WorkOrderResponseDto?> AssignTechnicianAsync(int id, AssignTechnicianDto dto);
    Task<bool> DeleteWorkOrderAsync(int id);
}

public class WorkOrderService : IWorkOrderService
{
    private readonly CmmsDbContext _context;

    public WorkOrderService(CmmsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WorkOrderResponseDto>> GetAllWorkOrdersAsync()
    {
        var workOrders = await _context.WorkOrders
            .Include(w => w.Asset)
            .AsNoTracking()
            .ToListAsync();
            
        return workOrders.Select(MapToResponseDto);
    }

    public async Task<WorkOrderResponseDto?> GetWorkOrderByIdAsync(int id)
    {
        var workOrder = await _context.WorkOrders
            .Include(w => w.Asset)
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id);
            
        return workOrder == null ? null : MapToResponseDto(workOrder);
    }

    public async Task<WorkOrderResponseDto?> CreateWorkOrderAsync(CreateWorkOrderDto dto)
    {
        var assetExists = await _context.Assets.AnyAsync(a => a.Id == dto.AssetId);
        if (!assetExists) return null;

        var workOrder = new WorkOrder
        {
            AssetId = dto.AssetId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            ScheduledDate = dto.ScheduledDate,
            TechnicianName = dto.TechnicianName,
            TechnicianEmail = dto.TechnicianEmail,
            Status = WorkOrderStatus.Open
        };

        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        // Reload to get asset details
        await _context.Entry(workOrder).Reference(w => w.Asset).LoadAsync();

        return MapToResponseDto(workOrder);
    }

    public async Task<WorkOrderResponseDto?> UpdateWorkOrderStatusAsync(int id, WorkOrderStatus status)
    {
        var workOrder = await _context.WorkOrders
            .Include(w => w.Asset)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (workOrder == null) return null;

        workOrder.Status = status;

        if (status == WorkOrderStatus.Completed)
        {
            workOrder.CompletedDate = DateTime.UtcNow;
            
            // Business Rule: If work order is completed, set the Asset back to Active
            if (workOrder.Asset != null && workOrder.Asset.Status == AssetStatus.UnderMaintenance)
            {
                workOrder.Asset.Status = AssetStatus.Active;
            }
        }
        else if (status == WorkOrderStatus.InProgress)
        {
            // Business Rule: If work starts, set the Asset to UnderMaintenance
            if (workOrder.Asset != null && workOrder.Asset.Status == AssetStatus.Active)
            {
                workOrder.Asset.Status = AssetStatus.UnderMaintenance;
            }
        }
        else
        {
            workOrder.CompletedDate = null;
        }

        await _context.SaveChangesAsync();
        return MapToResponseDto(workOrder);
    }

    public async Task<WorkOrderResponseDto?> AssignTechnicianAsync(int id, AssignTechnicianDto dto)
    {
        var workOrder = await _context.WorkOrders
            .Include(w => w.Asset)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (workOrder == null) return null;

        workOrder.TechnicianName = dto.TechnicianName;
        workOrder.TechnicianEmail = dto.TechnicianEmail;

        await _context.SaveChangesAsync();
        return MapToResponseDto(workOrder);
    }

    public async Task<bool> DeleteWorkOrderAsync(int id)
    {
        var workOrder = await _context.WorkOrders.FindAsync(id);
        if (workOrder == null) return false;

        _context.WorkOrders.Remove(workOrder);
        await _context.SaveChangesAsync();
        return true;
    }

    private static WorkOrderResponseDto MapToResponseDto(WorkOrder workOrder) =>
        new(
            workOrder.Id,
            workOrder.AssetId,
            workOrder.Asset?.Name ?? "Unknown Asset",
            workOrder.Title,
            workOrder.Description,
            workOrder.Priority,
            workOrder.Status,
            workOrder.CreatedAt,
            workOrder.ScheduledDate,
            workOrder.CompletedDate,
            workOrder.TechnicianName,
            workOrder.TechnicianEmail
        );
}
