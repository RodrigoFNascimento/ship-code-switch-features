using HandRolledFlag;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IFeatureFlags, ConfigurationFeatureFlags>();

var app = builder.Build();
app.UseFeatureFlags();
app.MapPartnerOrders();
app.Run();
