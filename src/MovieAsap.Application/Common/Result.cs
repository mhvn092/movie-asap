namespace MovieAsap.Application.Common;

public class Result
{
    protected Result(bool isSuccess, AppError error)
    {
        if(isSuccess && error != AppError.None || !isSuccess && error == AppError.None)
            throw new ArgumentException("Invalid result state.", nameof(error));        
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public AppError Error { get; }

    public static Result Success() => new(true, AppError.None);
    public static Result Failure(AppError error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, AppError.None);
    public static Result<T> Failure<T>(AppError error) => new(default!, false, error);
}

public sealed class Result<T> : Result
{
    private readonly T _value;

    internal Result(T value, bool isSuccess, AppError error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value
    {
        get
        {
            if (!IsSuccess)
                throw new InvalidOperationException("Cannot access the value of a failed result.");
            return _value;
        }
    }
}
