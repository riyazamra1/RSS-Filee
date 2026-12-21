// Verify that the About/support window exposes the RSS Project's current company and support destinations.

using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Filee.App.Services;
using Filee.App.Views;
using Filee.Core.Localization;

namespace Filee.App.Tests;

public class SponsorTests
{
    [AvaloniaTheory]
    [InlineData("en")]
    [InlineData("ko")]
    [InlineData("zh-CN")]
    public void Support_destinations_are_RSS_owned_and_language_independent(string language)
    {
        var ways = SponsorLinks.For(language);

        Assert.Equal(2, ways.Count);
        Assert.Equal(SponsorLinks.WebsiteUrl, ways[0].Url);
        Assert.Equal(SponsorLinks.SupportEmailUrl, ways[1].Url);
        Assert.Equal("Razeen Smart Solution", ways[0].Name);
        Assert.Equal("Email Support", ways[1].Name);
    }

    [AvaloniaTheory]
    [InlineData("en")]
    [InlineData("ko")]
    [InlineData("zh-CN")]
    public void Every_support_destination_has_its_icon_and_note(string language)
    {
        TestServices.EnsureInitialized(language);
        var window = SponsorWindow.Create(AppHost.Get<ILocalizer>());

        var ways = Assert.IsAssignableFrom<IEnumerable<SponsorWay>>(window.Ways.ItemsSource).ToList();
        Assert.Equal(2, ways.Count);
        Assert.All(ways, w =>
        {
            Assert.IsAssignableFrom<Geometry>(w.Icon);
            Assert.False(string.IsNullOrWhiteSpace(w.Note));
            Assert.DoesNotContain("sponsor.note.", w.Note);
        });
    }
}
