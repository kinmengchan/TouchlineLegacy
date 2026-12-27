using System;
using NUnit.Framework;
using UnityEngine;
using Touchline.Domain;

public class CareerHonoursTests
{
    [Test]
    public void FullSeasonRunsFromSavedOfferToNextContract()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        var w=new AcademyWeek {offerSeed=872101,ratings=sheet.players[FullMatch.User].ratings};
        w.Shortlist(Array.Find(pack.nations,n=>n.code=="MAS"));
        Assert.True(w.Sign(pack.nations,"MAS",w.offers[1]));
        for(int fixture=0;fixture<28 && w.played<22;fixture++)
        {
            Assert.True(w.FastForward(w.slot));
            var game=w.Kickoff(true);
            for(int i=0;i<480000 && !game.finished;i++)
            {
                if(game.interval) game.NextHalf();
                game.Step();
            }
            Assert.True(w.Complete(game,pack.nations));
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        }
        Assert.AreEqual(22,w.played);
        Assert.GreaterOrEqual(w.national.caps,1);
        Assert.AreEqual(1,w.honours.Count);
        Assert.AreEqual(w.national.caps,w.honours[0].caps);
        Assert.AreEqual(966,w.honours[0].fieldSize);
        Assert.AreEqual(3,w.Choices().Length);
        Assert.True(w.AcceptDeal(w.Season,1));
        Assert.True(w.FastForward(w.slot));
        Assert.AreEqual(w.Team(0),w.Kickoff(true).squad[0].team);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AwardIsEarnedOnceAndSurvivesReload(bool standout)
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek {ratings=new int[24]};
        for(int i=0;i<14;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var match=w.Kickoff(true);
            match.finished=true;
            match.goals[standout ? 0 : 1]=3;
            if(standout) {match.scored=3; match.completed=10; match.tackles=4;}
            Assert.True(w.Complete(match,pack.nations));
            Assert.False(w.Complete(match));
            Assert.AreEqual(i==13 ? 1 : 0,w.honours.Count);
            if(i==3) StringAssert.Contains("Review 4",w.coach);
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        }
        Assert.AreEqual(0,w.campaign.games);
        var record=w.honours[0];
        Assert.AreEqual(14,record.games);
        Assert.AreEqual(standout,record.rank==1);
        Assert.AreEqual(standout,record.risingStar);
        Assert.AreEqual(standout,record.leagueTitle);
        Assert.AreEqual(966,record.fieldSize);
        Assert.AreEqual(5,record.ballot.Length);
        Assert.AreEqual(standout ? 1 : 0,w.GoldenMeridians);
        if(standout)
        {
            Assert.AreEqual(1,w.ratings[4]);
            Assert.AreEqual(1,w.ratings[1]);
            Assert.Zero(w.practice[6],"At most two distinct match credits");
            w.slot=2*14*21+18;
            var next=w.Successor(w.slot,new int[24]);
            Assert.True(next.archive.Exists(row=>row.Contains("Golden Meridian")));
            Assert.Zero(next.GoldenMeridians);
        }
    }

    [Test]
    public void LowerLeagueDominanceAloneCannotWinWorldAward()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek();
        var s=new SeasonRecord {year=2028,club="Test",tier=3,games=14,goals=42,wins=14,leagueTitle=true,ratingTotal=1400};
        s.Vote(w,pack.nations);
        Assert.Zero(s.rank);
        Assert.True(s.risingStar);
        var finalists=s.ballot;
        s.Vote(w,pack.nations);
        CollectionAssert.AreEqual(finalists,s.ballot);
        s.cup=true; s.caps=6; s.ratingTotal+=600;
        s.Vote(w,pack.nations);
        Assert.Greater(s.rank,0);
        s.year=2030;
        s.Vote(w,pack.nations);
        Assert.Zero(s.rank,"Regional cup alone is not a world title");
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void ContractIsSingleUseAndLoanReturnsAfterFullSeason(int choice)
    {
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24],chemistry=14};
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        w.Shortlist(Array.Find(pack.nations,n=>n.code=="ENG"));
        Assert.True(w.Sign(pack.nations,"ENG",w.offers[0]));
        w.pastGames=w.played=w.SeasonGames; w.seasonsDone=1; w.slot=21*w.played; w.coachScore=72;
        string origin=w.Team(0);
        var d=w.Choices()[choice];
        Assert.True(w.AcceptDeal(2,choice));
        Assert.False(w.AcceptDeal(2,choice));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(d.club,w.Team(0));
        Assert.AreEqual(choice==0 ? 14 : 0,w.chemistry);
        int games=w.SeasonGames;
        for(int i=0;i<games;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var match=w.Kickoff(true);
            match.finished=true;
            Assert.True(w.Complete(match));
        }
        Assert.AreEqual(choice==2 ? origin : d.club,w.Team(0));
        Assert.True(string.IsNullOrEmpty(w.loanParent));
        Assert.False(w.AcceptDeal(2,choice));
        Assert.True(w.Window);
    }

    [Test]
    public void NationalFinalCountsOnceOutsideClubSchedule()
    {
        var w=new AcademyWeek {ratings=new int[24]};
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        Assert.True(w.Register(pack.nations,"MAS"));
        w.national.draw=new[]{"MAS","JPN"};
        w.national.selected=true;
        w.slot=w.national.nextSlot;
        var g=w.Kickoff(true);
        g.finished=true; g.goals[0]=g.scored=1;
        Assert.True(w.Complete(g));
        Assert.True(w.campaign.cup);
        Assert.AreEqual(1,w.campaign.internationalGoals);
        Assert.Zero(w.campaign.games);
        Assert.Zero(w.played);
    }
}
