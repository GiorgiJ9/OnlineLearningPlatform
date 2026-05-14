using Application.Common;
using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;

namespace Application.Features.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users) => _users = users;

    public async Task<ServiceResult<IEnumerable<UserDto>>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return ServiceResult<IEnumerable<UserDto>>.Ok(users.Select(ToDto));
    }

    public async Task<ServiceResult<UserDto>> GetByIdAsync(Guid id)
    {
        var user = await _users.GetByIdAsync(id);
        return user is null
            ? ServiceResult<UserDto>.NotFound("User not found.")
            : ServiceResult<UserDto>.Ok(ToDto(user));
    }

    public async Task<ServiceResult<UserDto>> UpdateAsync(Guid id, UpdateUserRequest req)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return ServiceResult<UserDto>.NotFound("User not found.");

        if (req.FirstName is not null) user.FirstName = req.FirstName;
        if (req.LastName is not null) user.LastName = req.LastName;
        if (req.Avatar is not null) user.Avatar = req.Avatar;
        user.UpdatedAt = DateTime.UtcNow;

        _users.Update(user);
        await _users.SaveChangesAsync();

        return ServiceResult<UserDto>.Ok(ToDto(user));
    }

    public async Task<ServiceResult> DeleteAsync(Guid id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return ServiceResult.NotFound("User not found.");

        _users.Delete(user);
        await _users.SaveChangesAsync();
        return ServiceResult.NoContent();
    }
    public async Task<ServiceResult<UserDto>> UpdateRoleAsync(Guid id, string role)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return ServiceResult<UserDto>.NotFound("User not found.");

        if (!Enum.TryParse<UserRole>(role, true, out var userRole))
            return ServiceResult<UserDto>.Fail("Invalid role. Valid: Admin, Teacher, Student");

        user.Role = userRole;
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();

        return ServiceResult<UserDto>.Ok(ToDto(user));
    }
    private static UserDto ToDto(User u) =>
    new(u.Id, u.Email, u.FirstName, u.LastName, u.Role, u.Avatar, u.IsApproved, u.CreatedAt);

    public async Task<ServiceResult<IEnumerable<UserDto>>> GetPendingUsersAsync()
    {
        var users = await _users.FindAsync(u => !u.IsApproved);
        return ServiceResult<IEnumerable<UserDto>>.Ok(users.Select(ToDto));
    }

    public async Task<ServiceResult<UserDto>> ApproveUserAsync(Guid id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return ServiceResult<UserDto>.NotFound("User not found.");

        user.IsApproved = true;
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync();

        return ServiceResult<UserDto>.Ok(ToDto(user));
    }
}
