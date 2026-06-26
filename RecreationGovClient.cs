using System.Text.Json;
using System.Web;

namespace CampSearch;

public class RecreationGovClient(Config config)
{
    private readonly HttpClient http = new();

    public async Task SearchAsync(AvailabilityInfo info, DateOnly start, DateOnly end)
    {
        for (var date = start.AddDays(-(start.Day - 1)); date <= end; date = date.AddMonths(1)) {
            foreach (var campground in info.Campgrounds) {
                await SearchCampgroundMonthAsync(campground, date.Year, (Month) date.Month, info);
            }
        }
    }

    public async Task SearchAsync(AvailabilityInfo info, int year, params Month[] months)
    {
        foreach (var campground in info.Campgrounds) {
            foreach (var month in months) {
                await SearchCampgroundMonthAsync(campground, year, month, info);
            }
        }
    }

    private async Task SearchCampgroundMonthAsync(Campground campground, int year, Month month, AvailabilityInfo info)
    {
        Log.Debug($"Searching... {campground.Name} ~ {month}, {year}");

        var data = await FetchAvailabilityAsync(campground.Id, year, month);

        foreach (var site in data.Campsites.Values) {
            var id = int.Parse(site.Id);

            var siteInfo = info.GetOrCreateSite(
                campground,
                id,
                () => {
                    var notes = site.Type.ToLowerInvariant() switch {
                        "standard nonelectric" => "",
                        "standard electric" => "electric",
                        "tent only nonelectric" => "tent only",
                        _ => ""
                    };
                    if (site.Capacity.ToLowerInvariant() == "double") {
                        notes += ", double";
                    }

                    return new SiteInfo {
                        Id = id,
                        Loop = site.Loop,
                        Number = SiteNumber.Parse(site.Site),
                        Notes = notes,
                    };
                });

            foreach (var entry in site.Availabilities) {
                var date = DateOnly.FromDateTime(entry.Key);

                Availability availability = entry.Value switch {
                    "Available" => Availability.Available,
                    "Not Available" => Availability.NotAvailable,
                    "Not Reservable" => Availability.FirstComeFirstServed,
                    "NYR" or "Open" => Availability.NotYetReservable,
                    "Reserved" => Availability.Reserved,
                    "Not Reservable Management" => Availability.NotReservableManagement,
                    "Closed" => Availability.Closed,
                    _ => throw new Exception(
                        $"Unexpected availability '{entry.Value}' for site {site.Site} at {campground.Name} on {date}")
                };

                siteInfo.Update(date, availability);
            }
        }
    }

    private async Task<CampgroundAvailability> FetchAvailabilityAsync(int campgroundId, int year, Month month)
    {
        var cacheFile = Path.Combine(config.CacheDir, $"{campgroundId}-{year}-{month}.json");

        string json;

        if (config.CacheEnabled && File.Exists(cacheFile)) {
            json = await File.ReadAllTextAsync(cacheFile);
        }
        else {
            var startDate = HttpUtility.UrlEncode($"{year:00}-{(int) month:00}-01T00:00:00.000Z").ToUpperInvariant();
            var uri =
                $"https://www.recreation.gov/api/camps/availability/campground/{campgroundId}/month?start_date={startDate}";
            var response = await http.GetAsync(uri);
            json = await response.Content.ReadAsStringAsync();

            if (config.CacheEnabled) {
                Directory.CreateDirectory(config.CacheDir);
                await File.WriteAllTextAsync(cacheFile, json);
            }
        }

        try {
            return JsonSerializer.Deserialize<CampgroundAvailability>(json)!;
        }
        catch (Exception e) {
            throw new Exception($"Failed to deserialize JSON response (below)\n{json}", e);
        }
    }
}