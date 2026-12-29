using System.Text.Json;
using Touchline.Domain;
using Touchline.Gameplay;

// Reserve a disjoint group of fixtures for checking tuning across fresh match sequences.
int firstFixtureSeed=args.Contains("--holdout") ? 910201 : 872101;

if(args.Contains("--defender-sweep"))
{
    foreach(var style in new[]{DefenderStyle.Press,DefenderStyle.Screen,DefenderStyle.Read})
    foreach(int pull in new[]{450,1000})
    {
        var g=FullMatch.DefenderDrill(firstFixtureSeed,style);
        if(!g.Choose(MatchAction.Carry,0,pull)) throw new InvalidOperationException();
        for(int i=0;i<30;i++)
        {
            g.Step();
            if(i==5 || i==17 || i==29)
                Console.WriteLine($"{style} {pull} tick {g.tick} marker {g.squad[14].x},{g.squad[14].y} slide {g.slideV1.result} owner {g.owner}");
        }
    }
    return;
}

if(args.Contains("--physical-sweep"))
{
    foreach(int rating in new[]{30,65,90})
    {
        var g=FullMatch.Start(firstFixtureSeed,Situation.Escape);
        g.tick=g.age=1;
        g.strength=rating; g.balance=65;
        g.SetStrength(g.squad[14].id,65);
        ref var a=ref g.squad[FullMatch.User];
        ref var b=ref g.squad[14];
        b.x=a.x+530; b.y=a.y;
        a.vy=b.vy=76; a.vx=40; b.vx=-40;
        if(!g.Choose(MatchAction.Carry,0,1000)) throw new InvalidOperationException();
        g.Step();
        Console.WriteLine($"Strength {rating}, lateral velocity after contact {a.vx} mm/tick");

        var pass=FullMatch.Start(firstFixtureSeed);
        pass.hold=0; pass.restart=Restart.None; pass.owner=-1; pass.team=0;
        pass.lastKicker=7; pass.receiver=FullMatch.User;
        pass.x=pass.originX=10000; pass.targetX=pass.squad[FullMatch.User].x=20000;
        pass.y=pass.originY=pass.targetY=pass.squad[FullMatch.User].y=0;
        pass.duration=30; pass.firstTouch=rating;
        for(int i=0;i<22;i++) if(i!=FullMatch.User) pass.squad[i].y=-20000;
        if(!pass.PrepareTouch(MatchAction.Carry,0,1000)) throw new InvalidOperationException();
        for(int i=0;i<=30 && pass.owner<0;i++) pass.Step();
        if(!pass.ControllingTouch) throw new InvalidOperationException();
        int start=pass.y;
        for(int i=0;i<12;i++) pass.Step();
        Console.WriteLine($"First touch {rating}, initial extra lead {pass.settleV1} mm, forward travel {pass.y-start} mm in 200 ms");
    }
    return;
}

if(args.Contains("--creation-sweep"))
{
    CreationSweep.Run(firstFixtureSeed);
    return;
}

if(args.Contains("--contact-sweep"))
{
    ContactSweep.Run(firstFixtureSeed);
    return;
}

if(args.Contains("--chase-sweep"))
{
    ChaseSweep.Run(firstFixtureSeed);
    return;
}

if(args.Contains("--decoy"))
{
    foreach(int half in new[]{1,2})
    {
        var g=FullMatch.Start(872101);
        g.period=half; g.hold=0; g.restart=Restart.None;
        g.team=0; g.owner=7; g.tick=5; g.age=0;
        int d=g.Direction(0);
        void Place(int i,int x,int y) { g.squad[i].x=x*d; g.squad[i].y=y*d; }
        for(int i=0;i<22;i++) Place(i,0,i<11 ? 0 : 46000);
        Place(2,-29000,42000);
        Place(7,2734,21000); g.x=2734*d; g.y=21000*d;
        Place(6,2336,27817); Place(8,10298,40560);
        Place(13,4674,31083); Place(14,-5500,21000); Place(15,-5500,21000);
        g.steerX=1000*d;
        for(int i=0;i<120;i++) g.Step();
        Check(g.flankV1.decoys==1 && g.flankV1.lastOutlet==9,"One lane opened to the striker");
        Console.WriteLine($"Half {half} decoys {g.flankV1.decoys}, outlet {g.flankV1.lastOutlet}");
    }
    return;
}

