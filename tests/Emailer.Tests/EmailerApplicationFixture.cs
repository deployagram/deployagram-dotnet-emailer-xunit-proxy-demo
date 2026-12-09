using Xunit;

using System.Diagnostics;
using System.Net.Sockets;

namespace Emailer.Tests;

/// <summary>Starts the Emailer once for the collection, and stops it afterwards.</summary>
public sealed class EmailerApplicationFixture : IAsyncLifetime
{
    private Process? _process;

    /// <summary>The Proxy's URL when Deployagram is running, so the calls are recorded; the Emailer itself otherwise.</summary>
    public string BaseUrl => Deployagram.XUnit.DeployagramRunFixture.Current?.ProxyUrl ?? EmailerEnvironment.AppUrl;

    private static readonly TimeSpan ReadyTimeout = TimeSpan.FromSeconds(60);

    public async ValueTask InitializeAsync()
    {
        var projectPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/Emailer/Emailer.csproj"));
        _process = Process.Start(new ProcessStartInfo("dotnet", $"run --project \"{projectPath}\" --urls {EmailerEnvironment.AppUrl}")
        {
            UseShellExecute = false,
        }) ?? throw new InvalidOperationException("The Emailer did not start.");
        await WaitUntilListening();
    }

    private static async Task WaitUntilListening()
    {
        var deadline = DateTime.UtcNow + ReadyTimeout;
        while (DateTime.UtcNow < deadline)
        {
            if (await IsListening())
            {
                return;
            }
            await Task.Delay(250);
        }
        throw new TimeoutException($"The Emailer did not listen on port {EmailerEnvironment.AppPort} within {ReadyTimeout.TotalSeconds}s.");
    }

    private static async Task<bool> IsListening()
    {
        using var client = new TcpClient();
        try
        {
            await client.ConnectAsync("localhost", EmailerEnvironment.AppPort);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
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
