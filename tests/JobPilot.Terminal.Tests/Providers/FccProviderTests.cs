using JobPilot.Terminal.Providers;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace JobPilot.Terminal.Tests.Providers;

public sealed class FccProviderTests
{
    [Fact]
    public void FccIsRegisteredAndUsesTheOfficialLauncher()
    {
        Assert.Same(Provider.Fcc, Provider.Parse("fcc"));
        Assert.Equal("FCC Claude", Provider.Fcc.DisplayName);
        Assert.Equal("fcc-claude", Provider.Fcc.Executable);
        Assert.Empty(Provider.Fcc.BuildArgs("unused", NullLogger.Instance));
        Assert.Contains(Provider.Infos, provider => provider.Id == "fcc");
    }
}
