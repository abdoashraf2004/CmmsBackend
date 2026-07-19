namespace CmmsBackend.Models;

public enum AssetStatus
{
    Active,
    UnderMaintenance,
    Inactive
}

public class Asset
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string SerialNumber { get; set; }
    
    public required string Location { get; set; }
    
    public AssetStatus Status { get; set; } = AssetStatus.Active;
    
    public DateTime PurchaseDate { get; set; }
    
    public DateTime NextMaintenanceDate { get; set; }

    // Navigation property
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
