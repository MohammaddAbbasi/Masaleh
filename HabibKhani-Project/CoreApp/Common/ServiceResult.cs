namespace CoreApp.Common;

public class ServiceResult
{
    public bool Succeeded { get; init; }
    public string? Message { get; init; }
    public int StatusCode { get; init; } = 200;

    public static ServiceResult Ok(string? message = null) =>
        new() { Succeeded = true, Message = message, StatusCode = 200 };

    public static ServiceResult Fail(string message, int statusCode = 400) =>
        new() { Succeeded = false, Message = message, StatusCode = statusCode };

    public static ServiceResult NotFound(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 404 };

    public static ServiceResult Conflict(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 409 };

    public static ServiceResult Forbidden(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 403 };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data, string? message = null, int statusCode = 200) =>
        new() { Succeeded = true, Data = data, Message = message, StatusCode = statusCode };

    public new static ServiceResult<T> Fail(string message, int statusCode = 400) =>
        new() { Succeeded = false, Message = message, StatusCode = statusCode };

    public new static ServiceResult<T> NotFound(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 404 };

    public new static ServiceResult<T> Conflict(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 409 };

    public new static ServiceResult<T> Unauthorized(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 401 };

    public new static ServiceResult<T> Forbidden(string message) =>
        new() { Succeeded = false, Message = message, StatusCode = 403 };
}
