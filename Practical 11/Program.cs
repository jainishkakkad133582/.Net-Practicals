using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CampusDatabase")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ServiceRequests}/{action=Index}/{id?}");
app.MapControllers();

// Create the database and add a few records for the first demonstration.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CampusDbContext>();
    db.Database.EnsureCreated();

    if (!db.ServiceRequests.Any())
    {
        db.ServiceRequests.AddRange(
            new ServiceRequest
            {
                StudentName = "Aarav Patel",
                EnrollmentNo = "CE24001",
                Category = "IT Support",
                Description = "Wi-Fi is not connecting in the computer laboratory.",
                Status = "In Progress",
                CreatedAt = DateTime.Now.AddDays(-1)
            },
            new ServiceRequest
            {
                StudentName = "Diya Shah",
                EnrollmentNo = "CE24002",
                Category = "Facilities",
                Description = "The light in classroom C-204 is not working.",
                Status = "Pending",
                CreatedAt = DateTime.Now.AddHours(-5)
            },
            new ServiceRequest
            {
                StudentName = "Krish Mehta",
                EnrollmentNo = "IT24003",
                Category = "Library",
                Description = "Request to repair a damaged study desk.",
                Status = "Resolved",
                CreatedAt = DateTime.Now.AddDays(-2)
            });

        db.SaveChanges();
    }
}

app.Run();
