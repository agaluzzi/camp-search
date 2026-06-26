using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CampSearch;

public record Config
{
    public required int MinimumNights { get; init; }
    public required string CacheDir { get; init; }
    public required bool CacheEnabled { get; init; }
    public required Campground[] Campgrounds { get; init; }
    public Campground[] IncludedCampgrounds => Campgrounds.Where(c => !c.Skip).ToArray();
    public required Event[] Events { get; init; }

    public static Config Load(string filePath)
    {
        var input = File.OpenRead(filePath);

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(PascalCaseNamingConvention.Instance)
            .WithEnforceRequiredMembers()
            .Build();

        return deserializer.Deserialize<Config>(new StreamReader(input));
    }
}

public record Campground
{
    public required string Name { get; init; }
    public required int Id { get; init; }
    public string CampsitePhotosId { get; init; } = "";
    public bool Skip { get; init; } = false;
    public string[] Favorites { get; init; } = [];
    public string[] Ignore { get; init; } = [];
}

public record Event
{
    public required string Name { get; init; }
    public required string Dates { get; init; }

    public DateOnly Start {
        get {
            var tokens = Dates.Split("to");
            return DateOnly.Parse(tokens[0]);
        }
    }

    public DateOnly End {
        get {
            var tokens = Dates.Split("to");
            return tokens.Length == 2 ? DateOnly.Parse(tokens[1]) : Start;
        }
    }

    public bool Overlaps(DateOnly start, DateOnly end)
    {
        var myStart = Start;
        var myEnd = End;

        for (var date = start; date <= end; date = date.AddDays(1)) {
            if (date >= myStart && date <= myEnd) {
                return true;
            }
        }
        return false;
    }
}