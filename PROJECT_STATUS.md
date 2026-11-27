# Inventory ERP - Project Status

## Current Phase

**Phase 1 – Project Foundation: Complete**

**Phase 2 – Frontend Foundation: Complete**

**Phase 4 – Master Module: Complete**

**Phase 6 – Purchase Module: Complete**

**Phase 7 – Sales Module: Complete**

**Phase 8 – Inventory and Stock Management: Complete**

## Backend Structure

- `server/Inventory.sln`
- `server/Inventory.API`
- `server/Inventory.BL`
- `server/Inventory.DAL`
- `server/Inventory.Core`
- `server/Inventory.Plugin.Abstractions`
- `server/Inventory.Reports`
- `server/Tests/Inventory.UnitTests`
- `server/Tests/Inventory.IntegrationTests`
- `server/Tests/Inventory.API.Tests`

## Implemented

- .NET 10 solution and project references
- Core API and database responses
- Base entity and pagination types
- Common exceptions and reusable enums
- Password hashing and file validation helpers
- PostgreSQL connection factory and options
- Dapper/Npgsql infrastructure
- Unit of Work and async PostgreSQL transaction manager
- FluentMigrator infrastructure inside `Inventory.BL/Migrations`
- Initial migration for the `inventory` PostgreSQL schema
- Production migration authorization guard
- Dedicated `migrate` command
- Serilog request and application logging
- Global exception middleware
- PostgreSQL health check
- OpenAPI endpoint
- Environment-based configuration

## Database Configuration

Set the connection string through configuration or environment variables:

```text
Database__ConnectionString=Host=...;Port=5432;Database=inventory;Username=...;Password=...
```

Never commit production credentials.

## Migration Command

```bash
cd server/Inventory.API
dotnet run -- migrate
```

Automatic startup migrations remain disabled by default.

## Verification

- Solution build: **Passed**
- Test projects: **Passed**
- Frontend production build: **Passed**
- Backend master module: **Implemented**
- Frontend master module: **Implemented**
- Backend purchase module: **Implemented**
- Frontend purchase module: **Implemented**
- Backend sales module: **Implemented**
- Frontend sales module: **Implemented**
- Backend inventory module: **Implemented**
- Frontend inventory module: **Implemented**

## Frontend Foundation

- Vue 3 with TypeScript and Vite
- Vuetify 3 ERP theme
- Pinia authentication and UI stores
- Axios API client with bearer-token and refresh-token handling
- Login and route authentication guard
- Main, auth, and dashboard layouts
- Permission-loaded backend menu architecture
- Reusable text, number, select, date, autocomplete, file, and search controls
- Reusable server data table, dialogs, confirmation dialog, pagination, alerts, loading, cards, and form actions
- Central validation rules and snackbar notifications

## Master Module

- FluentMigrator master migration for 24 PostgreSQL tables
- Parameterized Dapper repository with paged list, view, create, update, and soft-delete operations
- Shared master DTO, repository interface, service interface and implementation, and validator
- REST endpoints under `/api/v1/masters/{masterKey}`
- Generic frontend list, form, and view pages reused by all master types
- Master-specific extra fields supported through JSON data
- Master types include product, inventory, and general masters listed in the ERP specification

## Purchase Module

- Purchase requisition, purchase order, GRN, purchase invoice, purchase return, debit note, supplier payment, and cancellation
- Purchase document and line migrations with indexes, foreign keys, and duplicate-posting protection
- Supplier, stock ledger, and weighted-average stock balance foundation
- Parameterized Dapper repository with paginated lists and transactional create/update/post/cancel operations
- Central `IInventoryPostingService` used for GRN receipts and purchase returns
- Partial receipt quantity tracking and duplicate document posting protection
- Tax, document discount, additional charge, line discount, and partial payment data support
- Purchase register API and frontend report screen
- Reusable purchase list, form, and document detail Vue screens

## Sales Module

- Sales quotation, sales order, delivery challan, sales invoice, sales return, credit note, customer receipt, and cancellation
- Customer and sales document migrations with document and line details, posting protection, and customer ledger
- Parameterized Dapper repository with pagination, transactional create, update, post, cancel, and partial quantity updates
- Central inventory posting for delivery outward movements and sales-return inward movements
- Negative stock validation and row locking in stock balance posting
- Partial delivery and return quantity tracking
- Taxes, line/document discounts, additional charges, receipts, and customer outstanding calculation
- Sales register API and frontend report screen
- Reusable sales list, form, detail, and report Vue screens

## Inventory and Stock Management

- Opening, inward, outward, adjustment, stock/warehouse/branch transfer, reconciliation, and physical verification movements
- Stock reservation and release operations
- Inventory document and line migrations, reorder levels, reservation, reconciliation, and duplicate stock-post protection
- Centralized inventory posting service reused by purchase GRN/return and sales delivery/return workflows
- PostgreSQL row locking and negative-stock checks for outward and transfer movements
- Stock ledger history and weighted-average cost valuation
- Stock, ledger, and low-stock Dapper query APIs
- Inventory dashboard, movement list, and movement form Vue screens
- Automated weighted-average, stock-value, and inventory movement validation tests

## Remaining Work

Proceed to Phase 9 for financial management, then continue through the remaining documented phase order.

## Workspace Structure

- Requested root, backend, migration, test, documentation, scripts, and Docker folders reconciled.
- `docker-compose.yml` added with PostgreSQL environment-variable configuration.
- No production credentials are committed.

## LAN Running Configuration

- Backend launch binding: `http://0.0.0.0:5258`
- Frontend launch binding: `http://0.0.0.0:5173`
- Frontend API requests use `/api/v1` and are proxied to `127.0.0.1:5258`
- Detected workspace LAN address: `192.168.1.127`
- Backend OpenAPI and frontend HTML responded successfully over the LAN address

## Development Database Connection

- Development database: `veera_db`
- Host/port: `192.168.1.127:5433`
- Username: `postgres`
- Password is stored in the local .NET User Secrets store under `Database:Password`; it is not in source control.
- The Dapper connection factory and FluentMigrator both resolve the shared configuration value.
