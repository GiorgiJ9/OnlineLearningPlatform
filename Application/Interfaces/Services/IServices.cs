using Application.Common;
using Application.DTOs.Assignment;
using Application.DTOs.Auth;
using Application.DTOs.Course;
using Application.DTOs.Lesson;
using Application.DTOs.User;
using Domain.Models;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordRequest request);
}

public interface IJwtService
{
    string GenerateToken(User user);
}

public interface IUserService
{
    Task<ServiceResult<IEnumerable<UserDto>>> GetAllAsync();
    Task<ServiceResult<UserDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<UserDto>> UpdateAsync(Guid id, UpdateUserRequest request);
    Task<ServiceResult> DeleteAsync(Guid id);
    Task<ServiceResult<UserDto>> UpdateRoleAsync(Guid id, string role);
    Task<ServiceResult<UserDto>> ApproveUserAsync(Guid id);
    Task<ServiceResult<IEnumerable<UserDto>>> GetPendingUsersAsync();
}

public interface ICourseService
{
    Task<ServiceResult<IEnumerable<CourseDto>>> GetAllAsync();
    Task<ServiceResult<CourseDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<CourseDto>> CreateAsync(Guid teacherId, CreateCourseRequest request);
    Task<ServiceResult<CourseDto>> UpdateAsync(Guid id, Guid requesterId, UpdateCourseRequest request);
    Task<ServiceResult> DeleteAsync(Guid id, Guid requesterId);
    Task<ServiceResult> EnrollAsync(Guid studentId, Guid courseId);
    Task<ServiceResult<IEnumerable<CourseDto>>> GetAllForAdminAsync();
}

public interface ILessonService
{
    Task<ServiceResult<IEnumerable<LessonDto>>> GetByCourseAsync(Guid courseId);
    Task<ServiceResult<LessonDto>> CreateAsync(Guid courseId, Guid teacherId, CreateLessonRequest request);
    Task<ServiceResult<LessonDto>> UpdateAsync(Guid lessonId, Guid teacherId, UpdateLessonRequest request);
    Task<ServiceResult> DeleteAsync(Guid lessonId, Guid teacherId);
}

public interface IAssignmentService
{
    Task<ServiceResult<IEnumerable<AssignmentDto>>> GetByCourseAsync(Guid courseId);
    Task<ServiceResult<AssignmentDto>> CreateAsync(Guid courseId, Guid teacherId, CreateAssignmentRequest request);
    Task<ServiceResult<SubmissionDto>> SubmitAsync(Guid assignmentId, Guid studentId, SubmitAssignmentRequest request);
    Task<ServiceResult<SubmissionDto>> GradeAsync(Guid submissionId, Guid teacherId, GradeSubmissionRequest request);
    Task<ServiceResult<IEnumerable<SubmissionDto>>> GetSubmissionsAsync(Guid assignmentId, Guid teacherId);
    Task<ServiceResult<SubmissionDto>> GetMySubmissionAsync(Guid assignmentId, Guid studentId);
}
