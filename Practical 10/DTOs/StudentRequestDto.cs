using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs;

// Used by both POST and PUT requests so that input validation stays consistent.
public class StudentRequestDto
{
    [Required]
    [StringLength(20, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9/-]+$", ErrorMessage = "Enrollment number can contain letters, numbers, / and - only.")]
    public string EnrollmentNo { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Department { get; set; } = string.Empty;

    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; }

    [Range(typeof(decimal), "0", "10", ErrorMessage = "CGPA must be between 0 and 10.")]
    public decimal CGPA { get; set; }
}
