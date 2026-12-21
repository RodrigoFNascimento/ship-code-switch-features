using Microsoft.FeatureManagement.AspNetCore;

namespace LibraryFlag;

public record PartnerOrder(string Sku, int Quantity);

public static class PartnerOrders
{
    public const string ReleaseFlag = "PartnerOrdersReleased";

    // WithFeatureGate is the library's version of example 01's RequireFlag.
    public static void MapPartnerOrders(this IEndpointRouteBuilder app) =>
        app.MapPost("/partner/orders", Accept)
            .WithFeatureGate(ReleaseFlag);

    private static IResult Accept(PartnerOrder order) => Results.Accepted(value: order);
}
