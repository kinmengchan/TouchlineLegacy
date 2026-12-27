using System.Text.Json;
using Touchline.Domain;
using Touchline.Gameplay;

// Compare repeatable season profiles against all simulated top-flight standouts.
if (args.Contains("--award-sweep"))
{
    var field=JsonSerializer.Deserialize<Nation[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"nations.json")),
        new JsonSerializerOptions { IncludeFields=true })!;
    foreach(var profile in new[] {
        ("Third tier champion",3,3,95,18,12,true),
        ("Developing champion",1,1,85,12,10,true),
        ("Elite starter",1,3,78,6,7,false),
        ("Elite champion",1,3,90,14,11,true),
        ("Elite exceptional",1,3,97,18,13,true)
    })
    {
        int won=0, finalists=0, nominated=0;
        for(int season=2026;season<2050;season++)
        {
            var entry=new SeasonRecord {year=season,club="Reference XI",games=14,
                tier=profile.Item2,strength=profile.Item3,ratingTotal=14*profile.Item4,
                goals=profile.Item5,wins=profile.Item6,leagueTitle=profile.Item7};
            entry.Vote(new AcademyWeek(),field);
            if(entry.fieldSize!=field.Sum(n=>n.sizes[0])) throw new InvalidOperationException("Incomplete world ballot");
            if(entry.rank>0) nominated++;
            if(entry.rank is >0 and <=5) finalists++;
            if(entry.rank==1) won++;
        }
        Console.WriteLine($"{profile.Item1}: {nominated}/24 eligible, {finalists} top five, {won} wins");
    }
    return;
}

// Fixed setup, no defenders other than the keeper. Compare execution, not team tactics.
if (args.Contains("--shot-sweep"))
{
    foreach (var style in new[] { ShotMethod.Normal, ShotMethod.Power })
    foreach (int metres in new[] { 12, 18, 25, 32, 40, 55 })
    {
        int scored=0, missed=0, stopped=0, shortBall=0;
        for (int seed=872101;seed<872301;seed++)
        {
            var test=FullMatch.Start(seed,Situation.Finish);
            for (int i=0;i<22;i++) if (i!=FullMatch.User && i!=11) test.cards[i]=2;
            test.x=test.squad[FullMatch.User].x=0;
            test.y=test.squad[FullMatch.User].y=52111-metres*1000;
            Check(test.Choose(MatchAction.Shoot,850,1000,100,style),"shot accepted");
            for (int tick=0;tick<600 && test.shot;tick++) test.Step();
            scored+=test.goals[0];
            if (test.keeperOutcome==KeeperOutcome.Wide) missed++;
            else if (test.catches+test.parries>0) stopped++;
            else if (test.underhit) shortBall++;
        }
        Check(scored+missed+stopped+shortBall==200,"all shots resolved");
        Console.WriteLine($"{style} {metres}m {scored} goals {missed} misses {stopped} stops {shortBall} short");
    }
    return;
}

static JsonElement Read(string name) =>
    JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, name + ".json")));

static void Check(bool ok, string label)
{
    if (!ok) throw new Exception(label);
}

var glasswater = Read("glasswater.v1").Deserialize<GlasswaterFixture>(
    new JsonSerializerOptions { IncludeFields = true });
foreach (var (name, seed) in new[] { ("close", 872101), ("follow", 872102), ("delay", 872103) })
{
    var right = glasswater.Load(name).State;
    var retry = glasswater.Load(name, true);
    var left = retry.State;
    Check(right.Seed == seed && right.ClockTicks == 5232 * 60 && right.BallOwner == 8, name);
    Check(!right.InOffsidePositionAtRelease(7) && !left.InOffsidePositionAtRelease(7), name);
    retry.State.Mirror();
    Check(retry.State.Equals(right), "mirror " + name);
    retry.State.ClockTicks++;
    retry.State.BallOwner = 4;
    retry.Reset();
    Check(retry.State.Equals(left), "retry " + name);
    var release = right;
    release.Winger.y = release.Defender.y;
    Check(!release.InOffsidePositionAtRelease(7), "level " + name);
    release.Winger.y++;
    Check(release.InOffsidePositionAtRelease(7), "beyond " + name);
    Console.WriteLine($"PASS: Glasswater {name} both flanks seed={seed}");
}

var steering = Read("steering.v1").Deserialize<SteeringProfile>(
    new JsonSerializerOptions { IncludeFields = true });
