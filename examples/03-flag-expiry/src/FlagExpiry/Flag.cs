namespace FlagExpiry;

public abstract record Flag(string Name);

// Temporary: hides a feature until launch. It can't be declared without a removal date.
public record ReleaseFlag(string Name, DateOnly RemoveBy) : Flag(Name)
{
    public bool IsOverdue(DateOnly today) => today > RemoveBy;
}

// Permanent: it's there for emergencies, so it has an owner instead of a removal date.
public record KillSwitch(string Name, string Owner) : Flag(Name);
