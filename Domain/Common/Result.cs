namespace Secury.Cardif.Api.Domain.Common
{
    public class Result
    {
        public bool IsSuccess { get; }

        public Error? Error { get; }

        protected Result(bool isSuccess, Error? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success()
            => new(true, null);

        public static Result Failure(
            string code,
            string message)
            => new(false, new Error(code, message));
    }
}