var origin = glasswater.Load("close").State;
foreach (var (lane, x, y) in new[] { ("wide", 0, 1000), ("inside", -1000, 1000), ("short", 0, -1000) })
{
    var run = new WingerRun(origin,steering);
    run.Input(1,RunControl.Steer,RunPhase.Down);
    run.Input(1,RunControl.Steer,RunPhase.Move,x,y);
    for (int tick = 0; tick < 120; tick++) run.Step();
    var end = run.State.Winger;
    Check(lane switch {
        "wide" => end.x >= origin.Winger.x && end.y > origin.Winger.y,
        "inside" => end.x < origin.Winger.x && end.y > origin.Winger.y,
        _ => end.y < origin.Winger.y
    }, lane);
    var replay = new WingerRun(origin,steering);
    foreach (var e in run.History)
        replay.Input(e.Pointer,e.Control,e.Phase,e.X,e.Y);
    for (int frame = 0; frame < 60; frame++) { replay.Step(); replay.Step(); }
    Check(replay.State.Equals(run.State),lane+" paired replay");
    Console.WriteLine($"PASS: seed={origin.Seed} {lane} tick=120 x={end.x} y={end.y} mm");
}

foreach (var (variant,sprint,result) in new[]{
    ("close",false,PlayResult.Received), ("follow",false,PlayResult.Goal),
    ("delay",false,PlayResult.Goal), ("delay",true,PlayResult.Intercepted)})
