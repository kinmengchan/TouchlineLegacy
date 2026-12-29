using System;
using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

// Editor-only observers. Never draw from the simulation's random stream.
public class MatchLabTests
{
    static HomeSupport Support()
    {
        var rules=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).rotation;
        Assert.True(rules.Valid);
        Assert.Positive(rules.homeSupport.receiveMillimetres);
        return rules.homeSupport;
    }

    const string Header="seed,away,support,policy,homeGoals,awayGoals,homeShots,awayShots,projectedOnFrame,catches,parries,passes,completed,intercepted,homePossessionTicks,awayPossessionTicks,tackles,fouls,bookings,dismissals,shirt7Possessions,attackWindows,defenceWindows,carries,retained,finalRandom,handoffs,doubles,breaks,slides,breakShots";

    static string Fixture(int seed,bool away,HomeSupport support,bool interactive,bool key=false)
    {
        var g=FullMatch.Start(seed,Situation.League,away);
        g.homeSupportV1=support;
        g.delegated=!interactive;
        g.keyMoments=key;
        int home=away ? 1 : 0, visitor=1-home;
        int completions=0,interceptions=0,tackles=0,fouls=0,bookings=0,reds=0;
        int touches=0,attack=0,defence=0,carries=0,retained=0;
        int slides=0,breakShots=0,breakUntil=0;
        bool carrying=false;
        int passTeam=-1,onFrame=0;
        int[] cards=new int[22];
        for(int steps=0;!g.finished;steps++)
        {
            if(steps>FullMatch.Half*3) Assert.Fail($"Stalled seed {seed} away={away} interactive={interactive} tick={g.tick}");
            if(g.interval) { g.NextHalf(); Array.Copy(g.cards,cards,22); passTeam=-1; carrying=false; continue; }
            int shots=g.shots[0]+g.shots[1];
            int passes=g.passes[0]+g.passes[1];
            if(g.pending && interactive)
            {
                if(g.defending) defence++; else attack++;
                bool carry=!g.defending && g.restart==Restart.None && attack%3==1;
                var action=g.defending ? MatchAction.Tackle : g.restart==Restart.Penalty ? MatchAction.Shoot :
                    carry ? MatchAction.Carry : MatchAction.Pass;
                if(!g.Choose(action,0,carry ? 1000 : 0))
                    Assert.Fail($"Rejected {action} seed {seed} tick {g.tick}");
                if(carry) { carries++; carrying=true; }
            }
            int owner=g.owner;
            var restart=g.restart;
            bool advantage=g.Advantage;
            int breaks=g.breaksV1,slide=g.slideV1.start,opponentShots=g.shots[1];
            g.Step();
            if(g.slideV1.start!=slide && g.slideV1.slot>=12) slides++;
            if(g.breaksV1>breaks) breakUntil=g.tick+10*FullMatch.Hz;
            if(g.team==0 || g.restart!=Restart.None || g.interval) breakUntil=0;
            if(g.shots[1]>opponentShots && g.tick<breakUntil) { breakShots++; breakUntil=0; }
            // Where the unimpeded kick would finish, even if a defender blocks it.
            if(g.shots[0]+g.shots[1]>shots && !g.underhit && Math.Abs(g.targetX)<3550 && g.rise<2330)
                onFrame++;
            if(g.passes[0]+g.passes[1]>passes) passTeam=g.lastKicker/11;
            if(passTeam>=0 && (g.owner>=0 || g.restart!=Restart.None || g.loose))
            {
                if(g.restart==Restart.None && !g.loose && g.owner>=0)
                {
                    if(g.owner/11==passTeam) completions++; else interceptions++;
                }
                passTeam=-1;
            }
            if(g.owner==FullMatch.User && owner!=g.owner && g.OnPitch && g.restart==Restart.None) touches++;
            if(carrying && (g.pending || g.owner!=FullMatch.User || g.restart!=Restart.None))
            {
                if(g.pending && g.owner==FullMatch.User && g.restart==Restart.None) retained++;
                carrying=false;
            }
            if(restart==Restart.None && g.restart==Restart.None && owner>=0 && g.owner>=0 && owner/11!=g.owner/11)
                tackles++;
            if(!advantage && restart==Restart.None && (g.Advantage || g.restart==Restart.FreeKick || g.restart==Restart.Penalty))
                fouls++;
            bool substitution=g.periodTick==15*60*FullMatch.Hz || g.periodTick==30*60*FullMatch.Hz;
            if(g.restart!=Restart.None || g.interval || g.finished || g.celebrate ||
                !advantage && g.Advantage || substitution)
                for(int i=0;i<22;i++)
                {
                    if(cards[i]!=g.cards[i])
                    {
                        if(g.cards[i]==1) bookings++;
                        if(g.cards[i]>=2) reds++;
                        cards[i]=g.cards[i];
                    }
                }
        }
        Assert.AreEqual(2,g.period);
        Assert.LessOrEqual(completions+interceptions,g.passes[0]+g.passes[1]);
        Assert.LessOrEqual(g.goals[0]+g.goals[1]+g.parries+g.catches,g.shots[0]+g.shots[1]);
        return string.Join(",",seed,away?1:0,support.receiveMillimetres,key?"key":interactive?"script":"cpu",
            g.goals[home],g.goals[visitor],g.shots[home],g.shots[visitor],onFrame,g.catches,g.parries,
            g.passes[0]+g.passes[1],completions,interceptions,g.possession[home],g.possession[visitor],
            tackles,fouls,bookings,reds,touches,attack,defence,carries,retained,g.random,g.handoffsV1,g.doublesV1,g.breaksV1,slides,breakShots);
    }

    static string Strike(int seed,int metres,int finishing,int power,int side,bool pressed=false)
    {
        var g=FullMatch.Start(seed,Situation.Finish);
        // Use league keeper behaviour. Keep outfielders outside the flight throughout.
        g.scenario=Situation.League;
        for(int i=12;i<22;i++) { g.squad[i].x=30000; g.recovery[i]=6*FullMatch.Hz; }
        g.squad[FullMatch.User].x=g.x=0;
        g.squad[FullMatch.User].y=g.y=52111-metres*1000;
        if(pressed)
        {
            g.squad[14].x=0;
            g.squad[14].y=g.y-1000;
            g.recovery[14]=0;
        }
        g.finishing=finishing;
        Assert.True(g.Choose(MatchAction.Shoot,side,900,power));
        for(int tick=0;tick<5*FullMatch.Hz && g.shot && !g.finished;tick++) g.Step();
        Assert.False(g.shot,$"Unresolved strike {seed} at {metres}m");
        string outcome=g.goals[0]>0?"goal":g.catches>0?"caught":g.parries>0?"parried":
            g.blockTick>0?"blocked":g.underhit?"short":"miss";
        return $"{seed},{metres},{finishing},{power},{side},{(pressed?1:0)},{g.shotSpread},{outcome}";
    }

    [Test]
    public void ReplayIsStableAndCountsPlayerWindows()
    {
        var rules=Support();
        string row=Fixture(872101,false,rules,true);
        Assert.AreEqual(row,Fixture(872101,false,rules,true));
        var fields=row.Split(',');
        Assert.AreEqual(Header.Split(',').Length,fields.Length);
        Assert.Positive(int.Parse(fields[Array.IndexOf(Header.Split(','),"attackWindows")]));
        string keyRow=Fixture(872101,false,rules,true,true);
        int Windows(string result)
        {
            var values=result.Split(',');
            int Count(string field) => int.Parse(values[Array.IndexOf(Header.Split(','),field)]);
            return Count("attackWindows")+Count("defenceWindows");
        }
        Assert.That(Windows(keyRow),Is.InRange(1,Windows(row)-1));
        Assert.AreEqual(Strike(872101,18,65,100,800),Strike(872101,18,65,100,800));
    }

    [Test,Explicit("Run via scripts/unity.sh MatchLab")]
    public void Export()
    {
        int Read(string name,int fallback,int maximum)
        {
            string value=Environment.GetEnvironmentVariable(name);
            int n=value==null ? fallback : int.Parse(value);
            Assert.That(n,Is.InRange(1,maximum),name);
            return n;
        }
        int first=Read("TL_FIRST",872101,2000010000);
        int count=Read("TL_PAIRS",5,10000);
        int shots=Read("TL_STRIKES",200,10000);
        bool includeKey=Environment.GetEnvironmentVariable("TL_KEYS")!="0";
        var rules=Support();
        using(var output=new StreamWriter("Logs/MatchLab.csv"))
        {
            output.WriteLine(Header);
            for(int seed=first;seed<first+count;seed++)
            {
                foreach(bool away in new[]{false,true})
                {
                    output.WriteLine(Fixture(seed,away,default,false));
                    output.WriteLine(Fixture(seed,away,rules,false));
                    output.WriteLine(Fixture(seed,away,rules,true));
                    if(includeKey) output.WriteLine(Fixture(seed,away,rules,true,true));
                }
                output.Flush();
            }
        }
        using(var output=new StreamWriter("Logs/MatchStrikes.csv"))
        {
            output.WriteLine("seed,metres,finishing,power,side,pressed,spreadMm,outcome");
            for(int seed=first;seed<first+shots;seed++)
                foreach(int metres in new[]{10,18,30})
                    foreach(int rating in new[]{35,65,90})
                        foreach(int power in new[]{75,100})
                            foreach(int side in new[]{-800,800})
                                foreach(bool pressed in new[]{false,true})
                                    output.WriteLine(Strike(seed,metres,rating,power,side,pressed));
        }
    }
}
