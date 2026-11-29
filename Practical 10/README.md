# Student Management REST API

**Practical 10 - Build Student Management REST API using ASP.NET Core**  
**Topics:** Middleware, API, Project Structure

A controller-based ASP.NET Core Web API that performs student CRUD operations, stores records in SQLite through Entity Framework Core, validates request data, and uses custom middleware for request logging and exception handling.

## Requirements

- .NET 10 SDK
- Visual Studio 2026, Visual Studio Code, or another C# editor
- Internet access for the first NuGet package restore

The project targets `net10.0`. .NET 10 is the current LTS release line. The SQLite database file is created automatically the first time the API starts.

## Run the project

Open a terminal in this folder and run:

```bash
dotnet --version
dotnet restore
dotnet run
```

Open the Swagger UI shown in the terminal. With the supplied launch profile, it is normally:

- `https://localhost:7180/swagger`
- `http://localhost:5180/swagger` (redirects to HTTPS)

If the HTTPS development certificate is not trusted, run:

```bash
dotnet dev-certs https --trust
```

The API creates `student-management.db` in the project working directory and inserts three sample students when the database is empty. Existing records are not overwritten on later starts.

## Project structure

```text
StudentManagementApi/
├── Controllers/
│   └── StudentsController.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DatabaseSeeder.cs
├── DTOs/
│   ├── StudentRequestDto.cs
│   └── StudentResponseDto.cs
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   └── RequestLoggingMiddleware.cs
├── Models/
│   └── Student.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   ├── IStudentService.cs
│   └── StudentService.cs
├── StudentManagementApi.csproj
├── StudentManagementApi.http
├── appsettings.json
└── Program.cs
```

## API endpoints

| Method | Endpoint | Purpose | Success response |
|---|---|---|---|
| GET | `/api/students` | Get all students | 200 OK |
| GET | `/api/students?search=Computer` | Search by enrollment number, name, or department | 200 OK |
| GET | `/api/students/{id}` | Get one student | 200 OK |
| POST | `/api/students` | Add a student | 201 Created |
| PUT | `/api/students/{id}` | Update a student | 200 OK |
| DELETE | `/api/students/{id}` | Delete a student | 204 No Content |

### Request body for POST and PUT

```json
{
  "enrollmentNo": "CE24004",
  "fullName": "Riya Desai",
  "email": "riya.desai@example.com",
  "department": "Computer Engineering",
  "semester": 5,
  "cgpa": 8.95
}
```

Validation rules: enrollment number, name, email, and department are required; email must be valid; semester must be from 1 to 8; CGPA must be from 0 to 10; and enrollment number must be unique.

## Testing

1. Run the application.
2. Open `/swagger` and expand `Students`.
3. Execute `GET /api/students` to view the seeded records.
4. Execute `POST /api/students` with the sample JSON above.
5. Execute `GET /api/students/{id}` and `PUT /api/students/{id}`.
6. Execute `DELETE /api/students/{id}`.
7. Try an invalid email, an out-of-range CGPA, or a duplicate enrollment number to verify validation and conflict responses.

The same requests are saved in `StudentManagementApi.http` for use in Visual Studio or an HTTP client extension in VS Code.

## Middleware flow

```text
HTTP Request
     |
     v
ExceptionHandlingMiddleware
     |
     v
RequestLoggingMiddleware
     |
     v
HTTPS Redirection / Authorization
     |
     v
StudentsController
     |
     v
IStudentService -> StudentService
     |
     v
AppDbContext -> SQLite Database
     |
     v
HTTP Response
```

- **ExceptionHandlingMiddleware:** catches unhandled exceptions, writes a consistent Problem Details response with status 500, and logs the exception. Detailed exception text is included only in Development.
- **RequestLoggingMiddleware:** records the HTTP method, request path, response status code, and elapsed time.

## Notes

- This is a classroom practical. `Database.EnsureCreated()` is used to create the SQLite database automatically; it is not a replacement for EF Core migrations in a production application.
- `StudentRequestDto` separates API input from the database entity and applies validation attributes.
- `StudentService` contains database and mapping logic, keeping the controller focused on HTTP status codes and routing.
