# Ecommerce Admin Panel (ASP.NET Core .NET 8)

Minimal Admin Panel with **n-tier architecture** + **Repository pattern** + **EF Core (SQL Server)**.

## Projects (n-tier)
- **EcommerceAdmin.Domain**: Entities (Category, Product, Order, OrderItem, Payment)
- **EcommerceAdmin.Application**: Repository + service interfaces, business services
- **EcommerceAdmin.Infrastructure**: EF Core DbContext + repository implementations
- **EcommerceAdmin.Web**: MVC UI (Admin Area) with full CRUD for Category & Product

## Quick Start
1. Open the solution folder in **Visual Studio 2022** (or VS Code).
2. Update `src/EcommerceAdmin.Web/appsettings.json` connection string if needed.
3. Create DB & tables using EF Core migrations:

### Option A (Visual Studio Package Manager Console)
Set **Default project** = `EcommerceAdmin.Infrastructure`, then run:
```
Add-Migration InitialCreate -StartupProject EcommerceAdmin.Web
Update-Database -StartupProject EcommerceAdmin.Web
```

### Option B (dotnet CLI)
From the repository root:
```
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p src/EcommerceAdmin.Infrastructure -s src/EcommerceAdmin.Web
dotnet ef database update -p src/EcommerceAdmin.Infrastructure -s src/EcommerceAdmin.Web
dotnet run --project src/EcommerceAdmin.Web
```

4. Browse: `/Admin` (it redirects to Admin Dashboard).

## What you get
- Category CRUD: List, Create, Edit, Delete, Details
- Product CRUD: List (with Category), Create/Edit with Category dropdown, Delete, Details
