using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Models;

namespace StudentManagementApi.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // EnsureCreated is used here to keep this classroom practical self-contained.
        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Students.AnyAsync())
        {
            return;
        }

        dbContext.Students.AddRange(
            new Student
            {
                EnrollmentNo = "CE24001",
                FullName = "Aarav Patel",
                Email = "aarav.patel@example.com",
                Department = "Computer Engineering",
                Semester = 5,
                CGPA = 8.70m
            },
            new Student
            {
                EnrollmentNo = "CE24002",
                FullName = "Diya Shah",
                Email = "diya.shah@example.com",
                Department = "Computer Engineering",
                Semester = 5,
                CGPA = 9.10m
            },
            new Student
            {
                EnrollmentNo = "IT24003",
                FullName = "Krish Mehta",
                Email = "krish.mehta@example.com",
                Department = "Information Technology",
                Semester = 5,
                CGPA = 8.25m
            });

        await dbContext.SaveChangesAsync();
    }
}