if(args.Contains("--slide-sweep"))
{
    foreach(int skill in new[]{25,65,95})
    {
        int wins=0;
        for(int input=6;input<36;input++)
        {
            var g=FullMatch.ChopDrill(872101);
            g.dribbling=g.agility=g.balance=skill;
            g.SetDuelProfile(15,65,65,65);
            Check(g.Choose(MatchAction.Carry,0,1000),"Start run");
            for(int i=0;i<65 && !g.pending;i++)
            {
                if(i==input) g.steerX=1000;
                g.Step();
            }
            if(g.slideV1.result==SlideResult.Chopped && g.owner==FullMatch.User) wins++;
        }
        Console.WriteLine($"Chop timing at {skill}: {wins}/30");
    }
    int slides=0,beaten=0,clean=0,carries=0;
    for(int seed=firstFixtureSeed;seed<firstFixtureSeed+20;seed++)
    {
        var g=FullMatch.Start(seed,awayFixture:seed%2==0);
        while(!g.finished && g.tick<410000)
        {
            if(g.interval) g.NextHalf();
            if(g.pending)
            {
                bool run=!g.defending && !g.inAir && g.restart==Restart.None &&
                    g.lastMove!=MatchAction.Carry && g.y*g.Direction(0)<43000;
                if(run) carries++;
                Check(g.Choose(g.defending ? MatchAction.Contain : run ? MatchAction.Carry :
                    g.restart==Restart.Penalty ? MatchAction.Shoot : MatchAction.Pass,0,1000),"Duel decision");
            }
            g.steerX=g.Sliding && g.tick-g.slideV1.start>=16 ? -g.Direction(0)*1000 : 0;
            bool before=g.Sliding;
            g.Step();
            if(!before && g.Sliding) slides++;
            if(before && !g.Sliding)
            {
                if(g.slideV1.result==SlideResult.Chopped) beaten++;
                if(g.slideV1.result==SlideResult.Ball) clean++;
            }
        }
        Check(g.finished,"Duel fixture completed");
    }
    Console.WriteLine($"20 matches, carries {carries}, AI slides {slides}, chopped {beaten}, clean {clean}");
    Check(slides>0,"Live slides present");
    return;
}

