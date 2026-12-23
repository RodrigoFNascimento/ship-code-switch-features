# 03: Flags that can't be forgotten

A release flag has done its job once the feature is live for everyone. If nobody deletes it,
the code keeps a path that no one uses, no one remembers, and someone may switch by accident.
"We'll clean it up later" depends on somebody remembering.

This example makes the build remember. Every release flag is declared with a removal date,
and **a test fails once that date has passed.**

## Two kinds of flag, two rules

Not every flag should expire. [The types](src/FlagExpiry/Flag.cs) say which is which:

```csharp
public record KillSwitch(string Name, string Owner) : Flag(Name);
```

- A **release flag** hides a feature until launch. It's temporary, so it can't be declared
  without a `RemoveBy` date.
- A **kill switch** turns a feature off in an emergency. It's permanent, so it has an `Owner`
  instead: someone who knows what it does and when to use it.

The compiler enforces this. Leave the date out of a release flag and the code doesn't build.

## How it works

### 1. Declare every flag in one list

[`Flags.All`](src/FlagExpiry/Flags.cs) is the only place where flags are declared:

```csharp
public static readonly IReadOnlyList<Flag> All =
[
    new ReleaseFlag("PartnerOrdersReleased", RemoveBy: new DateOnly(2027, 3, 1)),
    new KillSwitch("PartnerOrdersAccepting", Owner: "Security"),
];
```

It also answers "which flags do we have?" without searching the code.

### 2. Let a test check the dates

[The test](tests/FlagExpiry.Tests/FlagExpiryTests.cs) looks for release flags past their date
and expects to find none:

```csharp
var overdue = Flags.All.OfType<ReleaseFlag>().Where(flag => flag.IsOverdue(Today));

Assert.Empty(overdue);
```

Kill switches are never checked, because `OfType<ReleaseFlag>()` leaves them out.

## See it fail

Run the tests from this folder with the [.NET SDK](https://dotnet.microsoft.com/download) 10 or
later:

```bash
dotnet test tests/FlagExpiry.Tests
```

They pass. Now, in `tests/FlagExpiry.Tests/FlagExpiryTests.cs`, move `Today` to one day after
the removal date, `new(2027, 3, 2)`, and run them again. The failure names the flag and its
date (the date format follows your system's language):

```text
Assert.Empty() Failure: Collection was not empty
Collection: [ReleaseFlag { Name = PartnerOrdersReleased, RemoveBy = 01/03/2027 }]
```

In a project where the tests run on every change, this leaves the team two ways forward:

1. **Delete the flag** and the code path it was hiding.
2. **Move the date**, in a commit that someone reviews.

Either is fine. Keeping a flag becomes a decision, not something everyone forgot.

## Before you use it

- **Use the real date.** `Today` is fixed here so this sample doesn't start failing in March
  2027. In your project, use `DateOnly.FromDateTime(DateTime.UtcNow)`.
- **The build can fail on a day nobody touched the flag.** That's the point, but it can block
  an unrelated or urgent change. If that's too strict for your team, report overdue flags as a
  warning instead.
- **The list only covers the flags in it.** Have your code take flag names from this list, so
  a flag can't be used without being declared.
