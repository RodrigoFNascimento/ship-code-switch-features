using Microsoft.Extensions.Configuration;

namespace LibraryFlag.Tests;

// Stands in for the central store. A real one (a config or flag service) plugs into .NET
// configuration the same way, so the app can't tell the difference.
public class FakeFlagStore : ConfigurationProvider, IConfigurationSource
{
    public void Switch(string flag, bool on)
    {
        Data[$"FeatureManagement:{flag}"] = on.ToString();
        OnReload(); // tells the running app that the configuration changed
    }

    public IConfigurationProvider Build(IConfigurationBuilder builder) => this;
}