foreach (bool leftSide in new[]{false,true})
{
    ulong Simulate()
    {
        var start = glasswater.Load(variant,leftSide).State;
        var live = new WingerRun(start,steering,true);
        live.Input(1,RunControl.Steer,RunPhase.Down,0,1000);
        if (sprint) live.Input(2,RunControl.Sprint,RunPhase.Down);
        ulong hash=14695981039346656037UL;
        void Mix(int value) => hash=unchecked((hash^(uint)value)*1099511628211UL);
        bool carried=false;
        for (int t=0;t<steering.play.duration;t++)
        {
            live.Step();
            var frame=live.State;
            carried |= live.Play.Plan.Action==BreakAction.Carry;
            Mix(frame.ClockTicks); Mix(frame.BallOwner); Mix(frame.Ball.X); Mix(frame.Ball.Y);
            Mix(frame.HomeGoals); Mix((int)live.Play.Plan.Action); Mix((int)live.Play.Result);
            foreach (var actor in new[]{frame.Carrier,frame.Winger,frame.Defender,frame.Keeper})
            { Mix(actor.x); Mix(actor.y); Mix(actor.vx); Mix(actor.vy); }
            if (live.Play.Result!=PlayResult.Live) break;
        }
        Check(live.Play.Result==result,variant+" got "+live.Play.Result);
        if (variant=="close") Check(live.Play.Window.Count==1,"receiving window");
        if (variant=="follow")
        {
            Check(live.Play.SpaceGained>0,"marker response");
            Check(live.Play.Credit.Count==1 && live.Play.Credit.Best?.Kind==Contribution.Decoy,"single decoy");
        }
        if (variant=="delay") Check(carried,"delayed release");
        return hash;
    }
    ulong hash=Simulate();
    Check(hash==Simulate(),"repeat live break");
    Console.WriteLine($"PASS {variant} left={leftSide} {result} {hash:X16}");
}
foreach (bool assist in new[]{false,true})
foreach (bool mirror in new[]{false,true})
{
    foreach (int sideways in new[]{0,200,-400,600})
    {
        var testRun = new WingerRun(glasswater.Load("close",mirror).State,steering,true);
        testRun.ReceiveAssist=assist;
        testRun.Input(1,RunControl.Steer,RunPhase.Down,sideways*(mirror?-1:1),1000);
        bool released=false;
        for(int i=0;i<steering.play.duration;i++)
        {
            testRun.Step();
            if (!released && testRun.Play.Window.Count>0)
                released=testRun.Input(1,RunControl.Steer,RunPhase.Up);
        }
        Check(released && testRun.Play.Result==(assist ? PlayResult.Received : PlayResult.Missed),
            "release on view switch");
        Console.WriteLine($"release assist={assist} left={mirror} sideways={sideways} window={released} result={testRun.Play.Result}");
    }
}
foreach (bool mirror in new[]{false,true})
foreach (var (action,delay,aimX) in new[]{(FirstAction.Touch,0,0),(FirstAction.Pass,0,0),(FirstAction.Shoot,0,0),(FirstAction.Shoot,0,775),(FirstAction.Shoot,0,-775),(FirstAction.Pass,27,0),(FirstAction.Pass,34,0),(FirstAction.Touch,0,340),(FirstAction.Touch,0,800)})
{
    var drill=new WingerRun(glasswater.Load("close",mirror).State,steering,true) { ReceiveAssist=true };
    drill.Play.EnableReceiving();
    var first=drill.Play.Contact;
    drill.Input(1,RunControl.Steer,RunPhase.Down,0,1000);
    for(int tick=0;tick<120 && !first.Active;tick++) drill.Step();
    Check(first.Active,"open first touch");
    drill.Input(1,RunControl.Steer,RunPhase.Up);
    for (int t=0;t<delay;t++) drill.Step();
    var target=Meeting.At(drill.State.Carrier,PassDrill.Reaction);
    Check(first.Begin(2,action,new Point(mirror?1000:-1000,0),target),"fresh press");
    Check(first.Release(2,mirror?-aimX:aimX,0),"commit");
    for(int tick=0;tick<360 && drill.Play.Result==PlayResult.Live;tick++) drill.Step();
    Console.WriteLine($"First {action} {delay} {aimX} left={mirror} {first.Used} result={drill.Play.Result} actual={first.Actual} contact={first.ContactTick} flight={first.FlightTicks}");
    var expected=action switch
    {
        FirstAction.Touch=>PlayResult.Received,
        FirstAction.Shoot=>aimX==0 ? PlayResult.Saved : PlayResult.Goal,
        _=>delay==0 ? PlayResult.Intercepted : delay==27 ? PlayResult.Missed : PlayResult.Returned
    };
    Check(drill.Play.Result==expected && first.Used==(mirror?Boot.Right:Boot.Left),"mirrored first action");
    Check(first.Struck && first.Action==action && first.FlightTicks>0,"resolve once");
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

var kick=FullMatch.Start(872101,Situation.Penalty);
kick.Choose(MatchAction.Shoot,-850,1000,75,ShotMethod.Power);
for(int f=0;f<200;f++) kick.Step();
Check(kick.finished && kick.goals[0]==1,"penalty high left");
foreach (var sample in Enum.GetValues<Situation>())
{
    var game=FullMatch.Start(872101,sample);
    if(game.Practice)
    {
        var demo=FullMatch.Start(game.seed,sample);
        for(int i=0;i<1200 && !demo.pending && !demo.finished;i++) demo.Step();
        if(sample==Situation.Rebound) Check(demo.secondChance && demo.parries==1,"second chance after parry");
        Check(demo.pending && (sample!=Situation.Aerial || demo.inAir),"practice prompt "+sample);
        Console.WriteLine($"REVIEW {sample} tick {demo.tick} pending {demo.pending} air {demo.inAir} {demo.news}");
    }
    game.delegated=true;
    for(int frame=0;frame<410000 && !game.finished;frame++)
    {
        if (game.interval) game.NextHalf();
        game.Step();
    }
    Console.WriteLine($"{sample} {game.tick} {game.goals[0]}-{game.goals[1]} shots {game.shots[0]}/{game.shots[1]} passes {game.passes[0]}/{game.passes[1]} {game.news}");
    Check(game.finished && game.squad.Length==22,"Full-match lifecycle "+sample);
}

for(int seed=872102;seed<=872108;seed++)
{
    var game=FullMatch.Start(seed);
    game.keyMoments=seed%2==0;
    int prompts=0;
    for(int frame=0;frame<410000 && !game.finished;frame++)
    {
        if(game.interval) game.NextHalf();
        if(game.pending)
        {
            prompts++;
            var action=game.defending ? MatchAction.Tackle :
                game.restart==Restart.Penalty ? MatchAction.Shoot : MatchAction.Pass;
            Check(game.Choose(action),"decision accepted");
        }
        game.Step();
    }
    Console.WriteLine($"Fixture {seed}: {game.goals[0]}-{game.goals[1]} shots {game.shots[0]}/{game.shots[1]} passes {game.passes[0]}/{game.passes[1]} decisions {prompts}, cautions {game.cards.Sum()}");
    Check(prompts<(game.keyMoments ? 50 : 300),"repeated prompt regression");
    Check(game.finished && game.period==2 && game.tick>=90*3600 && prompts>0,"full time and player actions");
}
// Optional long run. A resumed fixture must reproduce every ball position and the entire final save.
if (args.Contains("--paired-matches"))
{
    var options = new JsonSerializerOptions { IncludeFields = true };
    for (int seed = 872101; seed < 872121; seed++)
    {
        var live = FullMatch.Start(seed);
        var resumed = FullMatch.Start(seed);
        live.delegated = resumed.delegated = true;
        for (int frame = 0; frame < 410000 && !live.finished; frame++)
        {
            if (live.interval) { live.NextHalf(); resumed.NextHalf(); }
            if (frame == 60000 || frame == 240000)
                resumed = JsonSerializer.Deserialize<FullMatch>(JsonSerializer.Serialize(resumed, options), options)!;
            live.Step();
            resumed.Step();
            if (live.x != resumed.x || live.y != resumed.y || live.tick != resumed.tick ||
                live.team != resumed.team || live.goals[0] != resumed.goals[0] || live.goals[1] != resumed.goals[1])
                throw new Exception($"Resume divergence seed {seed} frame {frame}");
        }
        Check(live.finished && JsonSerializer.Serialize(live, options) == JsonSerializer.Serialize(resumed, options),
            $"Final save mismatch seed {seed}");
        Console.WriteLine($"Paired {seed} passed {live.goals[0]}-{live.goals[1]}");
    }
}
record Story(string id, string arc, int slot, string[] requiresAny, string[] excludes);
