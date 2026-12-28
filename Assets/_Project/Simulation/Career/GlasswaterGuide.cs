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

        public GlasswaterGuide(AcademyWeek w,AcademyCatalogue catalogue,CityPack city)
        {
            focus=District.Home;
            if(w.Matchday) { focus=District.Stadium; return; }
            if(w.Choosing || w.Assessing || w.PassingShirt || w.skillBook.activeSlot>=0) return;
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
            else if(w.Period==0 && w.Day!=6 && !w.Resting) focus=District.Ground;
            else if(w.Period==2 && w.Available(12)) focus=District.Cafe;
        }

        public bool Highlight(District area) =>
            (evening?.person!=null && Locate(evening.person.place)==area) ||
            (outing!=null && Locate(outing.place)==area) ||
            visits.Exists(e=>Locate(e.location)==area);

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
}
