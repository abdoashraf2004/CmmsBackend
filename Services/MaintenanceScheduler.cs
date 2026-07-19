using CmmsBackend.Data;
using CmmsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace CmmsBackend.Services;

public class MaintenanceScheduler : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MaintenanceScheduler> _logger;

    public MaintenanceScheduler(IServiceProvider serviceProvider, ILogger<MaintenanceScheduler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Maintenance Scheduler Background Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Checking for overdue asset maintenance schedules...");
            
            try
            {
                await CheckAndScheduleMaintenanceAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while running the Maintenance Scheduler.");
            }

            // Run once every 24 hours (or adjust for testing)
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }

    private async Task CheckAndScheduleMaintenanceAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CmmsDbContext>();

        var today = DateTime.Today;

        // Fetch assets that are active and their next maintenance date is today or in the past
        var overdueAssets = await context.Assets
            .Where(a => a.Status == AssetStatus.Active && a.NextMaintenanceDate <= today)
            .ToListAsync();

        if (overdueAssets.Count == 0)
        {
            _logger.LogInformation("No overdue maintenance schedules found.");
            return;
        }

        foreach (var asset in overdueAssets)
        {
            _logger.LogWarning("Asset '{AssetName}' (ID: {AssetId}) is overdue for maintenance! Auto-creating Work Order.", asset.Name, asset.Id);

            // Create preventative work order
            var workOrder = new WorkOrder
            {
                AssetId = asset.Id,
                Title = $"Preventative Maintenance - {asset.Name}",
                Description = $"Auto-generated preventative maintenance based on schedule. Location: {asset.Location}.",
                Priority = WorkOrderPriority.High,
                Status = WorkOrderStatus.Open,
                ScheduledDate = DateTime.Today.AddDays(2),
                TechnicianName = "Pending Assignment",
                TechnicianEmail = "maintenance-team@company.com"
            };

            context.WorkOrders.Add(workOrder);

            // Update next maintenance date (e.g., schedule for 90 days from now)
            asset.NextMaintenanceDate = DateTime.Today.AddDays(90);
        }

        await context.SaveChangesAsync();
        _logger.LogInformation("Successfully processed {Count} automated work orders.", overdueAssets.Count);
    }
}
