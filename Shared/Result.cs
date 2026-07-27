using Shared;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsError => !IsSuccess;
    public Error? Error { get; }

    protected Result()
    {
        IsSuccess = true;
        Error = Error.None;
    }
    
    protected Result(Error error)
    {
        IsSuccess = false;
        Error = error;
    }

    public static Result Success() => new();
    public static Result Failure(Error error) => new(error);
}

public class Result<TValue> : Result
{
    private readonly TValue _value = default!;
    public TValue Value => IsSuccess ? _value : throw new ApplicationException();

    private Result(TValue value) => _value = value;
    private Result(Error error) : base(error) { }
    
    public static Result<TValue> Success(TValue value) => new(value);
    public new static Result<TValue> Failure(Error error) => new(error);

    public static implicit operator Result<TValue> (Error error) => Failure(error);
    public static implicit operator Result<TValue> (TValue value) => Success(value);
    public static implicit operator TValue(Result<TValue> value) => value._value;
}