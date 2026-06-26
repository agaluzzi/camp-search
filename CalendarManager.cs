using System.Collections.Immutable;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;

namespace CampSearch;

public class CalendarManager
{
    private readonly Config config;
    private readonly RecreationGovClient client;
    private readonly AvailabilityInfo availabilityInfo;

    public CalendarManager(Config config)
    {
        this.config = config;
        client = new RecreationGovClient(config);
        availabilityInfo = new AvailabilityInfo(config);
    }

    public async Task<CalendarEvent[]> GetEvents(DateOnly start, DateOnly end)
    {
        await client.SearchAsync(availabilityInfo, start, end);

        var events = new List<CalendarEvent>();

        foreach (var e in config.Events.Where(e => e.Overlaps(start, end))) {
            events.Add(new CalendarEvent(e.Start, e.End) {
                Title = e.Name,
                Url = "",
                BackgroundColor = "#666",
                BorderColor = "#666",
                TextColor = "#fff",
            });
        }

        foreach (var campground in availabilityInfo.Campgrounds) {
            var favorites = SiteFilter.Build(campground.Favorites);
            var exclude = SiteFilter.Build(campground.Ignore);

            var bgColor = GetBackgroundColor(campground);
            var textColor = GetTextColor(bgColor);

            var sites = availabilityInfo.GetSites(campground)
                .Where(s => !exclude.Matches(s))
                .ToImmutableArray();

            foreach (var site in sites) {
                var windows = site.GetWindows().Where(w => w.Nights >= config.MinimumNights).ToArray();
                if (windows.Length > 0) {
                    foreach (var window in windows) {
                        var icons = favorites.Matches(site) ? "❤️ " : "";

                        var links = new List<string>();
                        links.Add($"https://www.recreation.gov/camping/campsites/{site.Id}");
                        if (site.Number.Number > 0) {
                            links.Add(
                                $"https://www.campsitephotos.com/campground/co/{campground.CampsitePhotosId}/photos/{campground.CampsitePhotosId}-{site.Number.Number:000}");
                        }

                        events.Add(new CalendarEvent(window.Start, window.End) {
                            Title = $"{campground.Name} ~ {site.Loop} ~ {site.Number} {icons}",
                            Url = string.Join(", ", links),
                            BackgroundColor = ToHex(bgColor),
                            BorderColor = ToHex(bgColor),
                            TextColor = ToHex(textColor),
                        });
                    }
                }
            }
        }

        return events.OrderBy(e => e.Title).ToArray();
    }

    private Color GetBackgroundColor(Campground campground)
    {
        var bytes = Encoding.UTF8.GetBytes(campground.Name);
        var hash = MD5.HashData(bytes);
        return Color.FromArgb(alpha: 0xFF, red: hash[0], green: hash[1], blue: hash[2]);
    }

    private Color GetTextColor(Color background)
    {
        var r = background.R;
        var g = background.G;
        var b = background.B;
        var yiq = r * 0.299 + g * 0.587 + b * 0.114;
        return yiq >= 150 ? Color.Black : Color.White;
    }

    private string ToHex(Color color)
    {
        var rgb = color.ToArgb() & 0xFFFFFF;
        return $"#{rgb:X6}";
    }
}