if(args.Contains("--movement-sweep"))
{
    int decoys=0,cover=0,support=0,reads=0;
    bool flank=args.Contains("--flank");
    int offers=0, seen=0, selected=0, reached=0, eligible=0;
    for(int seed=firstFixtureSeed;seed<firstFixtureSeed+20;seed++)
    {
        var g=FullMatch.Start(seed,awayFixture:seed%2==0);
        while(!g.finished && g.tick<410000)
        {
            if(g.interval) g.NextHalf();
            if(g.pending) Check(g.Choose(g.defending ? MatchAction.Contain :
                g.restart==Restart.Penalty ? MatchAction.Shoot : MatchAction.Pass),"Movement decision");
            // Alternate short forward and lateral runs with leaving positioning to the coach.
            bool run=g.team==0 && g.owner>0 && g.owner!=FullMatch.User && g.age<54;
            g.steerY=run && g.owner%2==0 ? g.Direction(0)*1000 : 0;
            g.steerX=run && g.owner%2!=0 ? g.Direction(0)*800 : 0;
            if(flank && g.owner>0 && g.owner!=FullMatch.User)
            {
                int d=g.Direction(0);
                g.steerX=g.team==1 ? 0 : (g.Minute%4<2 ? -850 : 850)*d;
                g.steerY=g.team==1 ? -950*d : 300*d;
            }
            g.Step();
        }
        var f=g.flankV1;
        decoys+=f.decoys; cover+=f.recoveries; support+=f.overlaps; reads+=f.anticipations;
        var r=g.movementV1;
        Check(g.finished && r.process<=85*r.offers,"Movement evidence at full time");
        if(r.offers>=3) eligible++;
        var links=r.links ?? Array.Empty<RunLink>();
        Check(links.Sum(l=>l.available)==r.offers && links.Sum(l=>l.reached)==r.reached,"Movement totals");
        foreach(var l in links)
        {
            Check(l.available>=l.recognised && l.recognised>=l.selected && l.selected>=l.reached,"Run stages");
            offers+=l.available; seen+=l.recognised; selected+=l.selected; reached+=l.reached;
        }
        Console.WriteLine($"{seed} offers={r.offers} received={r.reached}");
    }
    Check(offers>selected && reached>0 && eligible>0,"Unplayed runs and completed passes");
    Console.WriteLine($"Decoys {decoys}, recoveries {cover}, support {support}, reads {reads}");
    Console.WriteLine($"Runs {offers}, recognised {seen}, selected {selected}, reached {reached}, eligible fixtures {eligible}");
    return;
}

if(args.Contains("--winger-sweep"))
{
    bool attackingRun=args.Contains("--attack");
    var feeds=new Dictionary<string,int>();
    int squares=0,recycled=0;
    int aerialShots=0,groundShots=0,setShots=0,wideHeaders=0;
    int prompts=0,receipts=0,duels=0,crosses=0,finishes=0;
    Console.WriteLine("seed onBall defend tight open chances touches passes shots goals");
    for(int seed=firstFixtureSeed;seed<firstFixtureSeed+20;seed++)
    {
        var g=FullMatch.Start(seed,awayFixture:seed%2==0);
        g.FinishRead+=(lanes,room,depth,height,choice)=>{
            if(choice==MatchAction.Pass) squares++;
            if(choice==MatchAction.Cutback) recycled++;
            if(args.Contains("--trace-finishes"))
                Console.Error.WriteLine($"{seed} tick={g.tick} lanes={lanes} room={room} depth={depth} height={height} x={g.x} choice={choice}");
        };
        int onBall=0,defend=0,tight=0,open=0,chances=0,touches=0;
        while(!g.finished && g.tick<410000)
        {
            if(g.interval) g.NextHalf();
            if(g.pending)
            {
                if(g.defending) defend++;
                else
                {
                    onBall++;
                    int gap=g.GapTo(g.Nearest(1,g.Ball));
                    if(gap<3000) tight++;
                    if(gap>=6000) open++;
                    if(g.y*g.Direction(0)>35000) chances++;
                }
                var move=g.defending ? MatchAction.Contain :
                    g.restart==Restart.Penalty ? MatchAction.Shoot : MatchAction.Pass;
                if(attackingRun && !g.defending && g.restart==Restart.None && g.y*g.Direction(0)>33000)
                {
                    if(Math.Abs(g.x)>14000) { move=MatchAction.Loft; crosses++; }
                    else
                    {
                        string feed=(g.age>0 ? "Carry" : g.lastMove.ToString())+(g.lastKicker>=11 ? " turnover" : "");
                        feeds[feed]=feeds.GetValueOrDefault(feed)+1;
                        move=MatchAction.Shoot; finishes++;
                    }
                }
                Check(g.Choose(move),"Winger choice");
            }
            int prior=g.owner;
            var phase=g.restart;
            g.Step();
            if(prior>=0 && g.shot && g.owner<0)
            {
                if(phase!=Restart.None) setShots++;
                else if(g.lastMove==MatchAction.Head)
                {
                    aerialShots++;
                    if(Math.Abs(g.originX)>6000) wideHeaders++;
                }
                else groundShots++;
            }
            if(prior!=FullMatch.User && g.owner==FullMatch.User) touches++;
        }
        Check(g.finished && onBall>0 && defend>0,"Winger full time and both phases");
        prompts+=onBall; receipts+=touches; duels+=defend;
        Console.WriteLine($"{seed} {onBall} {defend} {tight} {open} {chances} {touches} {g.passes.Sum()} {g.shots.Sum()} {g.goals.Sum()}");
    }
    Check(prompts*4<receipts*3 && prompts*4>receipts,"Quiet touches and player choices both present");
    Check(duels<20*60,"Excess defensive interruptions");
    Console.Error.WriteLine($"AI combinations: {squares} square passes, {recycled} cutbacks");
    Console.Error.WriteLine($"AI shots: {aerialShots} headers ({wideHeaders} wide), {groundShots} feet, {setShots} restarts");
    if(attackingRun) Console.Error.WriteLine(string.Join(", ",feeds));
    if(attackingRun) Check(squares>0 && aerialShots>0 && groundShots>0,"AI finishing variety");
    if(attackingRun) Check(aerialShots<20*12,"Excess automatic headers");
    if(attackingRun) Check(crosses>0 && finishes>=10,"Wide supply and inside shooting opportunities");
    if(attackingRun)
        Console.Error.WriteLine($"Open play across 20 fixtures: {crosses} crosses, {finishes} shots");
    return;
}

