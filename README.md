# PROG6 Festival Tickets

ASP.NET Core MVC application for booking festival tickets with Identity roles, claims, EF Core Code First, MySQL/XAMPP, validation, tests and discount strategies.

## Project structure

- `Domain` - domain models, validation and pricing strategies
- `Web` - ASP.NET Core MVC app, EF Core DbContext, repositories, services, views and Identity
- `Tests` - xUnit tests for pricing and validation
- `docs` - assignment, rubric and assessment checklist

## Requirements

- .NET 9 SDK
- XAMPP with MySQL running on port `3306`

## Run

```powershell
dotnet restore
dotnet run --project Web
```

Open the URL shown in the terminal, usually `http://localhost:5088`.

## Test

```powershell
dotnet test
```

## Database

The default connection string is in `Web/appsettings.json` and uses:

```text
database=prog6_festival_tickets; user=root; password=
```

Migrations run automatically when the app starts. To run them manually:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update --project Web --startup-project Web
```

## Seed accounts

- Administrator: `admin@festival.test` / `Admin123!`
- Customer with loyalty card: `loyalty@festival.test` / `Customer123!`
- Customer: `customer@festival.test` / `Customer123!`
