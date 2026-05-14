using Application.Common;
using Application.DTOs.Assignment;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;

namespace Application.Features.Assignments;

public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository _assignments;
    private readonly ISubmissionRepository _submissions;
    private readonly ICourseRepository _courses;
    private readonly IEnrollmentRepository _enrollments;

    public AssignmentService(
        IAssignmentRepository assignments,
        ISubmissionRepository submissions,
        ICourseRepository courses,
        IEnrollmentRepository enrollments)
    {
        _assignments = assignments;
        _submissions = submissions;
        _courses = courses;
        _enrollments = enrollments;
    }

    public async Task<ServiceResult<IEnumerable<AssignmentDto>>> GetByCourseAsync(Guid courseId)
    {
        if (!await _courses.AnyAsync(c => c.Id == courseId))
            return ServiceResult<IEnumerable<AssignmentDto>>.NotFound("Course not found.");

        var list = await _assignments.GetByCourseAsync(courseId);
        return ServiceResult<IEnumerable<AssignmentDto>>.Ok(list.Select(ToDto));
    }

    public async Task<ServiceResult<AssignmentDto>> CreateAsync(Guid courseId, Guid teacherId, CreateAssignmentRequest req)
    {
        var course = await _courses.GetByIdAsync(courseId);
        if (course is null) return ServiceResult<AssignmentDto>.NotFound("Course not found.");
        if (course.TeacherId != teacherId) return ServiceResult<AssignmentDto>.Forbidden("You don't own this course.");

        var assignment = new Assignment
        {
            CourseId = courseId,
            Title = req.Title,
            Description = req.Description,
            DueDate = req.DueDate,
            MaxScore = req.MaxScore
        };

        await _assignments.AddAsync(assignment);
        await _assignments.SaveChangesAsync();
        return ServiceResult<AssignmentDto>.Created(ToDto(assignment));
    }

    public async Task<ServiceResult<SubmissionDto>> SubmitAsync(Guid assignmentId, Guid studentId, SubmitAssignmentRequest req)
    {
        var assignment = await _assignments.GetByIdAsync(assignmentId);
        if (assignment is null) return ServiceResult<SubmissionDto>.NotFound("Assignment not found.");

        if (!await _enrollments.IsEnrolledAsync(studentId, assignment.CourseId))
            return ServiceResult<SubmissionDto>.Forbidden("You are not enrolled in this course.");

        if (await _submissions.AnyAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId))
            return ServiceResult<SubmissionDto>.Fail("You already submitted this assignment.");

        var status = DateTime.UtcNow > assignment.DueDate
            ? SubmissionStatus.Late
            : SubmissionStatus.Submitted;

        var submission = new Submission
        {
            AssignmentId = assignmentId,
            StudentId = studentId,
            Content = req.Content,
            FileUrl = req.FileUrl,
            Status = status,
            SubmittedAt = DateTime.UtcNow
        };

        await _submissions.AddAsync(submission);
        await _submissions.SaveChangesAsync();
        return ServiceResult<SubmissionDto>.Created(ToSubmissionDto(submission));
    }

    public async Task<ServiceResult<SubmissionDto>> GradeAsync(Guid submissionId, Guid teacherId, GradeSubmissionRequest req)
    {
        var submission = await _submissions.GetByIdAsync(submissionId);
        if (submission is null) return ServiceResult<SubmissionDto>.NotFound("Submission not found.");

        var assignment = await _assignments.GetByIdAsync(submission.AssignmentId);
        var course = await _courses.GetByIdAsync(assignment!.CourseId);
        if (course?.TeacherId != teacherId) return ServiceResult<SubmissionDto>.Forbidden("You don't own this course.");

        submission.Score = req.Score;
        submission.Feedback = req.Feedback;
        submission.Status = SubmissionStatus.Graded;
        submission.UpdatedAt = DateTime.UtcNow;

        _submissions.Update(submission);
        await _submissions.SaveChangesAsync();
        return ServiceResult<SubmissionDto>.Ok(ToSubmissionDto(submission));
    }
    public async Task<ServiceResult<SubmissionDto>> GetMySubmissionAsync(Guid assignmentId, Guid studentId)
    {
        var submission = await _submissions.GetByStudentAndAssignmentAsync(studentId, assignmentId);
        if (submission is null)
            return ServiceResult<SubmissionDto>.NotFound("No submission found.");
        return ServiceResult<SubmissionDto>.Ok(ToSubmissionDto(submission));
    }

    public async Task<ServiceResult<IEnumerable<SubmissionDto>>> GetSubmissionsAsync(Guid assignmentId, Guid teacherId)
    {
        var assignment = await _assignments.GetByIdAsync(assignmentId);
        if (assignment is null) return ServiceResult<IEnumerable<SubmissionDto>>.NotFound("Assignment not found.");

        var course = await _courses.GetByIdAsync(assignment.CourseId);
        if (course?.TeacherId != teacherId) return ServiceResult<IEnumerable<SubmissionDto>>.Forbidden("Access denied.");

        var list = await _submissions.GetByAssignmentAsync(assignmentId);
        return ServiceResult<IEnumerable<SubmissionDto>>.Ok(list.Select(ToSubmissionDto));
    }

    private static AssignmentDto ToDto(Assignment a) => new(
        a.Id, a.CourseId, a.Title, a.Description, a.DueDate, a.MaxScore,
        a.Submissions?.Count ?? 0, a.CreatedAt
    );

    private static SubmissionDto ToSubmissionDto(Submission s) => new(
        s.Id, s.AssignmentId, s.StudentId,
        s.Student is not null ? $"{s.Student.FirstName} {s.Student.LastName}" : "",
        s.Content, s.FileUrl, s.Status, s.Score, s.Feedback, s.SubmittedAt
    );
}
