# Product Inventory Management System (ASP.NET Core 8)

## Overview
This is a minimal, secure, and extensible Product Inventory Management System built with:
- ASP.NET Core 8 Web API
- Entity Framework Core (code-first)
- SQL Server (connection via appsettings)
- JWT Authentication with role-based authorization (Administrator, User)
- Serilog logging
- In-memory caching for frequently requested data
- Asynchronous programming patterns
- Swagger/OpenAPI for documentation

This scaffold is intended to be a ready-to-run starting point. See Setup below.

## What is included
- Source code for the Web API (`ProductInventory.Api`)
- Entity models, DTOs, services, and controllers (Product, Category, Inventory, InventoryTransaction, User)
- Database seeding (initial admin user & sample products)
- README with setup instructions and how to run migrations and seed data

## Quick start
1. Install .NET 8 SDK (or .NET 6 if you prefer — change TargetFramework in csproj).
2. Update `appsettings.json` connection string and JWT secret.
3. From terminal in `ProductInventory.Api` folder:
   - `dotnet restore`
   - `dotnet ef migrations add Initial` (requires dotnet-ef tools)
   - `dotnet ef database update`
   - `dotnet run`
4. Open Swagger UI: `https://localhost:7243/swagger/index.html` (port may vary)

## Notes
- Passwords are hashed with salt using ASP.NET Identity-style approach (Rfc2898DeriveBytes).
- For demos, the seed admin user credentials are:
  - email: admin@local.test
  - password: Admin!234
- Use `dotnet user-secrets` or environment variables to store sensitive configuration in production.