if(args.Contains("--defence-sweep"))
{
    int wins=0,repeats=0,attempts=0;
    int held=0,parried=0,spills=0,regains=0,cleared=0;
    int low=0,loft=0,backs=0,overlaps=0,other=0,found=0;
    Console.WriteLine("seed tackles winger instant shots goals passes cards losses flightTurnovers restarts closeTicks headers pens");
    for(int seed=firstFixtureSeed;seed<firstFixtureSeed+20;seed++)
    {
        var fixture=FullMatch.Start(seed,awayFixture:seed%2==0);
        fixture.delegated=true;
        int tackles=0,instant=0,last=-1000,intercepts=0,stops=0,near=0,headers=0,pens=0;
        while(!fixture.finished && fixture.tick<410000)
        {
            if(fixture.interval) fixture.NextHalf();
            int old=fixture.owner,side=fixture.team;
            if(old>=0 && fixture.age>27 && fixture.GapTo(fixture.Nearest(1-side,fixture.Ball))<=720) near++;
            var prior=fixture.restart;
            bool saveRace=fixture.loose && !fixture.touchRace && !fixture.poked && fixture.reboundShooter>=0;
            fixture.Step();
            if(fixture.LiveBlock && fixture.blockTick==fixture.tick) spills++;
            if(saveRace && fixture.owner>=0 && fixture.restart==Restart.None)
            {
                if(fixture.team==side) regains++; else cleared++;
            }
            if(old>=0 && prior==Restart.None && fixture.owner<0 && fixture.flight==0 &&
                fixture.originY*fixture.Direction(side)>33700 && Math.Abs(fixture.originX)>16200)
            {
                switch(fixture.lastMove)
                {
                    case MatchAction.Low: low++; break;
                    case MatchAction.Loft: loft++; break;
                    case MatchAction.Cutback: backs++; break;
                    default:
                        int slot=fixture.receiver%11;
                        if((old%11==6 && slot==1 || old%11==10 && slot==2) &&
                            (fixture.targetY-fixture.originY)*fixture.Direction(side)>0 &&
                            Math.Abs(fixture.targetX)>Math.Abs(fixture.originX)) overlaps++;
                        else other++;
                        break;
                }
            }
            if(old<0 && fixture.owner>=0 && fixture.restart==Restart.None && fixture.team==side &&
                fixture.lastMove==MatchAction.Cutback && fixture.originY*fixture.Direction(side)>33700 &&
                Math.Abs(fixture.originX)>16200 && prior==Restart.None && fixture.launchRestart==Restart.None)
                found++;
            if(old>=0 && fixture.shot)
            {
                if(fixture.lastMove==MatchAction.Head) headers++;
                if(prior==Restart.Penalty) pens++;
            }
            if(fixture.restart!=Restart.None && prior==Restart.None) stops++;
            if(old<0 && fixture.owner>=0 && fixture.restart==Restart.None && fixture.team!=side) intercepts++;
            if(old<0 || fixture.owner<0 || fixture.owner/11==old/11 || fixture.news!="Tackle") continue;
            tackles++;
            if(fixture.tick-last<=FullMatch.Hz*2) instant++;
            last=fixture.tick;
        }
        if(!fixture.finished) throw new InvalidOperationException($"Stalled fixture {seed}");
        held+=fixture.catches; parried+=fixture.parries;
        wins+=tackles;
        repeats+=instant;
        attempts+=fixture.shots.Sum();
        Check(fixture.tackles<8,$"Winger tackle regression {seed}");
        Console.WriteLine($"{seed} {tackles} {fixture.tackles} {instant} {fixture.shots.Sum()} {fixture.goals.Sum()} {fixture.passes.Sum()} {fixture.cards.Sum()} {fixture.losses} {intercepts} {stops} {near} {headers} {pens}");
    }
    // Broad sample checks only. Individual fixtures can be outliers.
    Console.Error.WriteLine($"Wide open play: {low} low, {loft} loft, {backs} cutbacks ({found} retained), {overlaps} overlaps, {other} other");
    Console.Error.WriteLine($"Held {held}, parried {parried}, deflected {spills}, rebound to attack {regains}, defence {cleared}");
    Check(held>0 && parried>0 && spills>0 && regains>0 && cleared>0,"Live saves and rebound outcomes");
    Check(low>0 && loft>0 && backs>0 && found>0 && overlaps>0 && other>0,"Wide attack options");
    Check(backs>=100 && found*10>backs*3 && found*10<backs*9,"Cutbacks need open and contested outcomes");
    Check(attempts<=35*20,"Box coverage shot volume");
    Check(wins>=10*20 && wins<=40*20 && repeats<20,"Challenge frequency or immediate turnover regression");
    Check(attempts>=12*20 && attempts<=45*20,"Shot volume regression");
    return;
}

