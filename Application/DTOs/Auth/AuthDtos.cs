using System.ComponentModel.DataAnnotations;
using Application.DTOs.User;

namespace Application.DTOs.Auth;

public record RegisterRequest(
    [Required, RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")] string Email,
    [Required, RegularExpression(@"^(?=.*[A-Z])(?=.*[!@#$%^&*])(?=.{8,}).*$", ErrorMessage = "Password must be at least 8 characters, contain 1 uppercase letter and 1 special character.")] string Password,
    [Required] string FirstName,
    [Required] string LastName,
    string Role = "Student"
);

public record LoginRequest(
    [Required, RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")] string Email,
    [Required] string Password
);

public record ResetPasswordRequest(
    [Required, RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Invalid email format.")] string Email,
    [Required, RegularExpression(@"^(?=.*[A-Z])(?=.*[!@#$%^&*])(?=.{8,}).*$", ErrorMessage = "Password must be at least 8 characters, contain 1 uppercase letter and 1 special character.")] string NewPassword
);

public record AuthResponse(string Token, UserDto User);
