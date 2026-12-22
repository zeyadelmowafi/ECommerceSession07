namespace ECommerce.Application.Common;

public class Result
{
    public bool IsSuccess { get; }
    public IReadOnlyList<Error> Errors { get; }
    protected Result(bool isSuccess, IReadOnlyList<Error> errors) { IsSuccess = isSuccess; Errors = errors; }
    public static Result Fail(Error error) => new(false, new[] { error });
    public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);
}

public sealed class Result<TValue> : Result
{
    public TValue? Data { get; }
    public Result(TValue value) : base(true, Array.Empty<Error>()) => Data = value;
    public Result(Error error) : base(false, new[] { error }) => Data = default;
    public Result(IReadOnlyList<Error> errors) : base(false, errors) => Data = default;
    public static Result<TValue> Ok(TValue value) => new(value);
    public new static Result<TValue> Fail(Error error) => new(error);
    public new static Result<TValue> Fail(IReadOnlyList<Error> errors) => new(errors);
}