if(args.Contains("--moments"))
{
    MomentSweep.Run();
    return;
}

// Play through real calendar slots. Fixture scores are controlled to exercise different openings.
if(args.Contains("--city-sweep"))
{
    var options=new JsonSerializerOptions {IncludeFields=true};
    var residents=JsonSerializer.Deserialize<CityPack>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"AfterHours.json")),options)!;
    var nations=JsonSerializer.Deserialize<Nation[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"nations.json")),options)!;
    for(int citySeed=872101;citySeed<=872120;citySeed++)
    foreach(var route in residents.people.Where(x=>x.romance))
    {
        var career=new AcademyWeek {offerSeed=citySeed,ratings=Enumerable.Repeat(83,24).ToArray()};
        career.Shortlist(nations.Single(n=>n.code=="MAS"));
        if(!career.Sign(nations,"MAS",career.offers[0])) throw new InvalidOperationException();
        int evenings=0,invited=0;
        while(career.Season<=6)
        {
            if(career.Matchday)
            {
                var match=career.Kickoff(true);
                match.finished=true;
                bool win=match.knockout || career.played%3!=2;
                match.goals[win ? 0 : 1]=1;
                if(win && career.played%4==0) match.scored=1;
                if(!career.Complete(match)) throw new InvalidOperationException("Rejected fixture");
                continue;
            }
            if(career.Period==2)
            {
                var e=new CityEvening(residents,career.city,career);
                if(e.person!=null)
                {
                    var action=e.beat switch {
                        CityBeat.Invite when e.person.id==route.id=>Connection.Date,
                        CityBeat.Invite or CityBeat.Callback or CityBeat.Outing=>Connection.Friends,
                        CityBeat.Couple=>Connection.Couple,
                        CityBeat.Proposal=>Connection.Marry,
                        _=>Connection.Cooperate
                    };
                    if(action==Connection.Date) invited=career.Age;
                    if(!career.Attend(residents,career.slot,e.person.id,e.revision,action))
                        throw new InvalidOperationException("Rejected event "+e.beat);
                    evenings++;
                    continue;
                }
            }
            if(career.slot==1) career.journal.Add("shirt0");
            int id=career.Resting ? 0 : career.Day==4 && career.Period==1 && career.Available(2) ? 2 :
                career.Period==0 && career.Available(career.Duty) ? career.Duty : 1;
            if(!career.Book(career.slot,id)) throw new InvalidOperationException("Blocked activity");
        }
        var arc=career.city.Find(route.id);
        Console.WriteLine($"{citySeed} {route.id} · {evenings} scenes, {career.city.stories.Length} residents, first date age {invited}, {arc.Relationship(residents.rules)}");
        if(invited<18 || !arc.Married || career.city.stories.Length!=18 || career.city.stories.Count(s=>s.Together)!=1)
            throw new InvalidOperationException("Unreachable or overlapping relationship "+route.id);
    }
    return;
}

