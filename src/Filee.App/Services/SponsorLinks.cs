// RSS Project support and contact destinations.
namespace Filee.App.Services;

public sealed record SponsorLink(string Id, string Name, string Url, string Icon, string Color);

public static class SponsorLinks
{
    public const string WebsiteUrl = "https://www.rsscctvsolution.eu.cc";
    public const string SupportEmailUrl = "mailto:rsscctvsolution@gmail.com";

    private static readonly SponsorLink Website =
        new("website", "Razeen Secure Solution", WebsiteUrl, "Icon.Link", "#B88A2B");

    private static readonly SponsorLink Support =
        new("support", "Email Support", SupportEmailUrl, "Icon.Heart", "#2E9E6B");

    public static IReadOnlyList<SponsorLink> For(string language) => [Website, Support];
}
