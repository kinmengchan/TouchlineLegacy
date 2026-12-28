using System.Text.Json;
using Touchline.Domain;

static class MomentSweep
{
    static T[] Load<T>(string name) => JsonSerializer.Deserialize<T[]>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory,name+".json")),
        new JsonSerializerOptions { IncludeFields=true })!;

    public static void Run()
    {
        var countries=Load<Nation>("nations");
        var pool=Load<CareerMoment>("turningPoints").Concat(Load<CareerMoment>("careerArcs")).ToArray();
        int cases=0;
        foreach(var item in pool)
        for(int index=0;index<2;index++)
        foreach(bool success in new[]{false,true})
        {
            var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            w.Shortlist(countries.Single(n=>n.code=="ENG"));
            if(!w.Sign(countries,"ENG",w.offers[0])) throw new InvalidOperationException();
            w.played=8;
            if(AcademyWeek.IsArc(item.id))
            {
                w.crises=new CareerCrises {version=1,transfer="Departed",room="No. 9",press="Missed",home="mei",comeback="Return"};
                string start=AcademyWeek.ArcStart(item.id);
                if(item.id!=start)
                {
                    w.seasonsDone=1;
                    w.chapters.Add(new CareerChapter {season=1,id=start,kept=item.id.EndsWith(".kept")});
                }
            }
            switch(item.id)
            {
                case "oldbadge": w.formerClub=w.Team(w.Opponent); break;
                case "newboss": w.played=0; w.newManagerYear=w.Year; break;
                case "fracture": w.talks.Add(new TeamTalk {choice=1,deadline=8,reply="Missed",title="Review"}); break;
                case "grudge": w.seasonsDone=1; w.city.TeamConnection("malik",true); break;
                case "allies": w.seasonsDone=1; w.truceSeason=1; break;
                case "debut": w.played=0; break;
                case "legacy": w.played=0; w.generation=2; break;
                case "move": w.played=0; w.dealSeason=1; w.movedTo=w.Team(0); break;
                case "scout": case "rescue":
                    w.chapters.Add(new CareerChapter {season=1,id="debut",kept=item.id=="scout"}); break;
                case "drought": w.drought=3; break;
                case "partner": case "derby":
                    w.city.stories=new[]{new CityStory {person="adi",decisions=new[]{Connection.Meet,Connection.Challenge}}}; break;
                case "cap": w.national.caps=1; break;
                case "family": w.family=3; break;
                case "pressure": w.attention=4; break;
                case "project": w.played=20; break;
                case "runin": case "survival":
                    w.played=w.SeasonGames-2;
                    Array.Fill(w.points,20);
                    w.points[0]=item.id=="runin" ? 90 : 5; break;
                case "return": w.managedReturn=true; break;
                case "away": w.lastTrip=true; w.lastResult=1; break;
            }
            w.slot=w.played*21;
            var route=item.routes[index];
            void Check(bool ok)
            {
                if(!ok) throw new InvalidOperationException($"{item.id} / {index} / {success} at slot {w.slot}");
            }
            if(route.reconcile) w.continuity.Remember("supporters/"+w.national.country+"/Departed",-2);
            if(route.pressRepair>0) { w.media.limit=6; w.media.reputation=-1; }
            Check(w.Decide(new[]{item},w.slot,item.id,index));
            Check(w.credits==150-route.cost);
            int skill=route.stat switch { "finishing"=>2,"crossing"=>3,"film"=>11,"recovery" or "walk"=>1,"dinner"=>12,_=>-1 };
            for(int fixture=0;fixture<2 && w.HasPledge;fixture++)
            {
                while(!w.Matchday)
                {
                    int activity=success && skill>=0 && w.Available(skill) ? skill :
                        w.Available(0) ? 0 : w.Duty==skill ? 1 : w.Duty;
                    Check(w.Book(w.slot,activity));
                }
                var game=w.Kickoff(true);
                game.finished=true;
                game.goals[success ? 0 : 1]=1;
                if(success) { game.scored=1; game.completed=8; game.tackles=2; }
                Check(w.Complete(game));
                Check(!w.Complete(game));
            }
            Check(!w.HasPledge && w.LatestChapter.id==item.id && w.LatestChapter.kept==success);
            Check(w.trust==(success ? route.trust : -1));
            Check(w.LatestChapter.outcome.Contains(success ? route.kept : route.missed));
            if(route.reconcile) Check(w.SupporterMemory("Departed")== (success ? -1 : -2));
            if(route.pressRepair>0) Check(w.media.reputation==(success ? 0 : -1));
            if(route.morale>0) Check(w.room.morale==AcademyWeek.NeutralMood+
                (success ? route.morale+AcademyWeek.WinMood : -AcademyWeek.BrokenWord));
            cases++;
        }
        Console.WriteLine($"PASS: {pool.Length} turning points, {cases} controlled outcomes");
    }
}
