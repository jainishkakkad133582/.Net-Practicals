using StudentManagementApi.DTOs;

namespace StudentManagementApi.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponseDto>> GetAllAsync(string? search, CancellationToken cancellationToken);
    Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> EnrollmentExistsAsync(string enrollmentNo, int? exceptStudentId, CancellationToken cancellationToken);
    Task<StudentResponseDto> CreateAsync(StudentRequestDto request, CancellationToken cancellationToken);
    Task<StudentResponseDto?> UpdateAsync(int id, StudentRequestDto request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
