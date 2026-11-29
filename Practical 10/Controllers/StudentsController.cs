using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.DTOs;
using StudentManagementApi.Services;

namespace StudentManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    // GET: /api/students or /api/students?search=computer
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<StudentResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StudentResponseDto>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var students = await studentService.GetAllAsync(search, cancellationToken);
        return Ok(students);
    }

    // GET: /api/students/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponseDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var student = await studentService.GetByIdAsync(id, cancellationToken);
        return student is null ? NotFound(new { message = "Student not found." }) : Ok(student);
    }

    // POST: /api/students
    [HttpPost]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponseDto>> Create(
        [FromBody] StudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var alreadyExists = await studentService.EnrollmentExistsAsync(
            request.EnrollmentNo, null, cancellationToken);

        if (alreadyExists)
        {
            return Conflict(new { message = "A student with this enrollment number already exists." });
        }

        var createdStudent = await studentService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdStudent.Id },
            createdStudent);
    }

    // PUT: /api/students/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponseDto>> Update(
        int id,
        [FromBody] StudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var alreadyExists = await studentService.EnrollmentExistsAsync(
            request.EnrollmentNo, id, cancellationToken);

        if (alreadyExists)
        {
            return Conflict(new { message = "Another student already uses this enrollment number." });
        }

        var updatedStudent = await studentService.UpdateAsync(id, request, cancellationToken);
        return updatedStudent is null ? NotFound(new { message = "Student not found." }) : Ok(updatedStudent);
    }

    // DELETE: /api/students/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await studentService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound(new { message = "Student not found." });
    }
}
