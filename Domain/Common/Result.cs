
namespace Domain.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new Result(true, Error.None);
    public static Result Failure(Error error) => new Result(false, error);

    public static Result<T> Success<T>(T value) => new Result<T>(value);
    public static Result<T> Failure<T>(Error error) => new Result<T>(error);

    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; protected init; }

}

public class Result<T> : Result
{
    private T? _value;
    public Result(T value) : base(true, Error.None) => _value = value;
    public Result(Error error) : base(false, error) { }

    public T Value() => IsSuccess ? _value! : throw new InvalidOperationException("Cannot read value of failed result");

    public static Result<T> Success(T Value) => new(Value);
    public new static Result<T> Failure(Error error) => new(error);
    public static Result<T> ValidationFailure(Error error, IReadOnlyDictionary<string, string[]> errors)
     => new(error) { ValidationErrors = errors };

}