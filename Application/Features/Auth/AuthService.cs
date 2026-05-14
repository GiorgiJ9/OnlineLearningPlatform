using Application.Common;
using Application.DTOs.Auth;
using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;

namespace Application.Features.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;

    public AuthService(IUserRepository users, IJwtService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest req)
    {
        if (await _users.EmailExistsAsync(req.Email.ToLowerInvariant()))
            return ServiceResult<AuthResponse>.Fail("Email already exists.");

        if (!Enum.TryParse<UserRole>(req.Role, ignoreCase: true, out var role))
            return ServiceResult<AuthResponse>.Fail("Invalid role. Valid values: Admin, Teacher, Student.");

        var user = new User
        {
            Email = req.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FirstName = req.FirstName,
            LastName = req.LastName,
            Role = role,
            IsApproved = role == UserRole.Admin // Admin auto-approved
        };

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return ServiceResult<AuthResponse>.Created(BuildResponse(user));
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest req)
    {
        var user = await _users.GetByEmailAsync(req.Email.ToLowerInvariant());

        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return ServiceResult<AuthResponse>.Unauthorized("Invalid email or password.");

        if (!user.IsApproved)
            return ServiceResult<AuthResponse>.Fail("Your account is pending admin approval.", 403);

        return ServiceResult<AuthResponse>.Ok(BuildResponse(user));
    }

    public async Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordRequest req)
    {
        var user = await _users.GetByEmailAsync(req.Email.ToLowerInvariant());
        if (user is null)
            return ServiceResult<bool>.NotFound("User not found.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }

    private AuthResponse BuildResponse(User user) =>
        new(_jwt.GenerateToken(user), ToDto(user));

    private static UserDto ToDto(User u) =>
        new(u.Id, u.Email, u.FirstName, u.LastName, u.Role, u.Avatar, u.IsApproved, u.CreatedAt);
}
