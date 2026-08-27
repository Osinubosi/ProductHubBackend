
namespace ProductHub.Contracts.Common
{
    public class Result
    {
        protected Result(string code,bool isSuccess, ApiError error)
        {
            Code = code;
            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }
        public string Code { get; set; }

        public bool IsFailure => !IsSuccess;

        public ApiError Error { get; }

        public static Result Success()
            => new(ResponseCodes.Success, true, ApiError.None);

        public static Result Failure(ApiError error)
            => new(error.Code ?? ResponseCodes.BadRequest, false, error);
    }

    public class Result<T> : Result
    {
        private Result(T value)
            : base(ResponseCodes.Success, true, ApiError.None)
        {
            Value = value;
        }

        private Result(ApiError error)
            : base(error.Code ?? ResponseCodes.BadRequest, false, error)
        {
            Value = default!;
        }

        public T Value { get; }

        public static Result<T> Success(T value)
            => new(value);

        public new static Result<T> Failure(ApiError error)
            => new(error);
    }
}
