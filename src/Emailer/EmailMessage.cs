namespace Emailer;

/// <summary>The request body the Emailer accepts. A missing or null field is kept as null.</summary>
public sealed record EmailMessage(string? Email, string? Subject, string? Body);
