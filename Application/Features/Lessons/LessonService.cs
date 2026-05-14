using Application.Common;
using Application.DTOs.Lesson;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

namespace Application.Features.Lessons;

public class LessonService : ILessonService
{
    private readonly ILessonRepository _lessons;
    private readonly ICourseRepository _courses;

    public LessonService(ILessonRepository lessons, ICourseRepository courses)
    {
        _lessons = lessons;
        _courses = courses;
    }

    public async Task<ServiceResult<IEnumerable<LessonDto>>> GetByCourseAsync(Guid courseId)
    {
        if (!await _courses.AnyAsync(c => c.Id == courseId))
            return ServiceResult<IEnumerable<LessonDto>>.NotFound("Course not found.");

        var list = await _lessons.GetByCourseAsync(courseId);
        return ServiceResult<IEnumerable<LessonDto>>.Ok(list.Select(ToDto));
    }

    public async Task<ServiceResult<LessonDto>> CreateAsync(Guid courseId, Guid teacherId, CreateLessonRequest req)
    {
        var course = await _courses.GetByIdAsync(courseId);
        if (course is null)              return ServiceResult<LessonDto>.NotFound("Course not found.");
        if (course.TeacherId != teacherId) return ServiceResult<LessonDto>.Forbidden("You don't own this course.");

        var order = req.OrderIndex > 0
            ? req.OrderIndex
            : await _lessons.GetNextOrderIndexAsync(courseId);

        var lesson = new Lesson
        {
            CourseId      = courseId,
            Title         = req.Title,
            Content       = req.Content,
            AttachmentUrl = req.AttachmentUrl,
            OrderIndex    = order
        };

        await _lessons.AddAsync(lesson);
        await _lessons.SaveChangesAsync();
        return ServiceResult<LessonDto>.Created(ToDto(lesson));
    }

    public async Task<ServiceResult<LessonDto>> UpdateAsync(Guid lessonId, Guid teacherId, UpdateLessonRequest req)
    {
        var lesson = await _lessons.GetByIdAsync(lessonId);
        if (lesson is null) return ServiceResult<LessonDto>.NotFound("Lesson not found.");

        var course = await _courses.GetByIdAsync(lesson.CourseId);
        if (course?.TeacherId != teacherId) return ServiceResult<LessonDto>.Forbidden("You don't own this course.");

        if (req.Title         is not null) lesson.Title         = req.Title;
        if (req.Content       is not null) lesson.Content       = req.Content;
        if (req.AttachmentUrl is not null) lesson.AttachmentUrl = req.AttachmentUrl;
        if (req.OrderIndex.HasValue)       lesson.OrderIndex    = req.OrderIndex.Value;
        lesson.UpdatedAt = DateTime.UtcNow;

        _lessons.Update(lesson);
        await _lessons.SaveChangesAsync();
        return ServiceResult<LessonDto>.Ok(ToDto(lesson));
    }

    public async Task<ServiceResult> DeleteAsync(Guid lessonId, Guid teacherId)
    {
        var lesson = await _lessons.GetByIdAsync(lessonId);
        if (lesson is null) return ServiceResult.NotFound("Lesson not found.");

        var course = await _courses.GetByIdAsync(lesson.CourseId);
        if (course?.TeacherId != teacherId) return ServiceResult.Forbidden("You don't own this course.");

        _lessons.Delete(lesson);
        await _lessons.SaveChangesAsync();
        return ServiceResult.NoContent();
    }

    private static LessonDto ToDto(Lesson l) => new(
        l.Id, l.CourseId, l.Title, l.Content, l.AttachmentUrl, l.OrderIndex, l.CreatedAt
    );
}
