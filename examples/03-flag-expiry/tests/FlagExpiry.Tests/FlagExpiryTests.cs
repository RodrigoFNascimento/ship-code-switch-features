namespace FlagExpiry.Tests;

public class FlagExpiryTests
{
    // Fixed so this sample stays green forever. In a real project, use today's date:
    // DateOnly.FromDateTime(DateTime.UtcNow).
    private static readonly DateOnly Today = new(2027, 1, 15);

    [Fact]
    public void No_release_flag_is_overdue()
    {
        var overdue = Flags.All.OfType<ReleaseFlag>().Where(flag => flag.IsOverdue(Today));

        Assert.Empty(overdue);
    }

    [Theory]
    [InlineData("2027-02-28", false)]
    [InlineData("2027-03-01", false)] // the removal date itself is still on time
    [InlineData("2027-03-02", true)]
    public void Release_flag_is_overdue_after_its_removal_date(string today, bool overdue)
    {
        var flag = new ReleaseFlag("AnyFeature", RemoveBy: new DateOnly(2027, 3, 1));

        Assert.Equal(overdue, flag.IsOverdue(DateOnly.Parse(today)));
    }
}