// Controlled performances isolate calendar effects from differences in match AI.
if(args.Contains("--squad-sweep"))
{
    T Data<T>(string name) => JsonSerializer.Deserialize<T>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory,name+".json")),new JsonSerializerOptions { IncludeFields=true })!;
    var countries=Data<Nation[]>("nations");
    var rules=Data<WorldRules>("worldPlayers");
    void Play(FullMatch g)
    {
        for(int n=0;n<FullMatch.Half*3 && !g.finished;n++)
        {
            if(g.interval) g.NextHalf();
            g.Step();
        }
        Check(g.finished && g.footballers[19]!=null,"Generated fixture completes");
    }
    foreach(string code in new[]{"MAS","ENG","FRA","USA","SGP"})
    {
        var seasonTeam=new AcademyWeek {offerSeed=firstFixtureSeed,ratings=Enumerable.Repeat(70,24).ToArray()};
        seasonTeam.EnableWorld(rules);
        seasonTeam.Shortlist(countries.Single(n=>n.code==code));
        Check(seasonTeam.Sign(countries,code,seasonTeam.offers[0]),"Sign");
        int goals=0,shots=0,catches=0,parries=0,passes=0;
        var opponents=new HashSet<(string,bool)>();
        for(int i=0;i<seasonTeam.SeasonGames;i++)
        {
            seasonTeam.played=i; seasonTeam.slot=i*21+16;
            var g=seasonTeam.Kickoff(true,countries);
            Check(opponents.Add((g.squad[11].team,g.awayFixture)),"Duplicate home or away opponent");
            Play(g);
            goals+=g.goals.Sum(); shots+=g.shots.Sum(); catches+=g.catches; parries+=g.parries;
            passes+=g.passes.Sum();
        }
        Console.WriteLine($"{code} {opponents.Count} games {goals} goals {shots} shots {catches} catches {parries} parries {passes} passes");
    }
    foreach(string code in new[]{"MAS","JPN","ENG","USA"})
    {
        var seasonTeam=new AcademyWeek {ratings=Enumerable.Repeat(70,24).ToArray()};
        seasonTeam.EnableWorld(rules);
        Check(seasonTeam.Register(countries,code),"Register");
        seasonTeam.national.draw=new[]{code,"FRA"}; seasonTeam.national.selected=true; seasonTeam.slot=seasonTeam.national.nextSlot;
        var g=seasonTeam.Kickoff(true,countries);
        Play(g);
        Check(seasonTeam.Complete(g,countries) && seasonTeam.national.caps==1 && seasonTeam.campaign.games==0,"Independent cap");
        Console.WriteLine($"Final {code} {g.goals[0]}-{g.goals[1]} FRA, cap {seasonTeam.national.caps}");
    }
    return;
}

