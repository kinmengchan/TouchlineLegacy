using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class WorldRules
    {
        public int academyAge,tradeAfter,veteranAfter,minimumPotential,maximumPotential,wonderkid,styleBonus,goalLimit;
        public int[] agePenalty;
        public bool Valid => academyAge>0 && tradeAfter>0 && tradeAfter<veteranAfter && veteranAfter<LeagueHistory.SquadSize &&
            minimumPotential>0 && minimumPotential<wonderkid && wonderkid<=maximumPotential && maximumPotential<=99 &&
            styleBonus>0 && goalLimit>0 && goalLimit<60 && agePenalty?.Length==LeagueHistory.SquadSize &&
            Array.TrueForAll(agePenalty,p=>p>=0 && p<minimumPotential);
    }

    public readonly struct WorldPlayer
    {
        public readonly string id,name,origin;
        public readonly int intake,age,overall,potential,style;
        public readonly bool prospect,veteran;

        internal WorldPlayer(string country,string academy,int year,int intake,WorldRules rules)
        {
            origin=academy;
            this.intake=intake;
            id=country+"/"+academy+" / "+intake;
            uint seed=WorldDraw.Hash(id);
            name=WorldSquads.Name(seed);
            style=WorldDraw.Roll(ref seed,3);
            potential=rules.minimumPotential+WorldDraw.Roll(ref seed,rules.maximumPotential-rules.minimumPotential+1);
            int years=year-intake;
            age=rules.academyAge+years;
            overall=potential-rules.agePenalty[years];
            prospect=years<rules.tradeAfter && potential>=rules.wonderkid;
            veteran=years>=rules.veteranAfter;
        }
    }

    // Rebuild only the active cohorts. A club's position in the table cannot reroll its people.
    public sealed class WorldSquads
    {
        static readonly string[] Given={"Idris","Teo","Mika","Rafi","Kenji","Luca","Davi","Amir","Jonas","Ari","Emil","Sam","Amin","Ivo","Kai","Joel","Nico","Finn","Eli","Ren","Andre","Tariq","Leo","Rio"};
        static readonly string[] Family={"Vale","Azrin","Aranda","Hon","Okoro","Kwon","Costa","Pires","Kaya","Varga","Arden","Yeo","Mori","Idris","Kovac","Silva","Tan","Barros","Lam","Stone","Park","Dara","Morel","Rahman","Frey","Lim","Keane","Rowe","Ali","Cruz","Sato","Leal"};
        static readonly string[] Styles={"Wide combinations","Quick transitions","High press"};
        public readonly int year;
        public readonly string country;
        public readonly List<string> moves=new();
        readonly Dictionary<string,WorldPlayer[]> squads=new();
        readonly Dictionary<string,int> strengths=new();
        readonly int goalLimit;
        public int Edge(string a,string b) => Math.Clamp(Strength(a)-Strength(b),-goalLimit,goalLimit);

        internal static string Name(uint seed) => Given[WorldDraw.Roll(ref seed,Given.Length)]+" "+Family[WorldDraw.Roll(ref seed,Family.Length)];
        readonly LeagueHistory history;
        public int ManagerSince(string club,int season) => history?.ManagerSince(club,season)??LeagueHistory.CoachSince(club,season);
        public bool Dismissed(string club) => ManagerSince(club,year)==year && LeagueHistory.CoachSince(club,year)!=year;
        uint CoachSeed(string club,int season) => WorldDraw.Hash("coach/"+country+"/"+club+"/"+ManagerSince(club,season));
        int Focus(string club,int season) => (int)(CoachSeed(club,season)%3);
        public CoachPlan MatchPlan(string club) => (CoachPlan)(1+Focus(club,year));
        public string Coach(string club) => Name(CoachSeed(club,year))+"   /   "+Styles[Focus(club,year)];
        public WorldPlayer Player(string club,int shirt) => squads[club][shirt];
        public int Strength(string club) => strengths[club];

        public WorldPlayer Standout(string club,bool excludeUser)
        {
            var best=Player(club,1);
            for(int shirt=2;shirt<=11;shirt++)
            {
                if(excludeUser && shirt==7) continue;
                var candidate=Player(club,shirt);
                if(candidate.overall>best.overall) best=candidate;
            }
            return best;
        }

        public WorldSquads(string country,string[] clubs,int year,int firstSummer,WorldRules rules,LeagueHistory history=null)
        {
            this.history=history;
            goalLimit=rules.goalLimit;
            this.country=country;
            this.year=year;
            var order=(string[])clubs.Clone();
            Array.Sort(order,StringComparer.Ordinal);
            foreach(string club in order)
            {
                var players=new WorldPlayer[LeagueHistory.SquadSize+1];
                for(int shirt=1;shirt<players.Length;shirt++)
                    players[shirt]=new WorldPlayer(country,club,year,LeagueHistory.Intake(club,year,shirt),rules);
                squads.Add(club,players);
            }
            // Each intake can trade once. Same-age exchanges retire together, so no player is lost or duplicated.
            for(int summer=Math.Max(firstSummer,year-LeagueHistory.SquadSize+1+rules.tradeAfter);summer<=year;summer++)
            {
                int intake=summer-rules.tradeAfter;
                var candidates=new List<(string club,int shirt)>();
                foreach(string club in order)
                {
                    int shirt=LeagueHistory.Shirt(club,intake);
                    // Keep the keeper, playable slot and established strike partnership on their existing schedules.
                    if(shirt!=1 && shirt!=7 && shirt!=9) candidates.Add((club,shirt));
                }
                int best=0,a=-1,b=-1;
                for(int i=0;i<candidates.Count;i++)
                for(int j=i+1;j<candidates.Count;j++)
                {
                    var x=candidates[i]; var y=candidates[j];
                    var left=Player(x.club,x.shirt); var right=Player(y.club,y.shirt);
                    int fit=Focus(x.club,summer),other=Focus(y.club,summer);
                    if(fit==other || left.style==fit || right.style==other) continue;
                    int gain=(right.style==fit ? rules.styleBonus : 0)+(left.style==other ? rules.styleBonus : 0);
                    // Both managers must prefer the incoming player to the one they release.
                    int gap=right.potential-left.potential;
                    if(gain<=best || gap+(right.style==fit ? rules.styleBonus : 0)<=0 ||
                        -gap+(left.style==other ? rules.styleBonus : 0)<=0) continue;
                    a=i; b=j; best=gain;
                }
                if(a<0) continue;
                var one=candidates[a]; var two=candidates[b];
                var p=Player(one.club,one.shirt); var q=Player(two.club,two.shirt);
                squads[one.club][one.shirt]=q;
                squads[two.club][two.shirt]=p;
                moves.Insert(0,$"{summer}   /   {p.name} → {two.club}\n{q.name} → {one.club}");
            }
            foreach(var club in order)
            {
                int sum=0,focus=Focus(club,year);
                for(int shirt=1;shirt<=11;shirt++)
                {
                    var player=Player(club,shirt);
                    sum+=player.overall+(player.style==focus ? rules.styleBonus : 0);
                }
                strengths[club]=sum/11;
            }
        }
    }
}
