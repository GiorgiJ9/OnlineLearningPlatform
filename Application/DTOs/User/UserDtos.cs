using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.User;

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    UserRole Role,
    string? Avatar,
    bool IsApproved,
    DateTime CreatedAt
);

public record UpdateUserRequest(
    string? FirstName,
    string? LastName,
    string? Avatar
);

public record UpdateRoleRequest([Required] string Role);

public record EnrollmentDto(
    Guid Id,
    Guid CourseId,
    string CourseTitle,
    int ProgressPercentage,
    DateTime EnrolledAt
);