if(args.Contains("--season-sweep"))
{
    var world=JsonSerializer.Deserialize<Nation[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"nations.json")),
        new JsonSerializerOptions { IncludeFields=true })!;
    foreach(string code in new[]{"SGP","MAS","FRA","ENG","USA"})
    foreach(bool intensive in new[]{false,true})
    {
        var career=new AcademyWeek {offerSeed=872101,ratings=Enumerable.Repeat(60,24).ToArray()};
        career.Shortlist(world.Single(n=>n.code==code));
        if(!career.Sign(world,code,career.offers[0])) throw new InvalidOperationException(code);
        int limited=0, returns=0,minutes=0;
        while(career.Season<=3)
        {
            if(career.slot>21*180) throw new InvalidOperationException("Calendar stalled");
            if(!career.Matchday)
            {
                int id=career.Resting ? 0 : intensive && career.Period==1 && career.Available(8) ? 8 :
                    career.Period==0 && career.Available(career.Duty) ? career.Duty : intensive && career.Available(11) ? 11 : 1;
                if(career.ReturnDue) returns++;
                if(!career.Book(career.slot,id)) throw new InvalidOperationException($"Blocked {code} {career.slot} {id}");
                continue;
            }
            var game=career.Kickoff(true);
            game.finished=true;
            game.goals[0]=1;
            if(!game.knockout) game.scored=1;
            if(game.minuteLimit<90) { limited++; game.offMinute=game.minuteLimit; }
            minutes+=game.minuteLimit;
            if(!career.Complete(game,world)) throw new InvalidOperationException("Fixture rejected");
        }
        // All controlled league results are wins with a rating of 6.9. Caps are 6.0 wins.
        int earned=career.xp+Enumerable.Range(0,career.Level-1).Sum(i=>Math.Min(200,100+10*i));
        if(earned!=100+3*560+25*career.national.caps || career.statPoints!=career.Level-1)
            throw new InvalidOperationException($"Unexpected progression for {code} {earned} XP");
        int finishing=(career.ratings[4]-60)*20+career.practice[4];
        if(finishing!=84 || returns!=1 || career.honours.Count!=3 || career.Age!=19)
            throw new InvalidOperationException($"Unexpected season totals for {code} {finishing} {returns}");
        Console.WriteLine($"{code} {(intensive ? "intensive" : "recovery")} games {career.played} caps {career.national.caps} minutes {minutes} limited {limited} finishing {finishing/2} points acceleration {career.ratings[9]}");
    }
    return;
}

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
if(args.Contains("--attribute-sweep"))
{
    // Change a single column of SquadRecords at a time, leaving all other inputs fixed.
    int Probe(int column,int rating)
    {
        var stats=Enumerable.Repeat(65,24).ToArray();
        stats[column]=rating;
        var g=FullMatch.Start(872101,column==22 ? Situation.GoalKick :
            column==20 || column==21 ? Situation.Penalty : Situation.Finish);
        g.SetProfile(column<20 ? FullMatch.User+1 : column==22 ? 1 : 12,stats);
        ref var user=ref g.squad[FullMatch.User];
        switch(column)
        {
            case 0: case 5:
                Check(g.Choose(column==0 ? MatchAction.Cushion : MatchAction.Carry,0,1000),"touch");
                g.tick+=6;
                return g.TouchPoint.Y-user.y;
            case 1: return g.DeliveryError(MatchAction.Pass,10000,false);
            case 2: return g.DeliveryError(MatchAction.Through,25000,false);
            case 3: return g.DeliveryError(MatchAction.Loft,22000,false);
            case 4: case 8: case 12: case 18:
                if(column==8) g.ballFoot=Boot.Right;
                if(column==12) user.vx=95;
                if(column==18) { g.squad[14].x=g.x+700; g.squad[14].y=g.y; }
                return g.PlacementSpread(800,900,75,ShotMethod.Normal);
            case 6: return g.TackleReach;
            case 7:
                g.inAir=true;
                Check(g.Choose(MatchAction.Head,450,0),"header");
                return Math.Abs(g.targetX-1800);
            case 9:
                Check(g.Choose(MatchAction.Carry,0,1000),"accelerate");
                g.Step(); return user.vy;
            case 10: return g.SprintSpeed;
            case 11: return g.TechniqueSkill;
            case 13:
                g.squad[14].x=g.x-400; g.squad[14].y=g.y;
                Check(g.Choose(MatchAction.Shield),"shield");
                int start=g.x;
                g.Step(); return user.x-start;
            case 14: g.tired[FullMatch.User]=6000000; return g.SprintSpeed;
            case 15: return g.InterceptionReach;
            case 16: return g.ContainReach;
            case 17: return g.DeliveryError(MatchAction.Pass,15000,true);
            case 19: g.Call(); return g.callUntil;
            case 20: case 21:
                Check(g.Choose(MatchAction.Shoot,column==20 ? 0 : 800,0,95),"keeper");
                if(column==20) { g.targetX=0; g.rise=700; g.duration=27; }
                for(int i=0;i<(column==21 ? 13 : 50) && g.shot;i++) g.Step();
                return column==21 ? g.squad[11].x : g.catches;
            case 22:
                for(int i=0;i<120 && g.owner>=0;i++) g.Step();
                return g.deliverySpread;
            case 23:
                Check(g.Choose(MatchAction.Carry,0,500),"keeper stance");
                g.Step(); return g.squad[11].x;
            default: throw new ArgumentOutOfRangeException(nameof(column));
        }
    }
    for(int column=0;column<24;column++)
    {
        int low=Probe(column,35),high=Probe(column,90);
        Console.WriteLine($"column {column}: {low} -> {high}");
        Check(low!=high,$"no change in column {column}");
    }
    return;
}

