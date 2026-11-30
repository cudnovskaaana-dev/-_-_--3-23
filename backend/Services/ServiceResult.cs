namespace backend.Services;

public enum ServiceError { None, InvalidInput, NotFound, Conflict, Forbidden }
public sealed record ServiceResult<T>(T? Value, ServiceError Error = ServiceError.None, string? Message = null)
{
    public static ServiceResult<T> Success(T value) => new(value);
    public static ServiceResult<T> Failure(ServiceError error, string message) => new(default, error, message);
}
