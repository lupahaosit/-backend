namespace BookmasterServer.Config
{
    public sealed class ConflictServiceException(string message) : Exception(message) { }

    public sealed class NotFoundServiceException(string message) : Exception(message) { }

    public sealed class AlreadyIssuedServiceException(string message) : Exception(message) { }

    public sealed class AlreadyNotIssuedServiceException(string message) : Exception(message) { }

    public sealed class IssuedByAnotherCustomerServiceException(string message) : Exception(message) { }

    public sealed class NotIssuedServiceException(string message) : Exception(message) { }

    public sealed class ExceededLimitServiceException(string message) : Exception(message) { }

    public sealed class ValidationServiceException : Exception
    {
        public string Parameter { get; init; } = string.Empty;

        public ValidationServiceException(string message) : base(message) { }

        public ValidationServiceException(string message, string parameter) : base(message)
        {
            Parameter = parameter;
        }
    }
}
