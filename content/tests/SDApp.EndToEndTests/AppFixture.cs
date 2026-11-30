using Microsoft.AspNetCore.Mvc.Testing;

[assembly: AssemblyFixture(typeof(SDApp.EndToEndTests.AppFixture))]

namespace SDApp.EndToEndTests;

/// <summary>
/// Runs the app on a real Kestrel server so a browser can reach it.
/// </summary>
public sealed class AppFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public Uri ServerAddress => ClientOptions.BaseAddress;

    public ValueTask InitializeAsync()
    {
        // Port 0 picks a free port.
        UseKestrel(0);
        StartServer();

        return ValueTask.CompletedTask;
    }
}
