using Microsoft.EntityFrameworkCore;
using CmmsBackend.Models;

namespace CmmsBackend.Data;

public class CmmsDbContext : DbContext
{
    public CmmsDbContext(DbContextOptions<CmmsDbContext> options) : base(options)
    {
    }

    public DbSet<Asset> Assets { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }
    public DbSet<SparePart> SpareParts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed some initial data for demonstrating the system in interviews
        modelBuilder.Entity<Asset>().HasData(
            new Asset 
            { 
                Id = 1, 
                Name = "Main AC Chiller A", 
                SerialNumber = "CH-98712-A", 
                Location = "Basement Room 102", 
                Status = AssetStatus.Active, 
                PurchaseDate = new DateTime(2024, 1, 15), 
                NextMaintenanceDate = DateTime.Today.AddDays(7) 
            },
            new Asset 
            { 
                Id = 2, 
                Name = "Backup Generator B", 
                SerialNumber = "GEN-4412-B", 
                Location = "Outdoor Compound East", 
                Status = AssetStatus.Active, 
                PurchaseDate = new DateTime(2023, 6, 20), 
                NextMaintenanceDate = DateTime.Today.AddDays(-1) // Overdue to demonstrate scheduler
            }
        );

        modelBuilder.Entity<SparePart>().HasData(
            new SparePart { Id = 1, Name = "Air Filter 40x40", PartNumber = "AF-4040", QuantityInStock = 12, MinStockThreshold = 5 },
            new SparePart { Id = 2, Name = "Oil Filter Heavy Duty", PartNumber = "OF-HD99", QuantityInStock = 3, MinStockThreshold = 4 } // Trigger warning threshold
        );
    }
}
