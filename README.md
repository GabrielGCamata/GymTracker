# GymTracker

ASP.NET Core API for tracking exercises and workout logs.

## Architecture

- CQRS handlers under `GymTracker/Application`
- Commands use Entity Framework Core for writes
- Queries use Dapper for reads
- PostgreSQL is the application database

## Local database

Start PostgreSQL:

```powershell
docker compose up -d postgres
```

Apply migrations:

```powershell
dotnet ef database update --project GymTracker
```

Run the API:

```powershell
dotnet run --project GymTracker
```

The default local connection string is:

```text
Host=localhost;Port=5432;Database=gymtracker;Username=postgres;Password=postgres
```
