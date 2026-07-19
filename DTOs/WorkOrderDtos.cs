using CmmsBackend.Models;

namespace CmmsBackend.DTOs;

public record WorkOrderResponseDto(
    int Id,
    int AssetId,
    string AssetName,
    string Title,
    string Description,
    WorkOrderPriority Priority,
    WorkOrderStatus Status,
    DateTime CreatedAt,
    DateTime ScheduledDate,
    DateTime? CompletedDate,
    string? TechnicianName,
    string? TechnicianEmail
);

public record CreateWorkOrderDto(
    int AssetId,
    string Title,
    string Description,
    WorkOrderPriority Priority,
    DateTime ScheduledDate,
    string? TechnicianName,
    string? TechnicianEmail
);

public record UpdateWorkOrderStatusDto(
    WorkOrderStatus Status
);

public record AssignTechnicianDto(
    string TechnicianName,
    string TechnicianEmail
);
