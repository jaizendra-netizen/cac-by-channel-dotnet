using System.Globalization;

namespace OneGTMLab.CacByChannel;

/// <summary>Spend and new customers for one channel (rows of one channel are added together).</summary>
public sealed record Channel(string Name, double Spend, int NewCustomers)
{
    /// <summary>Spend per new customer; null when the channel won nobody.</summary>
    public double? Cac => NewCustomers == 0 ? null : Spend / NewCustomers;
}

public static class Cac
{
    public static List<Channel> ParseCsv(string text)
    {
        var lines = text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        if (lines.Count == 0) throw new ArgumentException("empty input");
        var head = lines[0].Split(',').Select(h => h.Trim()).ToList();
        int Idx(string n) { var i = head.IndexOf(n); if (i < 0) throw new ArgumentException($"missing column: {n}"); return i; }
        int ci = Idx("channel"), si = Idx("spend"), ni = Idx("new_customers");
        var by = new Dictionary<string, Channel>();
        foreach (var l in lines.Skip(1))
        {
            var f = l.Split(',').Select(x => x.Trim()).ToArray();
            if (!double.TryParse(f[si], NumberStyles.Float, CultureInfo.InvariantCulture, out var s) || s < 0 ||
                !int.TryParse(f[ni], NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n < 0)
                throw new ArgumentException($"bad spend or new_customers for {f[ci]}");
            by[f[ci]] = by.TryGetValue(f[ci], out var old) ? new Channel(f[ci], old.Spend + s, old.NewCustomers + n) : new Channel(f[ci], s, n);
        }
        return by.Values.ToList();
    }

    /// <summary>Cheapest channel first; channels with no customers last.</summary>
    public static List<Channel> Rank(IEnumerable<Channel> channels) =>
        channels.OrderBy(c => c.Cac is null ? 1 : 0).ThenBy(c => c.Cac ?? 0).ThenBy(c => c.Name, StringComparer.Ordinal).ToList();

    public static double? Blended(IEnumerable<Channel> channels)
    {
        var l = channels.ToList();
        var n = l.Sum(c => c.NewCustomers);
        return n == 0 ? null : l.Sum(c => c.Spend) / n;
    }

    /// <summary>Print the table; target (optional) marks channels whose CAC is above it.</summary>
    public static string Format(IEnumerable<Channel> channels, double? target = null)
    {
        var l = Rank(channels);
        var spend = l.Sum(c => c.Spend);
        var cust = l.Sum(c => c.NewCustomers);
        string C(double? v) => v is null ? "-" : v.Value.ToString("N0", CultureInfo.InvariantCulture);
        string Share(double part, double whole) => whole == 0 ? "0.0%" : (part / whole * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        var o = new System.Text.StringBuilder();
        o.AppendLine($"{"channel",-18}{"spend",10}{"customers",11}{"CAC",9}{"spend share",13}{"cust share",12}");
        foreach (var c in l)
        {
            var flag = target is not null && (c.Cac is null || c.Cac > target) ? "  over target" : "";
            o.AppendLine($"{c.Name,-18}{C(c.Spend),10}{c.NewCustomers,11}{C(c.Cac),9}{Share(c.Spend, spend),13}{Share(c.NewCustomers, cust),12}{flag}");
        }
        o.AppendLine($"{"blended",-18}{C(spend),10}{cust,11}{C(Blended(l)),9}");
        return o.ToString();
    }
}
