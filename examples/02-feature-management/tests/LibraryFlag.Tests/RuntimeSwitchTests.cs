using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace LibraryFlag.Tests;

public class RuntimeSwitchTests
{
    [Fact]
    public async Task Flag_changes_while_the_app_is_running()
    {
        var store = new FakeFlagStore();
        await using var app = StartApp(store);
        var client = app.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, await PostOrder(client));

        store.Switch(PartnerOrders.ReleaseFlag, on: true);
        Assert.Equal(HttpStatusCode.Accepted, await PostOrder(client));

        store.Switch(PartnerOrders.ReleaseFlag, on: false);
        Assert.Equal(HttpStatusCode.NotFound, await PostOrder(client));
    }

    private static WebApplicationFactory<Program> StartApp(FakeFlagStore store) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.ConfigureAppConfiguration(configuration => configuration.Add(store)));

    private static async Task<HttpStatusCode> PostOrder(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/partner/orders", new PartnerOrder("BOOK-1", 2));
        return response.StatusCode;
    }
}
