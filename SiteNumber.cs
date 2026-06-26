using System.Text.RegularExpressions;

namespace CampSearch;

public record SiteNumber : IComparable<SiteNumber>
{
    public static SiteNumber Parse(string str)
    {
        var regex = new Regex(@"^([a-zA-Z]*)(\d*)(-\w+)?$");
        var match = regex.Match(str);
        if (!match.Success) {
            throw new ArgumentException($"Can't parse site number '{str}'");
        }
        var prefix = match.Groups[1].Value;
        var numberStr = match.Groups[2].Value;
        var number = numberStr.Length > 0 ? int.Parse(numberStr) : 0;
        return new SiteNumber(str, prefix, number);
    }

    public string Value { get; }
    public string Prefix { get; }
    public int Number { get; }

    private SiteNumber(string value, string prefix, int number)
    {
        Value = value;
        Prefix = prefix;
        Number = number;
    }

    public override string ToString()
    {
        return Value;
    }

    public int CompareTo(SiteNumber? other)
    {
        if (other is null) {
            return -1;
        }
        var result = string.Compare(Prefix, other.Prefix, StringComparison.InvariantCulture);
        if (result == 0) {
            result = Number.CompareTo(other.Number);
        }
        return result;
    }

    public static bool operator <(SiteNumber left, SiteNumber right) => left.CompareTo(right) < 0;
    public static bool operator >(SiteNumber left, SiteNumber right) => left.CompareTo(right) > 0;
    public static bool operator <=(SiteNumber left, SiteNumber right) => left.CompareTo(right) <= 0;
    public static bool operator >=(SiteNumber left, SiteNumber right) => left.CompareTo(right) >= 0;
}