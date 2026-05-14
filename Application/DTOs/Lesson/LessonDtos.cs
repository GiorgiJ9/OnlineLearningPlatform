using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lesson;

public record CreateLessonRequest(
    [Required, MaxLength(200)] string Title,
    [Required] string Content,
    string? AttachmentUrl,
    int OrderIndex = 0
);

public record UpdateLessonRequest(
    string? Title,
    string? Content,
    string? AttachmentUrl,
    int? OrderIndex
);

public record LessonDto(
    Guid Id,
    Guid CourseId,
    string Title,
    string Content,
    string? AttachmentUrl,
    int OrderIndex,
    DateTime CreatedAt
);
