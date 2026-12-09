namespace Emailer.Tests;

/// <summary>Where the Emailer listens, and the path its tests post to.</summary>
internal static class EmailerEnvironment
{
    public const int AppPort = 8080;
    public const string EmailPath = "/Emailer/email";

    public static string AppUrl => $"http://localhost:{AppPort}";
}
