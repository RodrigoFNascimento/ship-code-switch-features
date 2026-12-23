# 01: A feature flag by hand

A new partner will send orders to `POST /partner/orders` once the contract is signed. The
code is ready before the contract is, and we want it in production now without anyone being
able to use it. Later, if the endpoint is attacked, we want to turn it off without a deploy.

This example solves both problems with two feature flags and no library. A feature flag is
a value the app checks while it runs to decide whether a feature is available.

## What the endpoint answers

| Flag | Question it answers | When it's off | How long it lives |
|---|---|---|---|
| `PartnerOrdersReleased` (release flag) | Is this feature released yet? | `404 Not Found`, as if the endpoint didn't exist | Until launch, then it's deleted |
| `PartnerOrdersAccepting` (kill switch) | Is it accepting calls right now? | `503 Service Unavailable`: it exists, but not at the moment | As long as the endpoint does |

An order is accepted (`202 Accepted`) only when both are on. If both are off, the answer is
404: an unreleased feature shouldn't reveal itself.

## Try it

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later. From this folder:

```bash
cd src/HandRolledFlag
dotnet run --urls http://localhost:5080
```

In another terminal (Bash or PowerShell 7.3+), send an order:

```bash
curl -i -X POST http://localhost:5080/partner/orders -H "Content-Type: application/json" -d '{"sku":"BOOK-1","quantity":2}'
```

1. The answer is **404**. The code is running, but the feature isn't released.
2. Leave the app running. In `src/HandRolledFlag/appsettings.json`, change
   `PartnerOrdersReleased` to `true`, save, and send the order again: **202**.
3. Now an attack starts. Change `PartnerOrdersAccepting` to `false`, save, and send it
   again: **503**.

The app never restarted. Change both values back when you finish.

## How it works

### 1. Ask for the flag's value every time

The app asks one question through [an interface](src/HandRolledFlag/FeatureFlags.cs):

```csharp
public interface IFeatureFlags
{
    bool IsEnabled(string flag);
}
```

The implementation reads .NET configuration on every call:

```csharp
public bool IsEnabled(string flag) =>
    configuration.GetValue($"Features:{flag}", defaultValue: false);
```

Two decisions matter here:

- **The value is never stored in a field.** If it were read once at startup, changing it
  would need a restart.
- **A flag that isn't configured is off.** A forgotten setting hides a feature instead of
  exposing it.

### 2. Label the endpoint with the flags it needs

[The endpoint](src/HandRolledFlag/PartnerOrders.cs) declares its flags and what to answer
when each one is off:

```csharp
app.MapPost("/partner/orders", Accept)
    .RequireFlag(ReleaseFlag, statusWhenOff: StatusCodes.Status404NotFound)
    .RequireFlag(KillSwitch, statusWhenOff: StatusCodes.Status503ServiceUnavailable);
```

`Accept`, the method that handles the order, has no `if` and doesn't know flags exist. After
launch, taking the release flag off the endpoint means deleting one line here.

### 3. Check every flag in one place

`RequireFlag` only attaches a label. The check happens in
[one middleware](src/HandRolledFlag/FeatureFlagGate.cs), code that runs on every request
before the endpoint does:

```csharp
if (required.FirstOrDefault(flag => !flags.IsEnabled(flag.Name)) is { } off)
    context.Response.StatusCode = off.StatusWhenOff;
else
    await next(context);
```

It finds the first flag that's off and answers with that flag's status. If all of them are
on, the request continues to the endpoint. The order of the labels matters, which is why the
release flag comes first.

**Why not an endpoint filter?** It's the more common choice in ASP.NET Core, but filters run
after the request body is parsed. Send malformed JSON to a switched-off endpoint and it
answers `400 Bad Request`, which reveals that it exists. The middleware runs earlier and
answers 404.

## What the tests prove

[The tests](tests/HandRolledFlag.Tests/PartnerOrdersTests.cs) start the real app in memory
and send real requests. They cover the off paths as carefully as the on path, because off is
what users get before launch and during an emergency:

- both flags on: the order is accepted;
- release flag off: 404, even if the kill switch is off too;
- kill switch off: 503;
- release flag off and malformed JSON: still 404.

Run them from this folder:

```bash
dotnet test tests/HandRolledFlag.Tests
```

## When you'd do it differently

- **404 or 503 is your choice.** 503 tells callers the problem is temporary. 404 tells an
  attacker less, but callers may think the endpoint is gone for good. Each flag picks its own.
- **The file is a stand-in.** `appsettings.json` usually ships with the code, so changing it in
  production often means a deploy. To switch features without one, the value has to live
  outside the deployed app. [Example 02](../02-feature-management) shows that step.
