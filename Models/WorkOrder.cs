namespace CmmsBackend.Models;

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum WorkOrderStatus
{
    Open,
    InProgress,
    Completed,
    Cancelled
}

public class WorkOrder
{
    public int Id { get; set; }
    
    public int AssetId { get; set; }
    
    public Asset? Asset { get; set; }
    
    public required string Title { get; set; }
    
    public required string Description { get; set; }
    
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
    
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime ScheduledDate { get; set; }
    
    public DateTime? CompletedDate { get; set; }
    
    public string? TechnicianName { get; set; }
    
    public string? TechnicianEmail { get; set; }
}
