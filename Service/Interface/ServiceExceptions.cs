namespace BookmasterServer.Service
{
    public sealed class ConflictServiceException(string message) : Exception(message) { }

    public sealed class NotFoundServiceException(string message) : Exception(message) { }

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
