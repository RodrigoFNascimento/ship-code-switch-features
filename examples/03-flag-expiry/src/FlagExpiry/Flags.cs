namespace FlagExpiry;

public static class Flags
{
    // The one list of every flag in the app.
    public static readonly IReadOnlyList<Flag> All =
    [
        new ReleaseFlag("PartnerOrdersReleased", RemoveBy: new DateOnly(2027, 3, 1)),
        new KillSwitch("PartnerOrdersAccepting", Owner: "Security"),
    ];
}
