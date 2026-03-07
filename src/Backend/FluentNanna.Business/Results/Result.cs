namespace FluentNanna.Business;

public struct Result<T>
{
    public bool IsSuccess { get; private set; } = false;
    public IEnumerable<string> Errors { get; private set; } = [];
    public T? Data { get; private set; } = default;

    private Result(T value)
    {
        IsSuccess = true;
        Data = value;
    }

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Errors = errors;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(IEnumerable<string> errors) => new(errors);
    public static Result<T> Failure(string error) => new([error]);

    public static implicit operator Result<T>(string error) => Failure(error);
    public static implicit operator Result<T>(List<string> errors) => Failure(errors);
    public static implicit operator Result<T>(T value) => Success(value);

    public readonly bool TryGetValue(out T? value)
    {
        value = Data;
        return IsSuccess;
    }

    public readonly bool TryGetValue(out T? value, out IEnumerable<string> errors)
    {
        value = Data;
        errors = Errors;
        return IsSuccess;
    }
}

public struct Result
{
    public bool IsSuccess { get; private set; } = false;
    public IEnumerable<string> Errors { get; private set; } = [];

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Errors = errors;
    }

    private Result(bool isSuccess)
    {
        IsSuccess = isSuccess;
    }

    public static Result Success() => new(true);
    public static Result Failure(IEnumerable<string> errors) => new(errors);
    public static Result Failure(string error) => new([error]);
}
