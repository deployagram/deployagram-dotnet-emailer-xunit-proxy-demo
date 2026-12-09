using System.Text.Json;

namespace Emailer;

/// <summary>Handles POST /Emailer/email: 204 for a valid email, 400 for a malformed body.</summary>
public static class EmailHandler
{
    public static async Task<IResult> HandleAsync(HttpRequest request, ILogger logger)
    {
        var rawBody = await ReadBodyAsync(request);
        try
        {
            var email = EmailParser.Parse(rawBody);
            LogReceipt(logger, email);
            return NoContent();
        }
        catch (Exception exception) when (exception is JsonException or MalformedEmailException)
        {
            logger.LogWarning("Rejected malformed email request: {Reason}", exception.Message);
            return Results.BadRequest();
        }
    }

    private static async Task<string> ReadBodyAsync(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        return await reader.ReadToEndAsync();
    }

    private static void LogReceipt(ILogger logger, EmailMessage email) =>
        logger.LogInformation("Received email for {Email} with subject \"{Subject}\": {Body}", email.Email, email.Subject, email.Body);

    private static IResult NoContent() => new JsonNoContentResult();
}

/// <summary>A 204 response that keeps Content-Type application/json, as the Java and Node Emailers do.</summary>
internal sealed class JsonNoContentResult : IResult
{
    public Task ExecuteAsync(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = StatusCodes.Status204NoContent;
        httpContext.Response.ContentType = "application/json";
        return Task.CompletedTask;
    }
}
