using CmmsBackend.Data;
using CmmsBackend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<CmmsDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Register Application Services (Dependency Injection)
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

// 3. Register Background Services
builder.Services.AddHostedService<MaintenanceScheduler>();

// 4. Configure Controllers & Serialization
builder.Services.AddControllers();

// 5. Configure Swagger/OpenAPI (using standard Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "CMMS API Gateway", Version = "v1" });
});

// 6. CORS Policy (Allow frontend development access)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CMMS API Gateway v1");
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
