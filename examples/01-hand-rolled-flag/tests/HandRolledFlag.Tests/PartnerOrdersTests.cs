using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HandRolledFlag.Tests;

public class PartnerOrdersTests
{
    [Fact]
    public async Task Released_endpoint_accepts_orders()
    {
        var status = await PostOrder(released: true, accepting: true);

        Assert.Equal(HttpStatusCode.Accepted, status);
    }

    [Fact]
    public async Task Unreleased_endpoint_looks_like_it_does_not_exist()
    {
        var status = await PostOrder(released: false, accepting: true);

        Assert.Equal(HttpStatusCode.NotFound, status);
    }

    [Fact]
    public async Task Kill_switch_makes_the_endpoint_temporarily_unavailable()
    {
        var status = await PostOrder(released: true, accepting: false);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
    }

    [Fact]
    public async Task Unreleased_wins_over_the_kill_switch()
    {
        var status = await PostOrder(released: false, accepting: false);

        Assert.Equal(HttpStatusCode.NotFound, status);
    }

    [Fact]
    public async Task Unreleased_endpoint_does_not_reveal_itself_to_a_malformed_order()
    {
        await using var app = CreateApp(released: false, accepting: true);
        var malformed = new StringContent("{ not json", Encoding.UTF8, "application/json");

        var response = await app.CreateClient().PostAsync("/partner/orders", malformed);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<HttpStatusCode> PostOrder(bool released, bool accepting)
    {
        await using var app = CreateApp(released, accepting);
        var response = await app.CreateClient().PostAsJsonAsync("/partner/orders", new PartnerOrder("BOOK-1", 2));
        return response.StatusCode;
    }

    private static WebApplicationFactory<Program> CreateApp(bool released, bool accepting) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(host => host
            .UseSetting($"Features:{PartnerOrders.ReleaseFlag}", released.ToString())
            .UseSetting($"Features:{PartnerOrders.KillSwitch}", accepting.ToString()));
}
