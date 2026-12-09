using System.Text.Json;

namespace Emailer;

/// <summary>
/// Reads a request body as an EmailMessage. It follows the Java and Node Emailers: the body must be a JSON object,
/// unknown properties are rejected, missing fields become null, and numbers and booleans are kept as text.
/// </summary>
public static class EmailParser
{
    private static readonly string[] KnownFields = ["email", "subject", "body"];

    public static EmailMessage Parse(string rawBody)
    {
        using var document = JsonDocument.Parse(rawBody);
        var root = document.RootElement;
        EnsureObject(root);
        EnsureKnownFieldsOnly(root);

        return new EmailMessage(
            ReadScalar(root, "email"),
            ReadScalar(root, "subject"),
            ReadScalar(root, "body"));
    }

    private static void EnsureObject(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new MalformedEmailException("expected a JSON object");
        }
    }

    private static void EnsureKnownFieldsOnly(JsonElement root)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (!KnownFields.Contains(property.Name))
            {
                throw new MalformedEmailException($"unrecognised property \"{property.Name}\"");
            }
        }
    }

    private static string? ReadScalar(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => value.GetRawText(),
            _ => throw new MalformedEmailException($"property \"{name}\" must be a scalar value"),
        };
    }
}
