namespace HandRolledFlag;

public record PartnerOrder(string Sku, int Quantity);

public static class PartnerOrders
{
    public const string ReleaseFlag = "PartnerOrdersReleased";
    public const string KillSwitch = "PartnerOrdersAccepting";

    // Two flags because they answer different questions and live different lengths of time:
    // "is it released yet?" is deleted after launch, "is it accepting calls?" stays.
    public static void MapPartnerOrders(this IEndpointRouteBuilder app) =>
        app.MapPost("/partner/orders", Accept)
            .RequireFlag(ReleaseFlag, statusWhenOff: StatusCodes.Status404NotFound)
            .RequireFlag(KillSwitch, statusWhenOff: StatusCodes.Status503ServiceUnavailable);

    private static IResult Accept(PartnerOrder order) => Results.Accepted(value: order);
}
