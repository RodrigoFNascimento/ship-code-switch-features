using LibraryFlag;
using Microsoft.FeatureManagement;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddFeatureManagement();

var app = builder.Build();
app.MapPartnerOrders();
app.Run();
