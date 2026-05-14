using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Course;

public record CreateCourseRequest(
    [Required, MaxLength(200)] string Title,
    [Required] string Description,
    [Required] string Category,
    [Range(1, 10000)] int Duration,
    [Range(0, double.MaxValue)] decimal Price
);

public record UpdateCourseRequest(
    string? Title,
    string? Description,
    string? Category,
    int? Duration,
    decimal? Price,
    CourseStatus? Status
);

public record CourseDto(
    Guid Id,
    string Title,
    string Description,
    Guid TeacherId,
    string TeacherFullName,
    string Category,
    int Duration,
    decimal Price,
    CourseStatus Status,
    int EnrolledStudents,
    DateTime CreatedAt
);
