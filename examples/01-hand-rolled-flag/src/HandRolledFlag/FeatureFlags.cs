namespace HandRolledFlag;

public interface IFeatureFlags
{
    bool IsEnabled(string flag);
}

public class ConfigurationFeatureFlags(IConfiguration configuration) : IFeatureFlags
{
    // Read on every call, never cached in a field: that's what lets it change at runtime.
    // A flag that isn't configured is off, so forgetting one never exposes a feature.
    public bool IsEnabled(string flag) =>
        configuration.GetValue($"Features:{flag}", defaultValue: false);
}
