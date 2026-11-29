using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Models;

namespace StudentManagementApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);
            entity.HasIndex(student => student.EnrollmentNo).IsUnique();
            entity.Property(student => student.EnrollmentNo).HasMaxLength(20).IsRequired();
            entity.Property(student => student.FullName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(120).IsRequired();
            entity.Property(student => student.Department).HasMaxLength(60).IsRequired();
            entity.Property(student => student.CGPA).HasPrecision(4, 2);
        });
    }
}
