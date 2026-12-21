# 01: Hand-rolled flag

One endpoint, `POST /partner/orders`, behind two flags checked in a single place:

- a **release flag** that hides the endpoint until launch (off → 404, as if it didn't exist);
- a **kill switch** that turns it off in an emergency (off → 503, temporarily unavailable).

What "off" answers is a parameter of each flag. The tests cover the on and off paths of both.

Run it with `dotnet test tests/HandRolledFlag.Tests` from this folder.
