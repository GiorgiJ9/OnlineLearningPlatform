using Application.DTOs.Auth;
using Application.DTOs.Assignment;
using Application.DTOs.Course;
using Application.DTOs.Lesson;
using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

// ==================== AUTH ====================
public class AuthController : BaseController
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        => Handle(await _auth.RegisterAsync(req));

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
        => Handle(await _auth.LoginAsync(req));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req)
        => Handle(await _auth.ResetPasswordAsync(req));
}

// ==================== USERS ====================
[Authorize]
public class UsersController : BaseController
{
    private readonly IUserService _users;
    public UsersController(IUserService users) => _users = users;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
        => Handle(await _users.GetAllAsync());

    [HttpGet("me")]
    public async Task<IActionResult> Me()
        => Handle(await _users.GetByIdAsync(CurrentUserId));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Handle(await _users.GetByIdAsync(id));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest req)
    {
        if (id != CurrentUserId && CurrentUserRole != "Admin")
            return Forbid();
        return Handle(await _users.UpdateAsync(id, req));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
        => Handle(await _users.DeleteAsync(id));

    [HttpPut("{id:guid}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest req)
        => Handle(await _users.UpdateRoleAsync(id, req.Role));

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPending()
    => Handle(await _users.GetPendingUsersAsync());

    [HttpPut("{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(Guid id)
        => Handle(await _users.ApproveUserAsync(id));
}

// ==================== COURSES ====================
[Authorize]
public class CoursesController : BaseController
{
    private readonly ICourseService _courses;
    public CoursesController(ICourseService courses) => _courses = courses;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
        => Handle(await _courses.GetAllAsync());

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
        => Handle(await _courses.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest req)
        => Handle(await _courses.CreateAsync(CurrentUserId, req));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseRequest req)
        => Handle(await _courses.UpdateAsync(id, CurrentUserId, req));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(Guid id)
        => Handle(await _courses.DeleteAsync(id, CurrentUserId));

    [HttpPost("{id:guid}/enroll")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Enroll(Guid id)
        => Handle(await _courses.EnrollAsync(CurrentUserId, id));

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllForAdmin()
    => Handle(await _courses.GetAllForAdminAsync());
}

// ==================== LESSONS ====================
[Authorize]
[Route("api/courses/{courseId:guid}/lessons")]
public class LessonsController : BaseController
{
    private readonly ILessonService _lessons;
    public LessonsController(ILessonService lessons) => _lessons = lessons;

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid courseId)
        => Handle(await _lessons.GetByCourseAsync(courseId));

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateLessonRequest req)
        => Handle(await _lessons.CreateAsync(courseId, CurrentUserId, req));

    [HttpPut("{lessonId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Update(Guid courseId, Guid lessonId, [FromBody] UpdateLessonRequest req)
        => Handle(await _lessons.UpdateAsync(lessonId, CurrentUserId, req));

    [HttpDelete("{lessonId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(Guid courseId, Guid lessonId)
        => Handle(await _lessons.DeleteAsync(lessonId, CurrentUserId));
}

// ==================== ASSIGNMENTS ====================
[Authorize]
[Route("api/courses/{courseId:guid}/assignments")]
public class AssignmentsController : BaseController
{
    private readonly IAssignmentService _assignments;
    public AssignmentsController(IAssignmentService assignments) => _assignments = assignments;

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid courseId)
        => Handle(await _assignments.GetByCourseAsync(courseId));

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateAssignmentRequest req)
        => Handle(await _assignments.CreateAsync(courseId, CurrentUserId, req));
}

[Authorize]
[Route("api/assignments")]
public class SubmissionsController : BaseController
{
    private readonly IAssignmentService _assignments;
    public SubmissionsController(IAssignmentService assignments) => _assignments = assignments;

    [HttpPost("{assignmentId:guid}/submit")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Submit(Guid assignmentId, [FromBody] SubmitAssignmentRequest req)
        => Handle(await _assignments.SubmitAsync(assignmentId, CurrentUserId, req));

    [HttpPut("{submissionId:guid}/grade")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Grade(Guid submissionId, [FromBody] GradeSubmissionRequest req)
        => Handle(await _assignments.GradeAsync(submissionId, CurrentUserId, req));

    [HttpGet("{assignmentId:guid}/submissions")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> GetSubmissions(Guid assignmentId)
        => Handle(await _assignments.GetSubmissionsAsync(assignmentId, CurrentUserId));

    [HttpGet("{assignmentId:guid}/my-submission")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MySubmission(Guid assignmentId)
        => Handle(await _assignments.GetMySubmissionAsync(assignmentId, CurrentUserId));
}

// ==================== ENROLLMENTS ====================
[Authorize]
public class EnrollmentsController : BaseController
{
    private readonly IEnrollmentRepository _enrollments;
    public EnrollmentsController(IEnrollmentRepository enrollments) => _enrollments = enrollments;

    [HttpGet("my")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyEnrollments()
    {
        var list = await _enrollments.GetByStudentAsync(CurrentUserId);
        return Ok(list.Select(e => new EnrollmentDto(
            e.Id,
            e.CourseId,
            e.Course?.Title ?? "",
            e.ProgressPercentage,
            e.EnrolledAt
        )));
    }

    [HttpGet("course/{courseId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> CourseStudents(Guid courseId)
    {
        var list = await _enrollments.GetByCourseAsync(courseId);
        return Ok(list.Select(e => new
        {
            e.Id,
            e.StudentId,
            StudentName = e.Student is not null ? $"{e.Student.FirstName} {e.Student.LastName}" : "",
            e.CourseId,
            e.ProgressPercentage,
            e.EnrolledAt
        }));
    }
}