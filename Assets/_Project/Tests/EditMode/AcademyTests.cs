using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class AcademyTests
{
    [Test]
    public void EveryClubPlaysEveryOtherOnceAtHomeAndAway()
    {
        var games=new System.Collections.Generic.HashSet<int>();
        for(int round=0;round<14;round++)
        {
            var teams=new System.Collections.Generic.HashSet<int>();
            for(int pair=0;pair<4;pair++)
            {
                int a=AcademyWeek.Club(round,pair,round>=7), b=AcademyWeek.Club(round,pair,round<7);
                Assert.True(teams.Add(a) && teams.Add(b));
                Assert.True(games.Add(a*8+b));
            }
        }
        Assert.AreEqual(56,games.Count);
    }

    [Test]
    public void TwoCalendarRoutesCoverAllStories()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var union=new System.Collections.Generic.HashSet<string>();
        Assert.AreEqual(8,pack.clubs.Length);
        foreach(bool reverse in new[]{false,true})
        {
            var w=New();
            if(reverse) System.Array.Reverse(pack.events);
            while(w.slot<21*14 && w.journal.Count<40)
            {
                int slot=w.slot;
                // Public disclosure and private screening conflict across arcs.
                var e=System.Array.Find(pack.events,item=>w.Eligible(item) &&
                    item.id!=(reverse ? "film3" : "film2") && item.id!=(reverse ? "press2" : "press3"));
                if(e!=null)
                {
                    Assert.True(w.Visit(slot,e));
                    Assert.False(w.Visit(slot,e));
                    union.Add(e.id);
                }
                else if(w.Matchday)
                {
                    var g=w.Kickoff(true); g.finished=true;
                    Assert.True(w.Complete(g));
                }
                else Assert.True(w.Book(slot,1));
            }
            Assert.AreEqual(40,w.journal.Count);
        }
        Assert.AreEqual(48,union.Count);
    }

    [Test]
    public void EveningCommitIsSingleUseAndRomanceRequiresAdults()
    {
        var w=New();
        var p=new CityPerson {id="friend",name="Friend",romance=true,age=23};
        w.slot=2;
        Assert.True(w.Meet(2,p,0,Connection.Cooperate));
        Assert.False(w.Meet(2,p,0,Connection.Meet));
        w.slot=5;
        Assert.False(w.Meet(5,p,1,Connection.Date));
        Assert.False(w.PlanFamily(5,true));
        w.slot=2*14*21+5;
        Assert.True(w.Meet(w.slot,p,1,Connection.Date));
        Assert.False(w.city.Single);
    }

    [Test]
    public void IndependentHandoverDoesNotStackMoneyOrPractice()
    {
        var sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        var w=New();
        for(int i=0;i<100;i++)
        {
            w.slot=2*14*21+20;
            int year=w.Year;
            w.credits=3000; w.practice[4]=19; w.journal.Add("court0");
            Assert.True(w.PlanFamily(w.slot,i%2==0));
            w.slot+=18;
            var child=w.Successor(w.slot,sheet.players[FullMatch.User].ratings);
            Assert.AreEqual(year+16,child.Year);
            Assert.AreEqual(16,child.Age);
            Assert.AreEqual(150,child.credits);
            Assert.AreEqual(0,child.practice[4]);
            Assert.AreEqual(i+1,child.archive.Count);
            Assert.AreEqual(1,child.memories.Count);
            Assert.AreEqual(0,child.journal.Count);
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(child));
        }
    }

    static AcademyWeek New() => new AcademyWeek { ratings=new int[24] };

    [Test]
    public void FridayForecastDoesNotBookUntilConfirmed()
    {
        var w=New();
        w.slot=14; w.energy=56; w.fatigue=48; w.sharpness=80;
        Assert.AreEqual(89,w.Preview(1).Readiness);
        Assert.AreEqual(14,w.slot);
        Assert.True(w.Book(14,1));
        Assert.False(w.Book(14,1));
        Assert.AreEqual(93,w.energy);
        Assert.AreEqual(15,w.fatigue);
        Assert.AreEqual(89,w.Readiness);
    }

    [Test]
    public void RepeatAndFatigueRulesSurviveSave()
    {
        var w=New(); w.slot=3;
        Assert.True(w.Book(3,3));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Book(4,3));
        Assert.AreEqual(3,w.practice[3]);
        Assert.AreEqual(4,w.chemistry);
        w.slot=7; w.fatigue=70;
        Assert.False(w.Book(7,2));
        Assert.True(w.Book(7,0));
    }

    [Test]
    public void NoDuplicateRewardsOverTwoWeeks()
    {
        var w=New();
        for(int i=0;i<42;i++)
        {
            if(!w.Matchday) { Assert.True(w.Book(i,w.Available(2) ? 2 : 1)); continue; }
            Assert.False(w.Book(i,0));
            var match=w.Kickoff(true);
            Assert.False(w.Complete(match));
            for(int j=0;j<450000 && !match.finished;j++)
            {
                if(match.interval) match.NextHalf();
                match.Step();
            }
            Assert.True(w.Complete(match));
            Assert.False(w.Complete(match));
        }
        Assert.AreEqual(3,w.Week);
        Assert.AreEqual(270,w.credits);
        Assert.AreEqual(2,w.played);
        Assert.Greater(w.ratings[4],0);
    }
}
