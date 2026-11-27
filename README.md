# Inventory

Inventory is a modular inventory management ERP built with ASP.NET Core, PostgreSQL, Dapper, FluentMigrator, and Vue 3.

## Backend

Requirements:

- .NET 10 SDK
- PostgreSQL 16 or later

Configure PostgreSQL through environment variables:

```bash
export Database__ConnectionString='Host=localhost;Port=5432;Database=inventory;Username=inventory;Password=change-me'
```

Build and test:

```bash
cd server
dotnet build Inventory.sln
dotnet test Inventory.sln
```

Run migrations:

```bash
cd server/Inventory.API
dotnet run -- migrate
```

Run the API:

```bash
cd server/Inventory.API
dotnet run
```
