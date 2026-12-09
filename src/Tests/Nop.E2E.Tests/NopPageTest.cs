using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace Nop.E2E.Tests;

public abstract class NopPageTest : PageTest
{
    protected static string BaseUrl { get; } =
        (Environment.GetEnvironmentVariable("NOP_BASE_URL") ?? "http://localhost").TrimEnd('/');

    [OneTimeSetUp]
    public async Task RequireRunningStore()
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        try
        {
            var response = await http.GetAsync(BaseUrl);
            if (!response.IsSuccessStatusCode)
                Assert.Ignore($"nopCommerce at {BaseUrl} returned {(int)response.StatusCode}; start it with `docker compose up -d`.");
        }
        catch (HttpRequestException)
        {
            Assert.Ignore($"nopCommerce is not reachable at {BaseUrl}; start it with `docker compose up -d`.");
        }
    }
}
