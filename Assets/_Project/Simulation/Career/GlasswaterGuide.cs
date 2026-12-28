using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum District { Home, Ground, Stadium, Market, Cafe, Pier, Station }

    // A view of one calendar slot. Browsing never advances the week or reserves an activity.
    public sealed class GlasswaterGuide
    {
        public readonly List<AcademyCatalogue.Story> visits=new();
        public readonly CityEvening evening;
        public readonly LifeEvent outing;
        public readonly ClubInvitation club;
        public readonly District focus;
        public readonly LocalEvent local;
        public readonly CityWeather weather;
        public readonly StreetEncounter encounter;

        public CityPerson At(District area)
        {
            if(evening?.person is CityPerson invited && Locate(invited.place)==area) return invited;
            return encounter?.area==area ? encounter.person : null;
        }

        public GlasswaterGuide(AcademyWeek w,AcademyCatalogue catalogue,CityPack city)
        {
            weather=StreetEncounter.Forecast(w);
            focus=District.Home;
            if(w.Matchday) { focus=District.Stadium; return; }
            if(w.Choosing || w.Assessing || w.PassingShirt || w.skillBook.activeSlot>=0) return;
            local=w.LocalNow;
            outing=w.LifeOffer(catalogue.lifeEvents);
            club=w.WeeklyInvite();
            if(w.Period==2) evening=new CityEvening(city,w.city,w);
            if(evening?.person!=null) { focus=Locate(evening.person.place); return; }
            if(evening?.Night!=w.city.declinedNight)
                foreach(var e in catalogue.events)
                {
                    if(!w.Eligible(e)) continue;
                    visits.Add(e);
                    if(evening!=null) break;
                }
            encounter=StreetEncounter.Find(w,city,this);
            if(visits.Count>0) focus=Locate(visits[0].location);
            else if(outing!=null) focus=Locate(outing.place);
            else if(local!=null) focus=local.area;
            else if(encounter!=null) focus=encounter.area;
            else if(w.Period==0 && w.Day!=6 && !w.Resting) focus=District.Ground;
            else if(w.Period==2 && w.Available(12)) focus=District.Cafe;
        }

        public bool Highlight(District area) =>
            (evening?.person!=null && Locate(evening.person.place)==area) ||
            (outing!=null && Locate(outing.place)==area) ||
            encounter?.area==area || local?.area==area || visits.Exists(e=>Locate(e.location)==area);

        public static District Locate(string place) => place.ToLowerInvariant() switch {
            "family home" or "school hall"=>District.Home,
            "kit room" or "practice pitch" or "training ground" or "locker room" or "club grounds"=>District.Ground,
            "north stand" or "radio booth" or "home dugout" or "away dugout" or "civic arena" or
                "archive" or "club archive" or "club cinema"=>District.Stadium,
            "cycle workshop" or "agent office"=>District.Market,
            "dawn bakery" or "family table" or "roof garden"=>District.Cafe,
            "station" or "coach station" or "east underpass"=>District.Station,
            "river bridge" or "lantern court" or "harbour pier" or "local music hall"=>District.Pier,
            _=>throw new System.ArgumentException("Unknown Glasswater venue: "+place)
        };
    }

    public enum CityWeather { Clear, Breeze, Showers, Mist }

    // Optional afternoon scenes. A preview never reserves a slot or advances a relationship.
    public sealed partial class StreetEncounter
    {
        public readonly District area;
        public readonly CityPerson person;
        public readonly string speaker,line,reply;
        public readonly int session;
        readonly int slot;

        StreetEncounter(AcademyWeek w,District area,CityPerson person,string host,string line,string reply,int session)
        {
            slot=w.slot;
            HasStory=person==null && !(area switch {
                District.Cafe=>w.neighbours.bea.finished, District.Pier=>w.neighbours.sol.finished,
                District.Market=>w.neighbours.kit.finished, _=>true
            });
            this.area=area;
            this.person=person;
            speaker=person?.name ?? host;
            this.line=line;
            this.reply=reply;
            this.session=session;
        }

        static uint Draw(AcademyWeek w,int day) =>
            unchecked((uint)w.offerSeed ^ (uint)w.Seed*2246822519u ^ (uint)day*2654435761u);

        public static CityWeather Forecast(AcademyWeek w)
        {
            uint state=Draw(w,w.slot/3);
            int outlook=WorldDraw.Roll(ref state,4);
            // Some days keep their morning weather, others change after lunch.
            if(w.Period>0 && WorldDraw.Roll(ref state,2)==1)
                outlook=(outlook+1+WorldDraw.Roll(ref state,3))%4;
            return (CityWeather)outlook;
        }

        internal static StreetEncounter Find(AcademyWeek w,CityPack pack,GlasswaterGuide guide)
        {
            if(!w.Signed || w.Period!=1 || w.ReturnDue || w.Resting || guide.local!=null) return null;
            uint state=Draw(w,w.slot/3)^0xa2e9b143u;
            var next=ReturnVisit(w,pack,guide,state);
            if(next!=null) return next;
            if(WorldDraw.Roll(ref state,3)==0) return null;
            bool Wet() => guide.weather==CityWeather.Showers || guide.weather==CityWeather.Mist;
            bool Free(District area) => !guide.Highlight(area) && (area!=District.Ground || guide.club==null);
            CityPerson visitor=null;
            int count=0;
            foreach(var p in pack.people)
            {
                if(p.freeDay!=w.Day || !Free(GlasswaterGuide.Locate(p.place))) continue;
                var story=w.city.Find(p.id);
                if(story.Stage==0 || w.slot/3+1-story.lastNight<pack.rules.quietDays) continue;
                if(WorldDraw.Roll(ref state,++count)==0) visitor=p;
            }
            if(visitor!=null)
            {
                var area=GlasswaterGuide.Locate(visitor.place);
                if(w.city.Find(visitor.id).Rivalry(pack.rules)>=pack.rules.rivalAt && w.Available(6))
                    return new StreetEncounter(w,area,visitor,null,
                        "Still favouring that same foot? Bet you can’t hit the far gate with the other one.",
                        "Take up the challenge",6);
                return new StreetEncounter(w,area,visitor,null,Wet() ?
                    "I know a covered route back. Walk with me? I could use the company." :
                    "I’ve got a bit of time before I head back. Want to take the long way round?",
                    "Walk together",1);
            }
            if(w.neighbours.bea.CanMeet(w.slot,pack.rules.quietDays) && Wet() && Free(District.Cafe) && w.Available(11))
                return new StreetEncounter(w,District.Cafe,null,"Bea",
                    "Everyone’s come inside. I found an old cup final on the little television. Can you spot when the winger starts his run?",
                    "Watch the replay",11);
            bool market=w.neighbours.kit.CanMeet(w.slot,pack.rules.quietDays) && Free(District.Market) && w.Available(11);
            // Both outdoor hosts can be around on a clear day. Neither owns all dry afternoons.
            if(w.neighbours.sol.CanMeet(w.slot,pack.rules.quietDays) && !Wet() && Free(District.Pier) &&
                (!market || WorldDraw.Roll(ref state,2)==0))
                return new StreetEncounter(w,District.Pier,null,"Sol",
                    "The ferry’s running late. Help me check the mooring ropes? We can walk the whole pier before it docks.",
                    "Walk the pier",1);
            if(market)
                return new StreetEncounter(w,District.Market,null,"Kit",
                    "I’m testing a camera. Watch the same cross from two angles and tell me which one shows the runner.",
                    "Compare the footage",11);
            return null;
        }

    }

    // Ambient scenes attached to calendar activities. They never roll a second major invitation.
    public sealed class LocalEvent
    {
        public readonly District area;
        public readonly int period,session;
        public readonly string title,host,line,returned,missed;
        LocalEvent(District area,int period,int session,string title,string host,string line,string returned,string missed)
        {
            this.area=area; this.period=period; this.session=session; this.title=title;
            this.host=host; this.line=line; this.returned=returned; this.missed=missed;
        }

        static readonly LocalEvent[] week={
            new(District.Cafe,2,12,"The long table","Bea","Bring a dish. I’m pushing the little tables together.",
                "Your family filled the room last time. I’ve found another chair.","We packed up early last time. Come share supper tonight."),
            new(District.Ground,0,3,"Before the whistle","Len","Your partner wants ten minutes on crosses before the whistle.",
                "I saw that last session. This time, look up before the cross.","We missed you at drills. Your partner’s ready now."),
            new(District.Pier,1,1,"Low tide","Sol","The tide’s out. Take an easy recovery walk by the boats.",
                "Another easy day for the legs? The lower path is open.","Missed the last walk? You can catch low tide today."),
            new(District.Ground,0,5,"The blind side","Len","I’ll hold up a shirt behind you. Call the colour before you turn.",
                "Back for another drill? See if you can spot the shirt behind you.","A fresh start today. Tell me what colour is behind you."),
            new(District.Cafe,2,12,"Match eve supper","Bea","The soup is ready. Bring the family before the shutters close.",
                "I remember your table. Tonight the soup’s already on.","You missed our last supper. We’ve got room tonight."),
            new(District.Cafe,2,12,"The late sitting","Bea","One last family sitting before I lock up.",
                "Same seats as last time? I kept the corner free.","The last sitting is still open. Bring everyone this time."),
            new(District.Pier,1,1,"The last ferry","Sol","Walk the rail with me before the ferry goes. Easy pace.",
                "You made time for recovery last time. Let’s try the upper deck.","We sailed without you last time. Fancy a walk today?")
        };
        public static LocalEvent OnDay(int day) => week[day];
    }

    [System.Serializable]
    public struct LocalHistory
    {
        public int version;
        // Signed, one-based slot for each host. Zero means no previous meeting window.
        public int bea,len,sol;
        public int Last(District area) => area switch {
            District.Cafe=>bea, District.Ground=>len, District.Pier=>sol, _=>0
        };
        public void Resolve(LocalEvent e,int slot,int session)
        {
            int result=session==e.session ? slot+1 : -(slot+1);
            switch(e.area)
            {
                case District.Cafe: bea=result; break;
                case District.Ground: len=result; break;
                case District.Pier: sol=result; break;
            }
        }
    }

    public sealed partial class AcademyWeek
    {
        public LocalHistory locals=new() {version=1};
        public LocalEvent LocalNow
        {
            get
            {
                var e=LocalEvent.OnDay(Day);
                return Signed && Period==e.period && !Matchday && !ReturnDue && !Resting &&
                    !PassingShirt && Available(e.session) ? e : null;
            }
        }
    }
}
