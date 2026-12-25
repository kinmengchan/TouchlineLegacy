using System.Text.Json;
using Touchline.Domain;

static JsonElement Read(string name) =>
    JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, name + ".json")));

static void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
}

var w = Read("winger");
var attack = w.GetProperty("attack");
Point Position(JsonElement p) => new(p[0].GetInt32() * 1000, p[1].GetInt32() * 1000);
var from = Position(attack.GetProperty(w.GetProperty("ballOwner").GetString()));
Check(w.GetProperty("hz").GetInt32() == PassDrill.Hz && w.GetProperty("ballOwner").GetString() == "CM", "kickoff");
foreach (string variant in new[] { "inside", "outside" })
{
    var lb = w.GetProperty("variants").GetProperty(variant).GetProperty("LB");
    var defence = w.GetProperty("defence").EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal)
        .Select((p, id) => new Marker(id, Position(p.Name == "LB" ? lb : p.Value))).ToArray();
    foreach (var result in new[] { Result.Intercepted, Result.Received, Result.Missed })
    {
        var receiver = Position(attack.GetProperty(result == Result.Intercepted ? "RW" : "RB"));
        var aim = result == Result.Missed ? new Point(receiver.X, receiver.Y - 2000) : receiver;
        PassDrill Start() => new(w.GetProperty("seed").GetInt32(), from, aim, receiver, defence);
        var first = Start();
        var replay = Start();
        double margin = first.MarginSeconds();
        Check(result == Result.Intercepted ? margin < 0 : margin > 0, "lane");
        for (int tick = 1; tick <= 600; tick++)
        {
            first.Step();
            replay.Step();
            Check(first.Tick == tick && first.Hash == replay.Hash, $"replay at {tick}");
        }
        Check(first.Outcome == result && (result != Result.Intercepted || first.Interceptor == 3), variant);
        if (result == Result.Intercepted)
        {
            ulong expected = variant == "inside" ? 0x66F8F3C97FFBAB2AUL : 0x94A8026E1CE81083UL;
            Check(first.Hash == expected, $"Unity parity: {variant}");
        }
        Console.WriteLine($"{variant} {result} margin={margin:F3}s hash={first.Hash:X16}");
    }
}

Check(Read("clubs").GetArrayLength() == 8, "clubs");
var training = Read("training");
(int, int, int, int)? Forecast(int energy, int fatigue, int sharp, string activity)
{
    var session = training.GetProperty(activity);
    int cost = session.GetProperty("cost").GetInt32();
    if (energy < cost || (fatigue >= 70 && cost >= 16)) return null;
    int Clamp(int n) => Math.Clamp(n, 0, 100);
    int e = Clamp(Clamp(energy - cost) + 25);
    int f = Clamp(Clamp(fatigue + session.GetProperty("load").GetInt32()) - 15);
    return (e, f, sharp, (60 * e + 25 * (100 - f) + 15 * sharp + 50) / 100);
}
Check(Forecast(56,48,80,"finishing") == (63,43,80,64) && Forecast(56,48,80,"active") == (93,15,80,89), "Friday");
Check(Forecast(10,0,80,"finishing") == null && Forecast(90,70,80,"sprints") == null, "limits");

// Enumerate every ordering within each connected component before combining endings.
var rows = JsonSerializer.Deserialize<Story[]>(Read("events"));
var stories = rows.ToDictionary(s => s.id);
int Slots(IEnumerable<string> ids) => ids.Select(i => (stories[i].arc, stories[i].slot)).Distinct().Count();
Check(rows.Length == 48 && rows.Select(s => s.arc).Distinct().Count() == 8 && Slots(stories.Keys) == 40, "catalogue");
var paths = new List<HashSet<string>> { new() };
foreach (var group in rows.GroupBy(s => s.arc == "press" ? "film" : s.arc))
{
    var ids = group.Select(s => s.id).ToHashSet();
    foreach (var s in group)
    {
        Check(ids.IsSupersetOf(s.requiresAny.Concat(s.excludes)), "references");
        Check(s.excludes.All(i => stories[i].excludes.Contains(s.id)), "mutual exclusions");
    }
    var seen = new HashSet<string>();
    var endings = new List<HashSet<string>>();
    void Explore(HashSet<string> done)
    {
        if (!seen.Add(string.Join(",", done.Order(StringComparer.Ordinal)))) return;
        bool terminal = true;
        foreach (var s in group)
        {
            if (done.Contains(s.id) || done.Overlaps(s.excludes) ||
                (s.requiresAny.Length > 0 && !done.Overlaps(s.requiresAny))) continue;
            terminal = false;
            var next = new HashSet<string>(done) { s.id };
            Check(Slots(next) == Slots(done) + 1, s.id);
            Explore(next);
        }
        if (!terminal) return;
        Check(Slots(done) == (group.Key == "film" ? 10 : 5), "dead end");
        endings.Add(done);
    }
    Explore(new());
    paths = paths.SelectMany(p => endings.Select(e => p.Union(e).ToHashSet())).ToList();
}
Check(paths.Count == 192 && paths.Any(a => paths.Any(b => a.Union(b).Count() == 48)), "family collection");
Console.WriteLine("PASS: replays, recovery and 192 complete paths");

record Story(string id, string arc, int slot, string[] requiresAny, string[] excludes);
