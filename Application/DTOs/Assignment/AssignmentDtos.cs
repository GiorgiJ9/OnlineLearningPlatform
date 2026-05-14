using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Assignment;

public record CreateAssignmentRequest(
    [Required, MaxLength(200)] string Title,
    [Required] string Description,
    [Required] DateTime DueDate,
    [Range(1, 100)] int MaxScore = 100
);

public record SubmitAssignmentRequest(
    [Required] string Content,
    string? FileUrl
);

public record GradeSubmissionRequest(
    [Required, Range(0, 100)] int Score,
    string? Feedback
);

public record AssignmentDto(
    Guid Id,
    Guid CourseId,
    string Title,
    string Description,
    DateTime DueDate,
    int MaxScore,
    int SubmissionsCount,
    DateTime CreatedAt
);

public record SubmissionDto(
    Guid Id,
    Guid AssignmentId,
    Guid StudentId,
    string StudentFullName,
    string Content,
    string? FileUrl,
    SubmissionStatus Status,
    int? Score,
    string? Feedback,
    DateTime SubmittedAt
);
