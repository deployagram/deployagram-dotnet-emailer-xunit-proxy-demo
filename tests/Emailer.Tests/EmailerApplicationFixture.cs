using Xunit;

using System.Diagnostics;

namespace Emailer.Tests;

/// <summary>Starts the Emailer once for the collection, and stops it afterwards.</summary>
public sealed class EmailerApplicationFixture : IAsyncLifetime
{
    private Process? _process;

    public string BaseUrl => EmailerEnvironment.AppUrl;

    public ValueTask InitializeAsync()
    {
        var projectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/Emailer/Emailer.csproj"));
        _process = Process.Start(new ProcessStartInfo("dotnet", $"run --project \"{projectPath}\" --urls {BaseUrl}")
        {
            UseShellExecute = false,
        }) ?? throw new InvalidOperationException("The Emailer did not start.");
        return ValueTask.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
        }
        _process?.Dispose();
        return ValueTask.CompletedTask;
    }
}
