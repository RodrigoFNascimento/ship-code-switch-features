# 03: Flags that expire

Every flag is declared in one list. A release flag can't be declared without a `RemoveBy`
date, and a test fails the build once that date has passed. Keeping the flag then takes a
reviewed commit. Kill switches are permanent: they have an owner instead of a date.

Run it with `dotnet test tests/FlagExpiry.Tests` from this folder.
