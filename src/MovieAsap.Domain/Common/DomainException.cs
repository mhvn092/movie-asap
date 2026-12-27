namespace MovieAsap.Domain.Common;

public sealed class DomainException(string message, Exception? innerException = null) : Exception(message, innerException);
