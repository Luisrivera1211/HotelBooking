using HotelBooking.Domain.Enums;

namespace HotelBooking.Domain.Common
{
    public sealed record DomainError(string Message, ErrorType Type);

    public sealed class Result
    {
        private Result(DomainError? error) { Error = error; }

        public bool Success => Error is null;
        public DomainError? Error { get; }

        public static Result Ok() => new(null);
        public static Result Fail(DomainError error) => new(error);
        public static Result Fail(string message, ErrorType type) => new(new DomainError(message, type));
        public static Result Validation(string message) => Fail(message, ErrorType.Validation);
        public static Result Conflict(string message) => Fail(message, ErrorType.Conflict);
    }

    public sealed class Result<T>
    {
        private Result(T? value, DomainError? error)
        {
            Value = value;
            Error = error;
        }

        public bool Success => Error is null;
        public T? Value { get; }
        public DomainError? Error { get; }

        public static Result<T> Ok(T value) => new(value, null);
        public static Result<T> Fail(DomainError error) => new(default, error);
        public static Result<T> Fail(string message, ErrorType type) => new(default, new DomainError(message, type));
        public static Result<T> Validation(string message) => Fail(message, ErrorType.Validation);
        public static Result<T> Conflict(string message) => Fail(message, ErrorType.Conflict);
    }
}
