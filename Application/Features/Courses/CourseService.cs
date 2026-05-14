using Application.Common;
using Application.DTOs.Course;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;

namespace Application.Features.Courses;

public class CourseService : ICourseService
{
    private readonly IUserRepository _users;

    public CourseService(ICourseRepository courses, IEnrollmentRepository enrollments, IUserRepository users)
    {
        _courses = courses;
        _enrollments = enrollments;
        _users = users;
    }

    private readonly ICourseRepository _courses;
    private readonly IEnrollmentRepository _enrollments;

    public CourseService(ICourseRepository courses, IEnrollmentRepository enrollments)
    {
        _courses = courses;
        _enrollments = enrollments;
    }

    public async Task<ServiceResult<IEnumerable<CourseDto>>> GetAllAsync()
    {
        var list = await _courses.GetPublishedAsync();
        return ServiceResult<IEnumerable<CourseDto>>.Ok(list.Select(ToDto));
    }

    public async Task<ServiceResult<CourseDto>> GetByIdAsync(Guid id)
    {
        var course = await _courses.GetWithDetailsAsync(id);
        return course is null
            ? ServiceResult<CourseDto>.NotFound("Course not found.")
            : ServiceResult<CourseDto>.Ok(ToDto(course));
    }

    public async Task<ServiceResult<CourseDto>> CreateAsync(Guid teacherId, CreateCourseRequest req)
    {
        var course = new Course
        {
            Title = req.Title,
            Description = req.Description,
            Category = req.Category,
            Duration = req.Duration,
            Price = req.Price,
            TeacherId = teacherId
        };

        await _courses.AddAsync(course);
        await _courses.SaveChangesAsync();

        var created = await _courses.GetWithDetailsAsync(course.Id);
        return ServiceResult<CourseDto>.Created(ToDto(created!));
    }

    public async Task<ServiceResult<CourseDto>> UpdateAsync(Guid id, Guid requesterId, UpdateCourseRequest req)
    {
        var course = await _courses.GetWithDetailsAsync(id);
        if (course is null) return ServiceResult<CourseDto>.NotFound("Course not found.");

        var requester = await _users.GetByIdAsync(requesterId);
        if (course.TeacherId != requesterId && requester?.Role != UserRole.Admin)
            return ServiceResult<CourseDto>.Forbidden("You don't own this course.");

        if (req.Title is not null) course.Title = req.Title;
        if (req.Description is not null) course.Description = req.Description;
        if (req.Category is not null) course.Category = req.Category;
        if (req.Duration.HasValue) course.Duration = req.Duration.Value;
        if (req.Price.HasValue) course.Price = req.Price.Value;
        if (req.Status.HasValue) course.Status = req.Status.Value;
        course.UpdatedAt = DateTime.UtcNow;

        _courses.Update(course);
        await _courses.SaveChangesAsync();
        return ServiceResult<CourseDto>.Ok(ToDto(course));
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, Guid requesterId)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course is null) return ServiceResult.NotFound("Course not found.");
        if (course.TeacherId != requesterId) return ServiceResult.Forbidden("You don't own this course.");

        _courses.Delete(course);
        await _courses.SaveChangesAsync();
        return ServiceResult.NoContent();
    }

    public async Task<ServiceResult> EnrollAsync(Guid studentId, Guid courseId)
    {
        if (!await _courses.AnyAsync(c => c.Id == courseId))
            return ServiceResult.NotFound("Course not found.");

        if (await _enrollments.IsEnrolledAsync(studentId, courseId))
            return ServiceResult.Fail("Already enrolled in this course.");

        await _enrollments.AddAsync(new Enrollment { StudentId = studentId, CourseId = courseId });
        await _enrollments.SaveChangesAsync();
        return ServiceResult.Ok(201);
    }
    public async Task<ServiceResult<IEnumerable<CourseDto>>> GetAllForAdminAsync()
    {
        var list = await _courses.GetAllAsync();
        return ServiceResult<IEnumerable<CourseDto>>.Ok(list.Select(ToDto));
    }
    private static CourseDto ToDto(Course c) => new(
        c.Id,
        c.Title,
        c.Description,
        c.TeacherId,
        c.Teacher is not null ? $"{c.Teacher.FirstName} {c.Teacher.LastName}" : "",
        c.Category,
        c.Duration,
        c.Price,
        c.Status,
        c.Enrollments?.Count ?? 0,
        c.CreatedAt
    );
}
