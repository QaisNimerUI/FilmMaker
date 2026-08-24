namespace FilmMaker.Application.Common.Results;

public enum ApplicationErrorType
{
    Validation,
    Unauthorized,
    Forbidden,
    Conflict,
    NotFound
}

public sealed record ApplicationError(
    ApplicationErrorType Type,
    string Message,
    string? Field = null);

public sealed class ApplicationResult<T>
{
    private ApplicationResult(T value)
    {
        Value = value;
        Errors = [];
    }

    private ApplicationResult(IReadOnlyList<ApplicationError> errors)
    {
        Errors = errors;
    }

    public bool IsSuccess => Errors.Count == 0;

    public T? Value { get; }

    public IReadOnlyList<ApplicationError> Errors { get; }

    public static ApplicationResult<T> Success(T value)
    {
        return new ApplicationResult<T>(value);
    }

    public static ApplicationResult<T> Failure(params ApplicationError[] errors)
    {
        return new ApplicationResult<T>(errors);
    }
}
