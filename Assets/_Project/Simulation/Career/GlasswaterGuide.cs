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

        public GlasswaterGuide(AcademyWeek w,AcademyCatalogue catalogue,CityPack city)
        {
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
            if(visits.Count>0) focus=Locate(visits[0].location);
            else if(outing!=null) focus=Locate(outing.place);
            else if(local!=null) focus=local.area;
            else if(w.Period==0 && w.Day!=6 && !w.Resting) focus=District.Ground;
            else if(w.Period==2 && w.Available(12)) focus=District.Cafe;
        }

        public bool Highlight(District area) =>
            (evening?.person!=null && Locate(evening.person.place)==area) ||
            (outing!=null && Locate(outing.place)==area) ||
            local?.area==area || visits.Exists(e=>Locate(e.location)==area);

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
