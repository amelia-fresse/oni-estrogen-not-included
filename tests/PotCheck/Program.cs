// Offline check: run Estrogenizer over every string in the game's .pot/.po files and verify
// that tags and placeholders are untouched and no English "oxygen", "oxylite" or "oxyfern" is left in visible text.
// Usage: dotnet run --project tests/PotCheck -- <path to StreamingAssets/strings>
using System.Text;
using System.Text.RegularExpressions;
using EstrogenNotIncluded;

string dir = args.Length > 0 ? args[0] : Path.Combine(Environment.GetEnvironmentVariable("HOME") ?? "",
    ".local/share/Steam/steamapps/common/OxygenNotIncluded/OxygenNotIncluded_Data/StreamingAssets/strings");

var tokenRx = new Regex(@"<[^<>]*>|\{[^{}]*\}");
var o2Rx = new Regex(@"(?<![A-Za-z0-9_])O[2\u2082](?![0-9])");
var co2Rx = new Regex(@"CO(<sub>2</sub>|2|\u2082)");
int failures = 0;

foreach (string file in Directory.GetFiles(dir).Where(f => f.EndsWith(".pot") || f.EndsWith(".po")).OrderBy(f => f))
{
    string field = file.EndsWith(".pot") ? "msgid" : "msgstr";
    var strings = ReadField(file, field);
    int changed = 0;
    foreach (var (ctx, s) in strings)
    {
        string r = Estrogenizer.Rewrite(s);
        if (r != s) changed++;
        var before = tokenRx.Matches(s).Select(m => m.Value).ToList();
        var after = tokenRx.Matches(r).Select(m => m.Value).ToList();
        if (!before.SequenceEqual(after)) Fail(ctx, "tags/placeholders changed", s, r);
        string visible = tokenRx.Replace(r, "");
        foreach (string word in new[] { "oxygen", "oxylite", "oxyfern" })
            if (visible.Contains(word, StringComparison.OrdinalIgnoreCase)) Fail(ctx, word + " left in visible text", s, r);
        if (field == "msgid" && o2Rx.IsMatch(visible)) Fail(ctx, "O2 symbol left in visible text", s, r);
        if (field == "msgid" && visible.Contains("Air Systems")) Fail(ctx, "Air Systems left", s, r);
        if (co2Rx.Matches(s).Count != co2Rx.Matches(r).Count) Fail(ctx, "CO2 changed", s, r);
    }
    Console.WriteLine($"{Path.GetFileName(file)}: {strings.Count} strings, {changed} rewritten");
    if (field == "msgid")
        foreach (var (ctx, s) in strings.Where(p => p.ctx is "STRINGS.ELEMENTS.OXYGEN.NAME" or "STRINGS.ELEMENTS.OXYGEN.DESC" or "STRINGS.ELEMENTS.OXYROCK.DESC" or "STRINGS.RESEARCH.TECHS.IMPROVEDOXYGEN.NAME" or "STRINGS.ELEMENTS.OXYROCK.NAME" or "STRINGS.CREATURES.SPECIES.OXYFERN.NAME" or "STRINGS.EQUIPMENT.PREFABS.OXYGEN_MASK.EFFECT" or "STRINGS.COLONY_ACHIEVEMENTS.MISC.BASIC_PUMPING"))
            Console.WriteLine($"  {ctx}\n    {s}\n -> {Estrogenizer.Rewrite(s)}");
}

Console.WriteLine(failures == 0 ? "OK" : $"{failures} FAILURES");
return failures == 0 ? 0 : 1;

void Fail(string ctx, string why, string s, string r)
{
    if (failures++ < 20) Console.WriteLine($"FAIL {ctx}: {why}\n  in:  {s}\n  out: {r}");
}

static List<(string ctx, string text)> ReadField(string path, string field)
{
    var result = new List<(string, string)>();
    string ctx = "", current = null, mode = null;
    void Flush() { if (mode == field && current is { Length: > 0 }) result.Add((ctx, current)); mode = null; current = null; }
    foreach (string line in File.ReadLines(path, Encoding.UTF8))
    {
        if (line.StartsWith("msgctxt ")) { Flush(); ctx = Unquote(line[8..]); mode = "msgctxt"; }
        else if (line.StartsWith("msgid ")) { Flush(); mode = "msgid"; current = Unquote(line[6..]); }
        else if (line.StartsWith("msgstr ")) { Flush(); mode = "msgstr"; current = Unquote(line[7..]); }
        else if (line.StartsWith("\"") && mode != null && mode != "msgctxt") current += Unquote(line);
        else if (line.Length == 0) Flush();
    }
    Flush();
    return result;
}

static string Unquote(string q)
{
    q = q.Trim();
    if (q.Length >= 2 && q[0] == '"' && q[^1] == '"') q = q[1..^1];
    return q.Replace("\\n", "\n").Replace("\\\"", "\"").Replace("\\\\", "\\");
}
