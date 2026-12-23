# 02: Switching a flag while the app runs

[Example 01](../01-hand-rolled-flag) built a feature flag by hand. This one replaces that code
with [Microsoft.FeatureManagement](https://learn.microsoft.com/en-us/azure/azure-app-configuration/feature-management-dotnet-reference),
Microsoft's library for .NET, and proves the point that matters most: **a feature can be
switched on and off while the app runs, with no restart and no deploy.**

The endpoint is the same `POST /partner/orders`, hidden behind its release flag. The kill
switch is left out to keep the example focused.

## From a hand-made gate to the library

| | Example 01 | This example |
|---|---|---|
| Set up | register `IFeatureFlags`, add the middleware | `builder.Services.AddFeatureManagement();` |
| Protect an endpoint | `.RequireFlag(ReleaseFlag, ...)` | `.WithFeatureGate(ReleaseFlag)` |
| Where values live | `Features` in configuration | `FeatureManagement` in configuration |
| Answer when off | you choose per flag | 404 |

[The endpoint](src/LibraryFlag/PartnerOrders.cs) reads almost the same:

```csharp
app.MapPost("/partner/orders", Accept)
    .WithFeatureGate(ReleaseFlag);
```

## Where the value lives

The library reads flags from .NET configuration. Configuration can come from many sources: a
file, environment variables, or a service on the network. The app doesn't know which one
answered.

That gives you a way to move the switch out of the deploy:

```text
person → screen → central store → the app's configuration → request
```

A central store is a config or flag service that holds the values for your running apps.
Someone changes a value there, the app picks it up, and the next request sees it.

This example needs no such service. [`FakeFlagStore`](tests/LibraryFlag.Tests/FakeFlagStore.cs)
plays its part, plugged in as a configuration source:

```csharp
public void Switch(string flag, bool on)
{
    Data[$"FeatureManagement:{flag}"] = on.ToString();
    OnReload(); // tells the running app that the configuration changed
}
```

`OnReload` is the important line: it announces that the values changed, so the library reads
them again.

## The test that proves it

[The test](tests/LibraryFlag.Tests/RuntimeSwitchTests.cs) starts the app once, then switches
the feature on and off while sending orders to it:

```csharp
Assert.Equal(HttpStatusCode.NotFound, await PostOrder(client));

store.Switch(PartnerOrders.ReleaseFlag, on: true);
Assert.Equal(HttpStatusCode.Accepted, await PostOrder(client));

store.Switch(PartnerOrders.ReleaseFlag, on: false);
Assert.Equal(HttpStatusCode.NotFound, await PostOrder(client));
```

The app and the client are the same from start to finish. Only the value in the store changes.

Run it from this folder with the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later:

```bash
dotnet test tests/LibraryFlag.Tests
```

## Try it yourself

Without a central store, the settings file can play the same part on your machine:

```bash
cd src/LibraryFlag
dotnet run --urls http://localhost:5080
```

In another terminal (Bash or PowerShell 7.3+):

```bash
curl -i -X POST http://localhost:5080/partner/orders -H "Content-Type: application/json" -d '{"sku":"BOOK-1","quantity":2}'
```

The answer is **404**. With the app still running, change `PartnerOrdersReleased` to `true` in
`src/LibraryFlag/appsettings.json`, save, and send it again: **202**.

## Before you use it

- **The library isn't what makes this possible.** Example 01 can change at runtime too. What
  matters is that the value lives outside the deploy and is read again on each request. The
  library gives you a tested implementation, plus features this example doesn't use, such as
  turning a feature on for a percentage of users.
- **Malformed requests get past the gate.** `WithFeatureGate` is an endpoint filter, so it runs
  after the request body is parsed. Malformed JSON gets a 400 even when the flag is off,
  which reveals that the endpoint exists. Example 01 shows a gate that runs earlier.
- **Plan for the store being unreachable.** Decide in advance whether the app should keep the
  last value it knew or fall back to a safe default.
