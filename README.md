# Inventory

Inventory is a modular inventory management ERP built with ASP.NET Core, PostgreSQL, Dapper, FluentMigrator, and Vue 3.

## Backend

Requirements:

- .NET 10 SDK
- PostgreSQL 16 or later

Development PostgreSQL host, port, database, and username are configured in
`server/Inventory.API/appsettings.Development.json`. The password is stored locally
using .NET User Secrets (not in a tracked settings file):

```bash
dotnet user-secrets set "Database:Password" "<your-postgres-password>" \
  --project server/Inventory.API/Inventory.API.csproj
```

All database access and migrations read the same resolved connection from the shared
configuration/connection factory. `Database__ConnectionString` can override all
connection fields when needed. Never commit passwords or populated connection strings.

Configure authentication secrets and the first administrator using User Secrets:

```bash
dotnet user-secrets set "Authentication:JwtSigningKey" "<random-secret-at-least-32-bytes>" \
  --project server/Inventory.API/Inventory.API.csproj
dotnet user-secrets set "Authentication:BootstrapAdmin:Username" "admin" \
  --project server/Inventory.API/Inventory.API.csproj
dotnet user-secrets set "Authentication:BootstrapAdmin:Password" "<strong-password-at-least-12-characters>" \
  --project server/Inventory.API/Inventory.API.csproj
```

If no JWT key is set in Development, the API generates a temporary key so it can start;
all login sessions will expire when the API restarts. Configure a User Secrets key to
keep tokens valid across restarts. Production requires an explicitly configured key.

In Development, the administrator is created after migrations if the configured username
does not already exist. Its password is stored as a hash; the bootstrap secret will not
change an existing account's password.
Start the API and client, then sign in at `http://localhost:5173/auth/login` with the
bootstrap username and password configured above.

For normal local development, run `npm run dev` from `client`. It starts
`Inventory.API` on port 5258, waits until the API is ready, and then starts the
Vite client. Stop both processes with Ctrl+C. If the API is already running, the
client reuses it.

Set `VITE_API_BASE_URL` in `client/.env` to the API address for your machine,
for example `http://192.168.1.127:5258/api/v1`. The Vite proxy follows this
address, and the API binds to all network interfaces on port 5258.

Build and test:

```bash
cd server
dotnet build Inventory.sln
dotnet test Inventory.sln
```

Run migrations:

```bash
cd server/Inventory.API
dotnet run --launch-profile http -- migrate
```

Run this once for a new database. It applies the schema migrations and creates the
configured bootstrap administrator if that username does not already exist. Set the
database password and `Authentication:BootstrapAdmin:Username` / `Password` in User
Secrets first. Development startup migrations are disabled; rerun the command only
when applying new migrations.

Run the API:

```bash
cd server/Inventory.API
dotnet run
```

The Development launch profile uses polling for .NET file watching to avoid Linux
inotify limits. Vite also uses polling for file watching to avoid watcher limits.
If running the API without the launch profile, use:

```bash
DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet run
```

The explicit `dotnet run -- migrate` command exits with an error status on failure.
Production startup migrations remain disabled unless explicitly enabled in configuration.

## LAN / IP Address Access

The backend binds to `0.0.0.0:5258` and the frontend binds to `0.0.0.0:5173`.
The frontend proxies `/api/v1` to the backend.

```bash
cd client
npm run dev -- --host 0.0.0.0

```

[![Architecture diagram of veeramuthumari/inventary_management](https://gitdiagram.com/veeramuthumari/inventary_management/diagram.png)](https://gitdiagram.com/veeramuthumari/inventary_management?utm_source=readme&utm_medium=picture)

This starts both services. Open `http://<server-ip>:5173` from another device on
the network.
