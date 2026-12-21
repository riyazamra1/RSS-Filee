using Filee.App.Services;
using Filee.Engines.Infrastructure;
using Xunit;

namespace Filee.App.Tests;

public sealed class UpdateServiceMirrorTests
{
    [Fact]
    public void Upstream_download_mirrors_are_disabled_until_RSS_owns_the_endpoints()
    {
        Assert.Empty(UpdateService.MirrorRoot);
        Assert.Empty(EngineDownloads.MirrorRoot);
    }
}
