namespace HandRolledFlag;

public record RequiredFlag(string Name, int StatusWhenOff);

public static class FeatureFlagGate
{
    // Only labels the endpoint. The endpoint's own code never knows flags exist,
    // so removing a flag means deleting one line.
    public static RouteHandlerBuilder RequireFlag(
        this RouteHandlerBuilder endpoint, string flag, int statusWhenOff) =>
        endpoint.WithMetadata(new RequiredFlag(flag, statusWhenOff));

    // The only place that checks flags. It runs before the request body is read: an endpoint
    // filter would run after, and answer 400 to a malformed order even when the flag is off.
    public static void UseFeatureFlags(this WebApplication app) =>
        app.Use(async (context, next) =>
        {
            var flags = context.RequestServices.GetRequiredService<IFeatureFlags>();
            var endpoint = context.GetEndpoint();
            var required = endpoint?.Metadata.GetOrderedMetadata<RequiredFlag>() ?? [];

            if (required.FirstOrDefault(flag => !flags.IsEnabled(flag.Name)) is { } off)
                context.Response.StatusCode = off.StatusWhenOff;
            else
                await next(context);
        });
}