if (args.Contains("--placement-sweep"))
{
    var rebound=FullMatch.Start(872101,Situation.Rebound);
    for(int i=0;i<160 && !rebound.pending;i++) rebound.Step();
    Check(rebound.Choose(MatchAction.Shoot,850,1000),"rebound contact");
    Console.WriteLine($"Rebound {rebound.strikeFoot} {rebound.originX},{rebound.originY} spread {rebound.shotSpread} aim {rebound.targetX},{rebound.rise}");
    foreach(var scenario in new[]{Situation.Finish,Situation.Penalty})
    foreach(int rating in new[]{35,55,75,90})
    foreach(var (side,level) in new[]{(800,900),(850,1000)})
    {
        int scored=0,missed=0,saves=0;
        for(int seed=872101;seed<872301;seed++)
        {
            var g=FullMatch.Start(seed,scenario);
            for(int i=0;i<22;i++) if(i!=FullMatch.User && i!=11) g.cards[i]=2;
            if(scenario==Situation.Finish)
            {
                g.x=g.squad[FullMatch.User].x=0;
                g.y=g.squad[FullMatch.User].y=40111;
            }
            g.finishing=rating;
            Check(g.Choose(MatchAction.Shoot,side,level,75),"strike");
            for(int tick=0;tick<120 && g.shot;tick++) g.Step();
            scored+=g.goals[0];
            saves+=g.catches+g.parries;
            if(g.keeperOutcome==KeeperOutcome.Wide) missed++;
        }
        Console.WriteLine($"{scenario} skill {rating} aim {side},{level}: {scored} goals {saves} saves {missed} misses");
        Check(scored+missed+saves==200,"all attempts resolved");
    }
    return;
}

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
