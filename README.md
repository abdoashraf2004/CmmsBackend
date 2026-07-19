# CMMS Backend (Computerized Maintenance Management System)

A clean, robust, and production-ready **Computerized Maintenance Management System (CMMS) Backend** built with **ASP.NET Core 10.0** and **Entity Framework Core**. 

This system manages physical industrial assets, maintenance work orders, spare parts warehouse stock, and includes an automated scheduler for preventative maintenance.

---

## 🚀 Key Features

*   **Asset Management (الأصول):** Registry of machinery/equipment, locations, purchase details, and maintenance health states.
*   **Work Order Flow (أوامر الصيانة):** Status workflow tracking from `Open` ➡️ `InProgress` ➡️ `Completed`. Automatically flags asset status as `UnderMaintenance` when work begins and returns to `Active` when completed.
*   **Inventory Control (قطع الغيار):** Tracks warehouse spare parts stock level, automatic warnings for items dropping below the threshold limit.
*   **Background Maintenance Scheduler:** A daily background job (`HostedService`) that automatically scans assets and generates corrective Work Orders for overdue devices.

---

## 🛠️ Tech Stack & Patterns

*   **Framework:** ASP.NET Core 10.0 Web API
*   **ORM:** Entity Framework Core 10.0
*   **Database:** SQL Server
*   **Background Tasks:** .NET `BackgroundService` with scoped database context resolution.
*   **API Documentation:** OpenAPI / Swagger UI
*   **Design Pattern:** Repository-style service layer separating Controllers from Data Access.

---

## 📁 Project Structure

```
CmmsBackend/
├── Controllers/          # API Handlers
│   ├── AssetsController.cs
│   ├── WorkOrdersController.cs
│   └── InventoryController.cs
├── Services/             # Business Logic & Workflows
│   ├── AssetService.cs
│   ├── WorkOrderService.cs
│   ├── InventoryService.cs
│   └── MaintenanceScheduler.cs   # Background worker
├── Models/               # DB Entities & Enums
│   ├── Asset.cs
│   ├── WorkOrder.cs
│   └── SparePart.cs
├── DTOs/                 # Request/Response data contracts
│   ├── AssetDtos.cs
│   ├── WorkOrderDtos.cs
│   └── SparePartDtos.cs
├── Data/                 # DB context configuration & seed data
│   └── CmmsDbContext.cs
├── Program.cs            # App configuration & services registration
├── appsettings.json      # Connection strings & logger settings
└── CmmsBackend.csproj    # Project metadata & NuGet dependencies
```

---

## 🚀 Getting Started

### Prerequisites
*   .NET 10 SDK installed
*   SQL Server running locally (or adjust connection string in `appsettings.json`)

### 1. Database Setup & Migrations
Open your terminal (CMD, PowerShell, or Git Bash) inside the project folder and run:
```bash
# Add the EF core migration
dotnet ef migrations add InitialCreate

# Create the database and tables with seed data
dotnet ef database update
```

### 2. Run the API
Run the following command:
```bash
dotnet run
```
Once it builds and starts, navigate to the Swagger UI page:
👉 `http://localhost:5000/swagger` or `https://localhost:5001/swagger` (Check your terminal output for port details).

---

## 📦 How to Push this Project to Your GitHub

Follow these simple steps from your terminal to upload this code to a new repository on your GitHub account:

1. Go to [GitHub](https://github.com/) and create a **New Repository** called `CmmsBackend`. Do **NOT** initialize it with a README, license, or `.gitignore` (keep it empty).
2. Open your terminal inside this project directory (`C:\Users\B-TECK\CmmsBackend`) and run:
   ```bash
   # Initialize Git
   git init

   # Add all files
   git add .

   # Create the initial commit
   git commit -m "Initial commit: Complete CMMS Backend API"

   # Rename branch to main
   git branch -M main

   # Link your local repo to GitHub (Replace 'abdoashraf2004' with your GitHub username)
   git remote add origin https://github.com/abdoashraf2004/CmmsBackend.git

   # Push the code to GitHub
   git push -u origin main
   ```
