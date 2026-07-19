namespace CmmsBackend.Models;

public class SparePart
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public required string PartNumber { get; set; }
    
    public int QuantityInStock { get; set; }
    
    public int MinStockThreshold { get; set; }
}
