using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public struct OpponentRecord
    {
        public string id,club;
        public int year,retirement,games,ours,theirs;
    }

    public sealed partial class AcademyWeek
    {
        public int worldVersion,firstSummer;
        public WorldRules worldPlayers;
        public string originalSquad;
        public List<OpponentRecord> encounters=new();
        [NonSerialized] WorldSquads cachedSquads;

        public void EnableWorld(WorldRules rules)
        {
            if(worldVersion!=0) return;
            if(rules==null || !rules.Valid) throw new ArgumentException("Invalid world tuning");
            worldPlayers=rules;
            firstSummer=Signed ? Year+1 : Year;
            if(Signed) originalSquad=Team(0);
            worldVersion=1;
        }

        bool UpgradeWorld()
        {
            if(worldVersion==0) { encounters=new(); return true; }
            if(worldVersion!=1 || worldPlayers==null || !worldPlayers.Valid || firstSummer<=0 || encounters==null) return false;
            var seen=new HashSet<string>();
            foreach(var record in encounters)
                if(string.IsNullOrEmpty(record.id) || !seen.Add(record.id) || string.IsNullOrEmpty(record.club) ||
                    record.games<1 || record.year>Year || record.year<startYear || record.retirement<=record.year ||
                    record.ours<0 || record.theirs<0) return false;
            return true;
        }

        public WorldSquads ActiveSquads => Signed ? SquadsFor(Year) : null;
        internal WorldSquads SquadsFor(int year)
        {
            if(worldVersion!=1) return null;
            if(cachedSquads==null || cachedSquads.year!=year || cachedSquads.country!=ClubCountry)
                cachedSquads=new WorldSquads(ClubCountry,roster,year,firstSummer,worldPlayers,continuity.Find(ClubCountry));
            return cachedSquads;
        }

        void RegisterSquads(FullMatch match,Nation[] nations)
        {
            var squads=ActiveSquads;
            if(squads==null) return;
            var visitors=squads;
            string rival=match.squad[11].team;
            if(CupToday?.continental==true)
            {
                var nation=nations==null ? null : Array.Find(nations,n=>rival.StartsWith(n.district+" ",StringComparison.Ordinal));
                visitors=nation==null ? null : new LeaguePyramid(nation,Year,0,this).squads;
            }
            match.usV1=ClubPlan.Generated(match.squad[0].team,squads.MatchPlan(Team(0)));
            match.themV1=ClubPlan.Generated(rival,visitors?.MatchPlan(rival)??CoachPlan.None);
            match.footballers=new string[32];
            if(!string.IsNullOrEmpty(originalSquad)) match.legacyFaces=new int[32];
            for(int side=0;side<2;side++)
            for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
            {
                int id=shirt<=11 ? side*11+shirt : 23+side*5+shirt-12;
                if(id==FullMatch.User+1) continue;
                if(side==1 && visitors==null) continue;
                var player=side==0 ? squads.Player(Team(0),shirt) : visitors.Player(rival,shirt);
                match.SetSquadProfile(id,player.id,player.overall,player.style,worldPlayers.styleBonus);
                if(match.legacyFaces!=null && player.intake<firstSummer)
                {
                    // Earlier saves used fixture slots for looks. Follow the incumbent, even on a move.
                    int oldSide=player.origin==originalSquad ? 0 : 1;
                    int oldShirt=LeagueHistory.Shirt(player.origin,player.intake);
                    match.legacyFaces[id-1]=oldShirt<=11 ? oldSide*11+oldShirt : 23+oldSide*5+oldShirt-12;
                }
            }
        }

        void InternationalSquads(FullMatch match,Nation[] nations)
        {
            if(nations==null || worldVersion!=1) return;
            for(int side=0;side<2;side++)
            {
                string country=match.squad[side*11].team;
                var nation=Array.Find(nations,n=>n.code==country);
                if(nation==null) continue;
                for(int shirt=1;shirt<=16;shirt++)
                {
                    int id=shirt<=11 ? side*11+shirt : 23+side*5+shirt-12;
                    string key="national/"+country+"/"+shirt;
                    uint draw=WorldDraw.Hash(key);
                    int level=NationalCareer.Required(nation.strength,false)+WorldDraw.Roll(ref draw,11);
                    match.SetSquadProfile(id,key,Math.Clamp(level,1,99),WorldDraw.Roll(ref draw,3),worldPlayers.styleBonus);
                }
            }
        }

        public OpponentRecord PreviousMeeting(string id) => encounters.Find(r=>r.id==id);

        void RememberOpponents(FullMatch match)
        {
            if(!Signed || match.footballers?.Length!=32 || worldVersion!=1) return;
            encounters.RemoveAll(r=>r.retirement<=Year);
            string club=Team(Opponent);
            for(int shirt=1;shirt<=11;shirt++)
            {
                var player=ActiveSquads.Player(club,shirt);
                if(match.footballers[10+shirt]!=player.id) continue;
                int index=encounters.FindIndex(r=>r.id==player.id);
                var memory=index<0 ? new OpponentRecord {id=player.id,retirement=player.intake+LeagueHistory.SquadSize}
                    : encounters[index];
                memory.games++;
                memory.club=club;
                memory.year=Year;
                memory.ours=match.goals[0];
                memory.theirs=match.goals[1];
                if(index<0) encounters.Add(memory);
                else encounters[index]=memory;
            }
        }

        public string RematchLine()
        {
            if(!Signed || International || ActiveSquads==null) return null;
            string club=Team(Opponent);
            string line=null;
            for(int shirt=1;shirt<=11;shirt++)
            {
                var player=ActiveSquads.Player(club,shirt);
                var r=PreviousMeeting(player.id);
                if(r.games==0) continue;
                string words=r.ours>r.theirs ? "You got us last time. I haven’t forgotten." :
                    r.ours<r.theirs ? "You’ll have to do better this time." : "Let’s settle it this time.";
                line=$"{player.name}   /   {r.year}   ·   {r.club} {r.theirs}–{r.ours} us\n“{words}”";
                if(r.club!=club) break;
            }
            return line;
        }
    }
}
