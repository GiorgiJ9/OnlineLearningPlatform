namespace Application.Common;

public class ServiceResult<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public int StatusCode { get; private set; }

    private ServiceResult() { }

    public static ServiceResult<T> Ok(T data) =>
        new() { IsSuccess = true, Data = data, StatusCode = 200 };

    public static ServiceResult<T> Created(T data) =>
        new() { IsSuccess = true, Data = data, StatusCode = 201 };

    public static ServiceResult<T> Fail(string error, int statusCode = 400) =>
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };

    public static ServiceResult<T> NotFound(string error = "Not found") =>
        Fail(error, 404);

    public static ServiceResult<T> Forbidden(string error = "Forbidden") =>
        Fail(error, 403);

    public static ServiceResult<T> Unauthorized(string error = "Unauthorized") =>
        Fail(error, 401);
}

public class ServiceResult
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public int StatusCode { get; private set; }

    private ServiceResult() { }

    public static ServiceResult Ok(int statusCode = 200) =>
        new() { IsSuccess = true, StatusCode = statusCode };

    public static ServiceResult NoContent() =>
        new() { IsSuccess = true, StatusCode = 204 };

    public static ServiceResult Fail(string error, int statusCode = 400) =>
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };

    public static ServiceResult NotFound(string error = "Not found") =>
        Fail(error, 404);

    public static ServiceResult Forbidden(string error = "Forbidden") =>
        Fail(error, 403);
}

public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationInMinutes { get; set; } = 1440;
}
