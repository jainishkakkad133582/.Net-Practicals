using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services;

public class StudentService(AppDbContext dbContext) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken)
    {
        IQueryable<Student> query = dbContext.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(student =>
                student.EnrollmentNo.Contains(term) ||
                student.FullName.Contains(term) ||
                student.Department.Contains(term));
        }

        var students = await query
            .OrderBy(student => student.Id)
            .ToListAsync(cancellationToken);

        return students.Select(MapToResponse).ToList();
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.Id == id, cancellationToken);

        return student is null ? null : MapToResponse(student);
    }

    public Task<bool> EnrollmentExistsAsync(
        string enrollmentNo,
        int? exceptStudentId,
        CancellationToken cancellationToken)
    {
        var normalizedEnrollmentNo = enrollmentNo.Trim();

        return dbContext.Students.AnyAsync(student =>
            student.EnrollmentNo == normalizedEnrollmentNo &&
            (!exceptStudentId.HasValue || student.Id != exceptStudentId.Value),
            cancellationToken);
    }

    public async Task<StudentResponseDto> CreateAsync(
        StudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var student = new Student
        {
            EnrollmentNo = request.EnrollmentNo.Trim(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim(),
            Semester = request.Semester,
            CGPA = request.CGPA,
            CreatedAtUtc = DateTime.UtcNow
        };

        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(student);
    }

    public async Task<StudentResponseDto?> UpdateAsync(
        int id,
        StudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var student = await dbContext.Students
            .FirstOrDefaultAsync(student => student.Id == id, cancellationToken);

        if (student is null)
        {
            return null;
        }

        student.EnrollmentNo = request.EnrollmentNo.Trim();
        student.FullName = request.FullName.Trim();
        student.Email = request.Email.Trim();
        student.Department = request.Department.Trim();
        student.Semester = request.Semester;
        student.CGPA = request.CGPA;

        await dbContext.SaveChangesAsync(cancellationToken);
        return MapToResponse(student);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students
            .FirstOrDefaultAsync(student => student.Id == id, cancellationToken);

        if (student is null)
        {
            return false;
        }

        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static StudentResponseDto MapToResponse(Student student)
    {
        return new StudentResponseDto
        {
            Id = student.Id,
            EnrollmentNo = student.EnrollmentNo,
            FullName = student.FullName,
            Email = student.Email,
            Department = student.Department,
            Semester = student.Semester,
            CGPA = student.CGPA,
            CreatedAtUtc = student.CreatedAtUtc
        };
    }
}
