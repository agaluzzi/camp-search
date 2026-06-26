namespace CampSearch;

public interface ISiteFilter
{
    bool Matches(SiteInfo site);
}

public record SimpleFilter(SiteNumber Number) : ISiteFilter
{
    public bool Matches(SiteInfo site)
    {
        return site.Number == Number;
    }
}

public record RangeFilter(SiteNumber Min, SiteNumber Max) : ISiteFilter
{
    public bool Matches(SiteInfo site)
    {
        return site.Number >= Min && site.Number <= Max;
    }
}

public class CompositeFilter(IReadOnlyList<ISiteFilter> filters) : ISiteFilter
{
    public bool Matches(SiteInfo site)
    {
        return filters.Any(f => f.Matches(site));
    }
}

public static class SiteFilter
{
    public static ISiteFilter Build(IEnumerable<string> items)
    {
        var filters = new List<ISiteFilter>();

        foreach (var item in items) {
            if (item.Contains('-')) {
                var tokens = item.Split('-', count: 2);
                filters.Add(new RangeFilter(Min: SiteNumber.Parse(tokens[0]), Max: SiteNumber.Parse(tokens[1])));
            }
            else {
                filters.Add(new SimpleFilter(SiteNumber.Parse(item)));
            }
        }

        return filters.Count == 1 ? filters[0] : new CompositeFilter(filters);
    }
}