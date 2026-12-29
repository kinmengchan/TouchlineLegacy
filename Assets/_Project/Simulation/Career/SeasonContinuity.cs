using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class LeagueHistory
    {
        [Serializable]
        public struct Dismissal { public string club; public int year; }
        public List<Dismissal> dismissals=new();
        public int ManagerSince(string club,int year)
        {
            int start=CoachSince(club,year);
            if(dismissals!=null)
                foreach(var change in dismissals)
                    if(change.club==club && change.year<=year && change.year>start) start=change.year;
            return start;
        }
        public string qualifier;
        public LeagueHistory Copy() => new LeagueHistory {country=country,qualifier=qualifier,nextYear=nextYear,
            dismissals=dismissals==null ? new() : new(dismissals),
            clubs=(string[])clubs.Clone(),budgets=(int[])budgets.Clone(),champions=new List<string>(champions)};
        public string country;
        public int nextYear;
        public string[] clubs;
        public int[] budgets;
        public List<string> champions=new();

        // One academy promotion per summer. The cohort year identifies the person,
        // even when the same shirt is handed to a different player.
        public const int SquadSize=16;
        public static string Member(string club,int year,int shirt) => club+" / "+Intake(club,year,shirt);
        public static int Shirt(string club,int intake) =>
            1+(intake+(int)(WorldDraw.Hash(club)%SquadSize)+SquadSize-1)%SquadSize;
        public static int Intake(string club,int year,int shirt)
        {
            if(shirt<1 || shirt>SquadSize) throw new ArgumentOutOfRangeException(nameof(shirt));
            int phase=(int)(WorldDraw.Hash(club)%SquadSize);
            return year-(year+phase+SquadSize-shirt)%SquadSize;
        }
        public static int CoachSince(string club,int year) =>
            year-(year+(int)(WorldDraw.Hash(club)%CoachTerm))%CoachTerm;
        const int CoachTerm=4;
        public const int OpeningBudget=100;
        public int Budget(string club)
        {
            int index=Array.IndexOf(clubs,club);
            return index<0 ? OpeningBudget : budgets[index];
        }
    }

    [Serializable]
    public sealed class SeasonContinuity
    {
        public int version=1,checkpoint;
        public List<LeagueHistory> leagues=new();
        public List<ClubAccount> accounts=new();
        public List<string> digest=new();
        public List<string> formerPartners=new();
        public List<int> timing=new();

        public LeagueHistory Find(string code) => leagues.Find(h=>h.country==code);
        internal SeasonContinuity CopyMemories()
        {
            var copy=(SeasonContinuity)MemberwiseClone();
            copy.formerPartners=new(formerPartners);
            copy.timing=new(timing);
            return copy;
        }

        public void Remember(string partner,int value)
        {
            int index=formerPartners.IndexOf(partner);
            if(index<0) { formerPartners.Add(partner); timing.Add(value); }
            else timing[index]=value;
        }
        public int Recall(string partner)
        {
            int index=formerPartners.IndexOf(partner);
            return index<0 ? 0 : timing[index];
        }
    }

    public sealed partial class AcademyWeek
    {
        public SeasonContinuity continuity=new();
        public bool PassingShirt => continuity.checkpoint!=0;
        public string PartnerAt(string club,int year) =>
            ClubCountry+"/"+LeagueHistory.Member(club,year,9);

        // Save the post-promotion order before moving the controlled club to slot zero.
        void RecordLeague(LeaguePyramid final,int year)
        {
            string code=ClubCountry;
            var history=continuity.Find(code);
            if(history==null)
            {
                history=new LeagueHistory {country=code};
                continuity.leagues.Add(history);
            }
            if(history.nextYear>year) return;
            history.dismissals??=new();
            history.dismissals.RemoveAll(d=>d.year<year-LeagueHistory.SquadSize);
            if(marketVersion==1)
            {
                for(int tier=0;tier<final.completed.Length;tier++)
                {
                    string bottom=final.table[Offset(tier+1)-1].name;
                    if(LeagueHistory.CoachSince(bottom,year+1)==year+1) continue;
                    history.dismissals.Add(new LeagueHistory.Dismissal {club=bottom,year=year+1});
                }
            }
            var budgets=new int[roster.Length];
            for(int i=0;i<roster.Length;i++)
            {
                string club=roster[i];
                int old=history.clubs==null ? LeagueHistory.OpeningBudget : history.Budget(club);
                int rank=Array.FindIndex(final.table,t=>t.name==club);
                int tier=0;
                while(rank>=Offset(tier+1)) tier++;
                // Budget index moves halfway towards the club's finishing percentile.
                int target=50+100*(Count(tier)-1-(rank-Offset(tier)))/(Count(tier)-1);
                budgets[i]=(old+target)/2;
            }
            history.clubs=(string[])roster.Clone();
            history.budgets=budgets;
            history.nextYear=year+1;
            var first=final.table[0];
            history.qualifier=first.name;
            var second=final.table[1];
            bool tied=first.points==second.points && first.goals==second.goals && first.against==second.against;
            history.champions.Add(year+"   ·   "+(tied ? "Title tied" : first.name));
        }

        public string legendClubV1,testimonialResultV1;
        public bool testimonialLiveV1;

        public string LegendClub(FamilyRules rules)
        {
            if(rules.legendSeasons<=0 || honours==null) return null;
            string best=null;
            int most=rules.legendSeasons-1;
            foreach(var season in honours)
            {
                if(!season.leagueTitle || season.games<=0 || string.IsNullOrEmpty(season.club)) continue;
                int count=honours.FindAll(h=>h.games>0 && h.club==season.club).Count;
                if(count>most) { best=season.club; most=count; }
            }
            return best;
        }

        public bool FarewellAvailable => PassingShirt && Signed && continuity.digest.Count==0 &&
            !Resting && !ReturnDue && !testimonialLiveV1 && string.IsNullOrEmpty(testimonialResultV1);

        int TributeSeed => unchecked((int)WorldDraw.Hash("farewell/"+Seed+"/"+generation+"/"+Team(0)));

        public FullMatch StartFarewell(int expected)
        {
            if(expected!=slot || !FarewellAvailable) return null;
            var game=FullMatch.Farewell(TributeSeed);
            for(int i=0;i<22;i++) game.squad[i].team=i<11 ? Team(0) : Team(Opponent);
            RegisterSquads(game,null);
            ApplyPlayerProfile(game);
            game.widePlaymakerV1=playmakerV1;
            game.cyanBoots=lifestyle.Wears(LifestyleItem.Boots);
            game.careerLoadout=true;
            game.equippedMoves=skillBook.equipped&skillBook.learned;
            game.keyMoments=true;
            testimonialLiveV1=true;
            return game;
        }

        public bool FinishFarewell(FullMatch game)
        {
            if(!testimonialLiveV1 || !PassingShirt || !Signed || game==null || !game.testimonialV1 ||
                !game.finished || game.seed!=TributeSeed || game.squad[0].team!=Team(0) ||
                game.squad[11].team!=Team(Opponent)) return false;
            testimonialLiveV1=false;
            testimonialResultV1=$"{Team(0)}  {game.goals[0]}–{game.goals[1]}  {Team(Opponent)}"+
                $"   /   No. 7   ·   {game.scored} goals   ·   {game.completed} passes";
            return true;
        }

        public bool BeginHandover(int expected,FamilyRules rules=default)
        {
            if(PassingShirt || expected!=slot || Age<18 || Day!=6 || Matchday || Choosing) return false;
            legendClubV1=LegendClub(rules);
            continuity.checkpoint=Signed ? Math.Max(Year,continuity.Find(ClubCountry)?.nextYear ?? Year) : Year;
            continuity.digest.Clear();
            return true;
        }

        public bool AdvanceHandover(int year)
        {
            if(testimonialLiveV1 || !PassingShirt || year!=continuity.checkpoint || year>=NextYear) return false;
            string summary=year+"   /   Family year";
            if(Signed)
            {
                // Finish any remaining fixtures on the parent's actual table.
                string club=Team(0);
                RollDivisions(year,true);
                var history=continuity.Find(ClubCountry);
                summary=history.champions[history.champions.Count-1]+"   /   D"+(division+1);
                if(history.ManagerSince(club,year+1)==year+1) summary+="   ·   New coach";
                ResetTable();
            }
            continuity.digest.Add(summary);
            continuity.checkpoint++;
            return true;
        }
    }
}
