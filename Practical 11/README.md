# Smart Campus Service Desk

Practical 11: Develop Smart Campus Service Portal - Feature Extension (Integrate MVC + Database + API).

A small ASP.NET Core MVC application and REST API for campus service requests. Both controllers use the same Entity Framework Core `CampusDbContext` and the same SQLite database.

## Requirements

- .NET 10 SDK
- Visual Studio 2026 or Visual Studio Code
- Internet connection for the first NuGet restore

.NET 10 is used as the supported LTS target. The only NuGet dependency is `Microsoft.EntityFrameworkCore.Sqlite`.

## Run

1. Open `SmartCampusPortal.sln` in Visual Studio, or open this folder in Visual Studio Code.
2. Open a terminal in the folder containing `SmartCampusPortal.csproj`.
3. Run:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Open `https://localhost:7280` (or the HTTP address `http://localhost:5280`).
5. The SQLite database `smart-campus.db` is created automatically. Three demonstration requests are inserted only when the table is empty.

## MVC pages

- `/ServiceRequests` - list and search service requests; update a request status.
- `/ServiceRequests/Create` - submit a new service request.

## REST API

Base route: `/api/service-requests`

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/service-requests` | List all requests |
| GET | `/api/service-requests/{id}` | Get one request |
| POST | `/api/service-requests` | Create a request |
| PATCH | `/api/service-requests/{id}/status` | Change status |

Use the included `SmartCampusPortal.http` file in Visual Studio or another HTTP client to test the API. Valid statuses are `Pending`, `In Progress`, and `Resolved`.

## Data flow

- MVC form -> `ServiceRequestsController` -> `CampusDbContext` -> SQLite.
- REST request -> `ServiceRequestsApiController` -> `CampusDbContext` -> the same SQLite database.
- Refreshing the MVC list after an API write (or calling GET after an MVC write) shows the shared record.

## Project structure

```text
SmartCampusPortal/
|-- Controllers/
|   |-- ServiceRequestsController.cs
|   `-- ServiceRequestsApiController.cs
|-- Data/
|   `-- CampusDbContext.cs
|-- Models/
|   |-- ServiceRequest.cs
|   `-- ServiceRequestInput.cs
|-- Views/
|   |-- ServiceRequests/
|   |   |-- Index.cshtml
|   |   `-- Create.cshtml
|   |-- Shared/
|   |   `-- _Layout.cshtml
|   |-- _ViewImports.cshtml
|   `-- _ViewStart.cshtml
|-- wwwroot/css/site.css
|-- Properties/launchSettings.json
|-- Program.cs
|-- appsettings.json
|-- SmartCampusPortal.csproj
`-- SmartCampusPortal.http
```

## Notes

This is a teaching practical, not a production deployment. It intentionally omits authentication, role management, notifications, and file uploads to keep the MVC + database + API integration clear. `EnsureCreated` is used to create the database for the demonstration; use EF Core migrations for a production application.
