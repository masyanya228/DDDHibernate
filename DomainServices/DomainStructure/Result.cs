using DDDHibernate.Models.Entities;

namespace DDDHibernate.DomainServices.DomainStructure
{
    public class Result<T>
    {
        public T Value { get; }
        public bool IsSuccess { get; }
        public string Error { get; }
        public bool IsNotFound { get; }

        private Result(T value) { Value = value; IsSuccess = true; }
        private Result(string error, bool notFound = false)
        {
            Error = error;
            IsNotFound = notFound;
        }

        public static Result<T> Ok(T value) => new(value);
        public static Result<T> Fail(string error) => new(error);
        public static Result<T> NotFound() => new($"{typeof(T).Name} not found", true);
    }
}
