using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class CareerMoment
    {
        public string id,title,why,story;
        public int priority;
        public Commitment[] routes;
    }

    [Serializable]
    public sealed class Commitment
    {
        public string choice,stat,kept,missed;
        public bool settleShirt;
        public int target,cost,trust,chemistry,attention,credits,family,renewal,scout;
        public string Unit => target==1 ? Singular : stat=="passes" ? "completed passes" : Singular+"s";
        string Singular => stat switch {
            "passes"=>"completed pass", "goals"=>"goal", "wins"=>"win",
            "points"=>"league point", "tackles"=>"tackle", "film"=>"film review",
            "finishing"=>"finishing session", "crossing"=>"partner crossing session",
            "recovery"=>"active recovery session", "dinner"=>"family dinner",
            _=>throw new InvalidOperationException("Unknown career objective "+stat)
        };
        public string Reward
        {
            get
            {
                var parts=new List<string>();
                void Add(int amount,string name) { if(amount>0) parts.Add("+"+amount+" "+name); }
                Add(trust,"trust"); Add(chemistry,"chemistry"); Add(attention,"attention");
                Add(credits,"credits"); Add(family,"family bond"); Add(renewal,"weekly renewal bonus");
                if(settleShirt) parts.Add("End the shirt contest with Malik");
                if(scout>0) parts.Add("Scout recommendation for the next transfer window");
                return string.Join("   ·   ",parts);
            }
        }
    }

    [Serializable]
    public sealed class CareerChapter
    {
        public string id,title,choice,outcome,club;
        public int season,round;
        public bool kept;
    }

    public sealed partial class AcademyWeek
    {
        const int DeadlineGames=2, ScorelessRun=3;
        public List<CareerChapter> chapters=new();
        // Snapshot the terms so a catalogue update cannot move an accepted goalpost.
        public Commitment pledge;
        public string pledgeId,pledgeTitle;
        public int pledgeStart,progress,nextOffer,drought,scoutWindow,renewalWindow,renewalPremium;
        public bool HasPledge => !string.IsNullOrEmpty(pledgeId);
        public int GamesLeft => HasPledge ? pledgeStart+DeadlineGames-played : 0;
        public int ScoutPremium => ScoutBacked && division==0 ? 5 : 0;
        public bool ScoutBacked => scoutWindow==Season && scoutWindow>0;
        public int RenewalExtra => renewalWindow==Season ? renewalPremium : 0;
        public CareerChapter LatestChapter => chapters!=null && chapters.Count>0 ? chapters[chapters.Count-1] : null;

        public string formerClub,pledgeContext;
        public int newManagerYear,truceSeason;
        TeamTalk BrokenPromise => talks?.FindLast(t=>t.Resolved && !t.kept && t.deadline<=played && played-t.deadline<DeadlineGames);
        bool RacingMalik => city.Find("malik").teamRival &&
            Array.IndexOf(city.Find("malik").decisions,Connection.Resolve)<0;

        public string MomentContext(string id) => id switch {
            "oldbadge"=>(Away ? "Away at " : "Home against ")+formerClub,
            "newboss"=>"Preferred drill   /   "+Sessions[CoachDrill(Team(0),Year)].name,
            "fracture"=>"Broken promise   /   "+BrokenPromise?.title,
            "grudge"=>chapters.Exists(ch=>ch.id=="grudge") ? "Malik   /   Rematch" : "Malik   /   Rival",
            "allies"=>"Malik   /   Truce in season "+truceSeason,
            _=>""
        };

        bool Trigger(string id)
        {
            int rank=Array.IndexOf(Standings(),0);
            var recent=LatestChapter;
            bool follow=recent!=null && recent.season==Season && recent.id!="rescue" && recent.id!="scout";
            return id switch {
                "oldbadge"=>!string.IsNullOrEmpty(formerClub) && Team(Opponent)==formerClub,
                "newboss"=>newManagerYear==Year && Round<AssessmentGame,
                "fracture"=>Season==1 && BrokenPromise!=null,
                "grudge"=>Season>1 && RacingMalik,
                "allies"=>truceSeason>0 && Season>truceSeason && !RacingMalik &&
                    !chapters.Exists(ch=>ch.id=="allies" && ch.season>truceSeason),
                "debut"=>played==0 && generation==1,
                "legacy"=>played==0 && generation>1,
                "rescue"=>follow && !recent.kept,
                "scout"=>follow && recent.kept,
                "drought"=>drought>=ScorelessRun,
                "partner"=>city.Find("adi").Stage>0 || city.Find("adi").teamBond>0,
                "cap"=>national.caps>0,
                "derby"=>Array.Exists(city.stories,s=>(s.teamRival || Array.IndexOf(s.decisions,Connection.Challenge)>=0) &&
                    Array.IndexOf(s.decisions,Connection.Resolve)<0),
                "family"=>family>0 || childYear>0,
                "pressure"=>attention>=4,
                "move"=>dealSeason==Season && Round<=2 && !string.IsNullOrEmpty(movedTo) && movedTo==Team(0),
                "runin"=>Round*4>=SeasonGames*3 && rank<2,
                "survival"=>Round*4>=SeasonGames*3 && rank>=Teams-2,
                "return"=>managedReturn,
                "project"=>Round>=SeasonGames/3,
                "away"=>lastTrip && lastResult>0 && Round>0,
                _=>false
            };
        }

        public string movedTo;
        public CareerMoment Offer(CareerMoment[] pool)
        {
            if(!Signed || !Variable || HasPledge || Matchday || Resting || ReturnDue ||
                played<nextOffer || Round+DeadlineGames>SeasonGames || pool==null) return null;
            CareerMoment best=null;
            int ties=0;
            uint seed=unchecked((uint)offerSeed+(uint)played*2654435761u);
            foreach(var item in pool)
            {
                if((best!=null && item.priority<best.priority) ||
                    chapters!=null && chapters.Exists(c=>c.id==item.id && (c.season==Season || item.id=="cap")) ||
                    !Trigger(item.id)) continue;
                if(best==null || best.priority!=item.priority) ties=0;
                if(WorldDraw.Roll(ref seed,++ties)==0) best=item;
            }
            return best;
        }

        public bool Decide(CareerMoment[] pool,int expected,string id,int route)
        {
            if(slot!=expected || route< -1) return false;
            var offer=Offer(pool);
            if(offer==null || offer.id!=id || route>=offer.routes.Length) return false;
            if(route==-1) { nextOffer=played+1; return true; }
            var terms=offer.routes[route];
            if(credits<terms.cost) return false;
            if(terms.cost>0) PostCredits(-terms.cost,offer.title);
            pledgeContext=MomentContext(id);
            pledge=terms; pledgeId=id; pledgeTitle=offer.title;
            progress=0; pledgeStart=played;
            return true;
        }

        void TrackBooking(int id)
        {
            if(!HasPledge) return;
            string session=id switch { 1=>"recovery",2=>"finishing",3=>"crossing",11=>"film",12=>"dinner",_=>"" };
            if(pledge.stat==session) progress=Math.Min(pledge.target,progress+1);
        }

        void ResolvePledge(FullMatch game)
        {
            drought=game.scored>0 ? 0 : drought+1;
            if(!HasPledge) return;
            int pointsWon=game.goals[0]>game.goals[1] ? 3 : game.goals[0]==game.goals[1] ? 1 : 0;
            int gain=pledge.stat switch {
                "passes"=>game.completed,"goals"=>game.scored,"tackles"=>game.tackles,
                "wins"=>pointsWon==3 ? 1 : 0,"points"=>pointsWon,_=>0
            };
            progress+=gain;
            bool kept=progress>=pledge.target;
            if(!kept && GamesLeft>1) return;
            if(kept)
            {
                if(pledgeId=="grudge" && pledge.settleShirt)
                {
                    // End the shirt contest without rewriting any separate After Hours choices.
                    city.TeamConnection("malik",false);
                    city.Find("malik").teamRival=false;
                    truceSeason=Season;
                }
                if(pledgeId=="allies") city.TeamConnection("malik",false);
                trust+=pledge.trust; chemistry+=pledge.chemistry; attention+=pledge.attention;
                family+=pledge.family;
                if(pledge.credits>0) PostCredits(pledge.credits,pledgeTitle);
                if(pledge.scout>0) scoutWindow=Season+1;
                if(pledge.renewal>0)
                {
                    if(renewalWindow!=Season+1) renewalPremium=0;
                    renewalWindow=Season+1; renewalPremium+=pledge.renewal;
                }
            }
            else { trust--; BreakWord(); }
            chapters??=new List<CareerChapter>();
            chapters.Add(new CareerChapter {id=pledgeId,title=pledgeTitle,choice=pledge.choice,
                club=Team(0),season=Season,round=Round+1,kept=kept,
                outcome=(string.IsNullOrEmpty(pledgeContext) ? "" : pledgeContext+"\n")+
                    (kept ? pledge.kept+"   ·   "+pledge.Reward : pledge.missed+"   ·   −1 trust")});
            pledgeContext="";
            // Leave room for routine training, particularly in long divisions.
            nextOffer=played+Math.Max(2,SeasonGames/8);
            nextOffer=Math.Min(nextOffer,played+SeasonGames-Round);
            pledge=null; pledgeId=pledgeTitle=""; progress=0;
        }
    }
}
