using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.Middleware;
using StudentManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers and Swagger documentation.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register SQLite database and application services.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("StudentDatabase")));
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Create the database and insert sample students when the database is empty.
await DatabaseSeeder.SeedAsync(app.Services);

// Custom middleware: exception handling must be outside request logging.
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    message = "Student Management REST API is running.",
    documentation = "/swagger",
    studentsEndpoint = "/api/students"
}));

app.Run();
