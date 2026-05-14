using System.Security.Claims;
using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Not authenticated."));

    protected string CurrentUserRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    protected IActionResult Handle<T>(ServiceResult<T> result) => result.StatusCode switch
    {
        200 => Ok(result.Data),
        201 => StatusCode(201, result.Data),
        204 => NoContent(),
        401 => Unauthorized(new { message = result.Error }),
        403 => StatusCode(403, new { message = result.Error }),
        404 => NotFound(new { message = result.Error }),
        _   => BadRequest(new { message = result.Error })
    };

    protected IActionResult Handle(ServiceResult result) => result.StatusCode switch
    {
        200 => Ok(),
        201 => StatusCode(201),
        204 => NoContent(),
        403 => StatusCode(403, new { message = result.Error }),
        404 => NotFound(new { message = result.Error }),
        _   => BadRequest(new { message = result.Error })
    };
}
