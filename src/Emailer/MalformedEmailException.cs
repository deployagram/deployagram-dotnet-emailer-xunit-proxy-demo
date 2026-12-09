namespace Emailer;

/// <summary>Thrown when a request body cannot be read as an EmailMessage.</summary>
public sealed class MalformedEmailException(string message) : Exception(message);
