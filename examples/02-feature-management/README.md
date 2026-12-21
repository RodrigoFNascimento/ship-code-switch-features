# 02: The same flag with Microsoft.FeatureManagement

The library replaces example 01's hand-written gate. The test switches the flag while the app
is running, and the next request already sees the new value: no restart, no deploy.
`FakeFlagStore` stands in for a central config or flag service.

Worth knowing: `WithFeatureGate` is an endpoint filter, so it runs after the request body is
parsed. A malformed order gets a 400 even when the flag is off.

Run it with `dotnet test tests/LibraryFlag.Tests` from this folder.
