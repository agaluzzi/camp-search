namespace CampSearch;

public class AvailabilityInfo
{
    public IEnumerable<Campground> Campgrounds => campgrounds.Values;

    private readonly Dictionary<int, Campground> campgrounds = new();
    private readonly Dictionary<SiteKey, SiteInfo> sites = new();

    public AvailabilityInfo(Config config)
    {
        foreach (var campground in config.IncludedCampgrounds) {
            campgrounds[campground.Id] = campground;
        }
    }

    public SiteInfo GetOrCreateSite(Campground campground, int siteId, Func<SiteInfo> builder)
    {
        var key = new SiteKey(campground.Id, siteId);
        if (!sites.TryGetValue(key, out var site)) {
            site = builder();
            sites[key] = site;
        }
        return site;
    }

    public IEnumerable<SiteInfo> GetSites(Campground campground) => sites
        .Where(e => e.Key.CampgroundId == campground.Id)
        .Select(e => e.Value)
        .OrderBy(s => s.Number);

    private record SiteKey(int CampgroundId, int SiteId);
}

public class SiteInfo
{
    public required int Id { get; init; }
    public required string Loop { get; init; }
    public required SiteNumber Number { get; init; }
    public required string Notes { get; init; }

    private readonly SortedDictionary<DateOnly, Availability> availabilities = new();

    public void Update(DateOnly date, Availability availability)
    {
        availabilities[date] = availability;
    }

    public IEnumerable<Window> GetWindows()
    {
        Window? window = null;

        foreach (var date in availabilities.Where(e => e.Value == Availability.Available).Select(e => e.Key)) {
            var nextDay = date.AddDays(1);
            if (window == null) {
                window = new Window(Start: date, End: nextDay);
            }
            else {
                if (date == window.End) {
                    window = window with {End = nextDay};
                }
                else {
                    yield return window;
                    window = new Window(Start: date, End: nextDay);
                }
            }
        }

        if (window != null) {
            yield return window;
        }

    }

    public override string ToString()
    {
        var str = $"Site {Number}, ";
        if (!Loop.StartsWith("Loop")) {
            str += "Loop ";
        }
        str += Loop;
        if (Notes.Length > 0) {
            str += $", {Notes}";
        }
        return str;
    }
}

public enum Availability : byte
{
    Available,
    NotAvailable,
    NotYetReservable,
    FirstComeFirstServed,
    Reserved,
    NotReservableManagement,
    Closed,
}

public record Window(DateOnly Start, DateOnly End)
{
    public int Nights => End.DayOfYear - Start.DayOfYear;

    public override string ToString()
    {
        var str = Start.Month == End.Month ?
            $"{Start:MMM dd} - {End:dd}" :
            $"{Start:MMM dd} - {End:MMM dd}";

        return $"{str} ({Nights} nights)";
    }
}