using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Touchline.Domain;

public class WorldFootballTests
{
    Nation[] nations;
    [SetUp] public void Load()
    {
        nations=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).nations;
    }
    static AcademyWeek Player(int level=80) => new AcademyWeek {ratings=Enumerable.Repeat(level,24).ToArray()};
    static AcademyWeek Restore( AcademyWeek w) => JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));

    AcademyWeek SignedPlayer(string code)
    {
        var w=Player(50); w.offerSeed=872101;
        w.Shortlist(nations.Single(n=>n.code==code));
        Assert.True(w.Sign(nations,code,w.offers[0]));
        return w;
    }

    [Test]
    public void SpotlightRequiresAppearancesAndRespectsResultsAndAge()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=SignedPlayer("MAS");
        w.slot=22; w.trust=70;
        Assert.Null(w.LifeOffer(pack.fameEvents));
        w.played=1;
        foreach(var e in pack.fameEvents)
        {
            var pool=new[]{e};
            w.seasonsDone=0; w.trust=e.minRep-3;
            w.lastScored=0; w.lastResult=0;
            Assert.Null(w.LifeOffer(pool),e.id);
            w.trust++;
            if(e.requires=="loss" || e.requires=="goal" || e.minAge>0)
                Assert.Null(w.LifeOffer(pool),e.id);
            if(e.minAge>0) w.seasonsDone=e.minAge-16;
            w.lastResult=-1; w.lastScored=1;
            Assert.AreSame(e,w.LifeOffer(pool),e.id);
            w.credits=200; w.energy=90;
            for(int i=0;i<2;i++)
            {
                var preview=w.PreviewLife(pool,e.id,i);
                Assert.NotNull(preview,e.id);
                Assert.AreEqual(w.attention+e.routes[i].attention,preview.attention);
                Assert.AreEqual(w.credits+e.routes[i].fee-e.routes[i].cost,preview.credits);
                Assert.False(w.lifeSeen.Contains(e.id));
            }
        }
    }

    [Test]
    public void SpotlightReservesSponsorWeekAndSurvivesReload()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=SignedPlayer("MAS");
        w.slot=22; w.played=1; w.trust=30; w.energy=90;
        var pool=pack.fameEvents.Where(e=>e.requires=="appearance").ToArray();
        var e=pool.Single();
        w.lifestyle.sponsor.name="Exclusive";
        Assert.Null(w.LifeOffer(pool));
        w.lifestyle.sponsor.name=null;
        Assert.True(w.SignCampaign(w.slot,w.lifeRevision,pack.lifestyle,0));
        Assert.Null(w.LifeOffer(pool));
        Assert.True(w.CancelCampaign(w.slot,w.lifeRevision));
        int rev=w.lifeRevision,credits=w.credits;
        Assert.False(w.ChooseLife(pool,22,rev-1,e.id,0));
        Assert.True(w.ChooseLife(pool,22,rev,e.id,0));
        w=Restore(w);
        Assert.False(w.ChooseLife(pool,22,rev,e.id,0));
        Assert.AreEqual(credits+e.routes[0].fee,w.credits);
        Assert.AreEqual(1,w.lifestyle.jobs);
        Assert.True(w.CampaignPaid);
        Assert.False(w.CanSignCampaign(pack.lifestyle.campaigns[0]));
        w.slot=43;
        Assert.False(w.LifeOffer(pack.Outings).Fame);
        w.slot=64;
        Assert.Null(w.LifeOffer(pool));
        var next=w.LifeOffer(pack.Outings);
        Assert.True(next.Fame);
        Assert.True(w.ChooseLife(pack.Outings,64,w.lifeRevision,next.id,-1));
        Assert.AreEqual(64,w.slot);
        Assert.True(Restore(w).lifeSeen.Contains(next.id));
    }

    [Test]
    public void EveryFameChoiceUnlocksOnlyItsOwnReturnAndPreviewsStayPrivate()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        Assert.AreEqual(12,pack.fameReturns.Length);
        foreach(var source in pack.fameEvents)
        for(int index=0;index<2;index++)
        {
            var w=SignedPlayer("MAS");
            w.slot=22; w.played=1; w.trust=60; w.energy=95; w.credits=200;
            w.lastResult=-1; w.lastScored=1; w.seasonsDone=2;
            Assert.True(w.ChooseLife(new[]{source},22,w.lifeRevision,source.id,index),source.id);
            w=Restore(w);
            w.slot=43;
            Assert.Null(w.LifeOffer(pack.fameReturns));
            w.slot=64;
            var route=source.routes[index];
            var follow=pack.fameReturns.Single(e=>e.after==route.unlock);
            Assert.AreSame(follow,w.LifeOffer(pack.fameReturns));
            var legacy=Restore(w);
            legacy.lifeSeen.Remove(route.unlock);
            var pool=pack.fameReturns.Append(source).ToArray();
            Assert.AreSame(follow,legacy.LifeOffer(pool));
            legacy.lifeHistory.Clear();
            Assert.Null(legacy.LifeOffer(pool));
            w.lifeHistory.Clear();
            w=Restore(w);
            Assert.AreSame(follow,w.LifeOffer(pool));
            if(follow.requires=="appearance")
            {
                w.lifestyle.sponsor.name="Exclusive";
                Assert.Null(w.LifeOffer(pool));
                w.lifestyle.sponsor.name=null;
            }
            var before=JsonUtility.ToJson(w);
            var preview=w.PreviewLife(pool,follow.id,0);
            Assert.NotNull(preview,follow.id);
            Assert.AreEqual(before,JsonUtility.ToJson(w),follow.id);
            Assert.AreEqual(follow.routes[0].fan,preview.media.stories[0].fan);
            var quiet=w.PreviewLife(pool,follow.id,1);
            Assert.AreEqual(w.media.stories.Count,quiet.media.stories.Count);
            Assert.Greater(quiet.family+quiet.chemistry,w.family+w.chemistry);
            int credits=w.credits;
            Assert.True(w.ChooseLife(pool,64,w.lifeRevision,follow.id,0));
            w=Restore(w);
            Assert.AreEqual(credits+follow.routes[0].fee,w.credits);
            Assert.AreEqual(follow.routes[0].turnout,w.LocalFanLift);
            Assert.True(w.media.stories[0].Valid);
            Assert.AreEqual(follow.routes[0].message,w.media.stories[0].message);
            w.slot=106;
            Assert.Null(w.LifeOffer(pool));
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void HomeSupportFollowsHostThroughReloadAndHalfTime(bool away)
    {
        var rules=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).rotation;
        var week=SignedPlayer("MAS");
        week.EnableRotation(rules);
        week.played=away ? 1 : 0;
        week.slot=week.played*21+16;
        var original=week.Kickoff(false,nations);
        Assert.AreEqual(away,original.awayFixture);
        Assert.Positive(original.homeSupportV1.receiveMillimetres);
        var game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(original));
        int host=away ? 1 : 0;
        game.team=host;
        int homeError=game.DeliveryError(MatchAction.Pass,15000,false);
        game.team=1-host;
        Assert.Less(homeError,game.DeliveryError(MatchAction.Pass,15000,false));
        for(int half=1;half<=2;half++)
        for(int side=0;side<=1;side++)
        {
            var g=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(original));
            g.period=half; g.delegated=true; g.team=side; g.hold=0; g.restart=Restart.None;
            g.owner=-1; g.lastKicker=side*11+3; g.receiver=side*11+7; g.lastMove=MatchAction.Pass;
            g.tick=100; g.duration=30; g.flight=10;
            g.x=g.originX=g.targetX=g.originY=0; g.targetY=9000; g.y=3000;
            for(int i=0;i<22;i++) { g.squad[i].x=10000; g.squad[i].y=0; }
            g.squad[g.receiver].x=650+rules.homeSupport.receiveMillimetres/2;
            g.squad[g.receiver].y=3200;
            g.Step();
            Assert.AreEqual(side==host ? side*11+7 : -1,g.owner);
        }
        game.team=host;
        game.knockout=true;
        Assert.Zero(game.ReceiveAllowance(host*11+7));
        game.clubCup=true;
        Assert.Positive(game.ReceiveAllowance(host*11+7));
        game.penalties=true;
        Assert.Zero(game.ReceiveAllowance(host*11+7));
        var drill=FullMatch.Start(71,Situation.ThroughBall);
        drill.homeSupportV1=rules.homeSupport;
        Assert.False(drill.HomeSide(0));
        Assert.Zero(FullMatch.Start(71).ReceiveAllowance(7));
    }

    [Test]
    public void SimulatedHomeBonusAddsChancesOnlyForTheScheduledHost()
    {
        var rules=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).rotation;
        int extra=0,fixtures=0,awayWins=0;
        foreach(string code in new[]{"MAS","ENG","GER"})
        {
            var baseline=SignedPlayer(code);
            var supported=Restore(baseline);
            supported.EnableRotation(rules);
            for(int round=0;round<baseline.SeasonGames-1;round++)
            {
                int[] before=(int[])supported.scored.Clone(),prior=(int[])baseline.scored.Clone();
                foreach(var w in new[]{baseline,supported})
                {
                    w.slot=round*21+16;
                    var game=w.Kickoff(true,nations);
                    game.finished=true;
                    Assert.True(w.Complete(game,nations));
                }
                int day=AcademyWeek.CalendarDay(round,baseline.Teams);
                for(int pair=1;pair<baseline.Teams/2;pair++)
                {
                    int a=AcademyWeek.Club(day,pair,false,baseline.Teams);
                    int b=AcademyWeek.Club(day,pair,true,baseline.Teams);
                    int home=supported.scored[a]-before[a],away=supported.scored[b]-before[b];
                    Assert.AreEqual(baseline.scored[b]-prior[b],away);
                    int gain=home-(baseline.scored[a]-prior[a]);
                    Assert.GreaterOrEqual(gain,0);
                    extra+=gain; fixtures++;
                    if(away>home) awayWins++;
                }
            }
        }
        Debug.Log($"Home support: {extra} additional home goals in {fixtures} remote fixtures, {awayWins} away wins");
        Assert.Positive(extra);
        Assert.Positive(awayWins);
    }

    [TestCase(TerraceChoice.Answer)]
    [TestCase(TerraceChoice.Support)]
    [TestCase(TerraceChoice.Challenge)]
    [TestCase(TerraceChoice.Silent)]
    public void OneTerraceResponsePerPublicReportSurvivesReload(TerraceChoice choice)
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var people=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text).rules;
        var rules=pack.terrace;
        var w=SignedPlayer("MAS");
        w.slot=16;
        var match=w.Kickoff(true);
        match.finished=true; match.goals[1]=1;
        Assert.True(w.Complete(match,nations));
        w.lifestyle.sponsor=new Partnership {name="Test",limit=pack.lifestyle.repLimit,terms=pack.lifestyle.contracts[0]};
        var post=w.PhoneFeed(false).Single();
        int rev=w.lifeRevision,slot=w.slot,mood=w.room.morale;
        string before=JsonUtility.ToJson(w);
        var preview=w.PreviewReply(post,choice,rules,people);
        Assert.True(preview.Valid && preview.Closed);
        Assert.False(w.Respond(slot-1,rev,post,choice,rules,people));
        Assert.False(w.Respond(slot,rev+1,post,choice,rules,people));
        Assert.AreEqual(before,JsonUtility.ToJson(w));
        Assert.True(w.Respond(slot,rev,post,choice,rules,people));
        Assert.False(w.Respond(slot,w.lifeRevision,post,choice,rules,people));
        Assert.AreEqual(slot,w.slot);
        Assert.True(w.InterviewOpen);
        Assert.AreEqual(PressAnswer.Pending,w.media.promise);
        Assert.AreEqual(choice==TerraceChoice.Answer ? rules.answerAttention :
            choice==TerraceChoice.Challenge ? rules.challengeAttention : 0,w.attention);
        Assert.AreEqual(mood+(choice==TerraceChoice.Support ? rules.supportMorale :
            choice==TerraceChoice.Challenge ? -rules.challengeMorale : 0),w.room.morale);
        Assert.AreEqual(choice==TerraceChoice.Challenge ? -rules.sponsorStep :
            choice==TerraceChoice.Answer ? rules.sponsorStep : 0,w.lifestyle.sponsor.rep);
        Assert.AreEqual(choice==TerraceChoice.Challenge,w.city.Find("malik").teamRival);
        Assert.AreEqual(choice==TerraceChoice.Support ? 1 : 0,w.city.Find("adi").teamBond);
        Assert.Zero(w.lifestyle.sponsor.games);
        w=Restore(w);
        Assert.True(w.Upgrade());
        var saved=w.PhoneFeed(false).Single();
        Assert.False(w.CanReply(saved,rules));
        Assert.AreEqual(choice,saved.Reply.choice);
        Assert.AreEqual(preview.effects,saved.Reply.effects);
        Assert.AreEqual(choice!=TerraceChoice.Silent,saved.Reply.Public);
        Assert.True(w.Interview(slot,PressAnswer.Create,pack.media));
        Assert.AreEqual(choice,w.media.Latest.reply.choice);
    }

    [Test]
    public void OpeningReplyIsUniqueAndFamilyAndExpiredPostsStayReadOnly()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var people=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text).rules;
        var w=SignedPlayer("MAS");
        var opening=w.PhoneFeed(false).Single();
        var other=w.PhoneFeed(false).Single();
        Assert.True(w.Respond(0,w.lifeRevision,opening,TerraceChoice.Support,pack.terrace,people));
        Assert.False(w.Respond(0,w.lifeRevision,other,TerraceChoice.Answer,pack.terrace,people));
        w=Restore(w);
        Assert.True(w.Upgrade());
        Assert.AreEqual(TerraceChoice.Support,w.PhoneFeed(false).Single().Reply.choice);
        w.slot=16;
        var match=w.Kickoff(true);
        match.finished=true;
        Assert.True(w.Complete(match,nations));
        var actual=w.PhoneFeed(false).First();
        Assert.True(w.CanReply(actual,pack.terrace));
        w.slot=actual.Slot+pack.terrace.replyDays*3;
        Assert.False(w.CanReply(actual,pack.terrace));
        w.seasonsDone=2;
        w.slot=44;
        Assert.True(w.PlanFamily(w.slot,false));
        Assert.False(w.CanReply(w.PhoneFeed(true).First(),pack.terrace));
    }

    [Test]
    public void FeedPreservesOldReportsAndKeepsFamilyPrivateAcrossReloads()
    {
        var w=SignedPlayer("MAS");
        Assert.AreEqual(FeedTopic.Preview,w.PhoneFeed(false).Single().story.topic);
        Assert.AreEqual("owen",w.PhoneFeed(true).Single().Contact);
        Assert.IsEmpty(w.media.stories);
        w.slot=16;
        w.city.TeamConnection("malik",true);
        var game=w.Kickoff(true);
        game.finished=true;
        game.scored=game.goals[0]=2;
        Assert.True(w.Complete(game,nations));
        string headline=w.media.Latest.Headline;
        w.city.Find("malik").teamRival=false;
        Assert.AreEqual("malik",w.PhoneFeed(true).Single().Contact);
        w.media.version=1;
        w.media.stories=null;
        w=Restore(w);
        Assert.True(w.Upgrade());
        Assert.AreEqual(2,w.media.version);
        Assert.AreEqual(headline,w.media.Feed(false).Single().Title);
        w.seasonsDone=2;
        w.slot=23;
        Assert.True(w.PlanFamily(w.slot,true));
        Assert.False(w.PlanFamily(w.slot,true));
        w=Restore(w);
        Assert.True(w.Upgrade());
        string before=JsonUtility.ToJson(w);
        Assert.AreEqual(1,w.media.Feed(false).Count);
        var circle=w.media.Feed(true);
        Assert.AreEqual(2,circle.Count);
        Assert.AreEqual(FeedTopic.Family,circle[0].story.topic);
        Assert.AreEqual(headline,circle[1].Title);
        Assert.AreEqual("malik",circle[1].Contact);
        Assert.AreEqual(before,JsonUtility.ToJson(w));
        w.media.version=3;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void FeedKeepsConfirmedTransferAndBoundedChronology()
    {
        var w=SignedPlayer("ENG");
        w.played=w.pastGames=w.SeasonGames;
        w.seasonsDone=1;
        w.slot=w.played*21+15;
        var club=w.Team(0);
        Assert.True(w.AcceptDeal(w.Season,1));
        var item=w.media.Feed(false).First();
        StringAssert.Contains(w.Team(0),item.Title);
        StringAssert.Contains(club,item.Detail);
        Assert.False(w.AcceptDeal(w.Season,1));
        Assert.AreEqual(1,w.media.stories.Count);
        for(int i=0;i<14;i++)
        {
            w.slot=w.played*21+16;
            w.energy=100; w.fatigue=0;
            var match=w.Kickoff(true);
            match.finished=true;
            w.pledgeId="arc.press";
            w.pledgeTitle="The cut interview";
            w.pledge=new Commitment {choice="Review",target=1,stat="passes",kept="Clip aired"};
            match.completed=2;
            Assert.True(w.Complete(match,nations));
        }
        Assert.AreEqual(12,w.media.stories.Count);
        Assert.AreEqual(6,w.media.reports.Count);
        w=Restore(w);
        Assert.True(w.Upgrade());
        var posts=w.media.Feed(false);
        Assert.AreEqual(18,posts.Count);
        Assert.AreEqual("The cut interview   /   No. 7 delivers",posts[0].Title);
        Assert.AreEqual(w.media.Latest,posts[1].match);
        CollectionAssert.AreEqual(posts.Select(x=>x.Slot).OrderByDescending(x=>x),posts.Select(x=>x.Slot));
    }

    [TestCase(1,0,true)]
    [TestCase(1,1,false)]
    [TestCase(0,0,false)]
    public void PublicGuaranteeRequiresBothGoalAndWin(int goals,int conceded,bool kept)
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=SignedPlayer("MAS");
        w.slot=16;
        var debut=w.Kickoff(true); debut.finished=true;
        Assert.True(w.Complete(debut,nations));
        int attention=w.attention;
        Assert.False(w.Interview(w.slot,PressAnswer.Create,pack.media,true));
        Assert.True(w.Interview(w.slot,PressAnswer.Score,pack.media,true));
        Assert.AreEqual(attention+pack.media.challengeAttention,w.attention);
        Assert.False(w.Interview(w.slot,PressAnswer.Score,pack.media,true));
        w=Restore(w);
        Assert.True(w.Upgrade());
        w.slot+=20; w.reviewed=true; w.selectionMinutes=0;
        Assert.True(w.WatchFromBench(w.slot,nations));
        Assert.True(w.media.standing.challenge);
        w.slot+=20; w.selectionMinutes=90;
        var game=w.Kickoff(true); game.finished=true;
        game.scored=goals; game.goals[0]=1; game.goals[1]=conceded;
        Assert.True(w.Complete(game,nations));
        w=Restore(w);
        Assert.True(w.Upgrade());
        Assert.AreEqual(kept ? pack.media.challengeFans : -pack.media.challengeFans,w.media.standing.support);
        Assert.AreEqual(!kept,w.media.standing.critic);
        StringAssert.Contains("Nia Cross",w.media.Latest.Headline);
        Assert.False(w.media.standing.challenge);
        if(!kept)
        {
            Assert.True(w.RecoveryOpen);
            Assert.True(w.Interview(w.slot,PressAnswer.Create,pack.media));
            w=Restore(w);
            w.slot+=20; w.selectionMinutes=90;
            var response=w.Kickoff(true); response.finished=true; response.completed=pack.media.passTarget;
            Assert.True(w.Complete(response,nations));
            Assert.False(w.media.standing.critic);
            Assert.AreEqual(pack.media.recoveryFans-pack.media.challengeFans,w.media.standing.support);
            StringAssert.Contains("wins back",w.media.Latest.Headline);
        }
        w.slot+=2; w.energy=100;
        var rules=pack.lifestyle;
        var deal=rules.campaigns[0];
        int fee=deal.fee,rev=w.lifeRevision;
        Assert.AreEqual(kept,w.SignCampaign(w.slot,rev,rules,0,null,true));
        if(!kept) return;
        Assert.False(w.SignCampaign(w.slot,rev,rules,0,null,true));
        w=Restore(w);
        Assert.True(w.Upgrade());
        Assert.AreEqual(fee,deal.fee);
        Assert.AreEqual(deal.energy+rules.fanEnergy,w.lifestyle.agreement.energy);
        Assert.AreEqual(deal.attention+rules.fanAttention,w.lifestyle.agreement.attention);
        int credits=w.credits;
        Assert.True(w.FulfilCampaign(w.slot,w.lifeRevision,false));
        Assert.AreEqual(credits+fee+rules.fanPremium,w.credits);
    }

    [TestCase(PressAnswer.Score,1,0)]
    [TestCase(PressAnswer.Score,0,0)]
    [TestCase(PressAnswer.Create,0,3)]
    [TestCase(PressAnswer.Create,0,1)]
    [TestCase(PressAnswer.Decline,0,0)]
    public void MediaPromisesWaitForAnAppearanceAndResolveOnlyOnce(PressAnswer answer,int goals,int passes)
    {
        var rules=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).media;
        var w=SignedPlayer("MAS");
        w.media=null;
        Assert.True(w.Upgrade());
        Assert.False(w.InterviewOpen);
        w.slot=16;
        string rival=w.Team(w.Opponent);
        var first=w.Kickoff(true); first.finished=true;
        Assert.True(w.Complete(first,nations));
        Assert.True(w.InterviewOpen);
        Assert.AreEqual(rival,w.media.Latest.rival);
        int reputation=w.Reputation;
        Assert.False(w.Interview(16,answer,rules));
        Assert.True(w.Interview(17,answer,rules));
        Assert.AreEqual(reputation,w.Reputation);
        Assert.AreEqual(17,w.slot);
        w=Restore(w);
        Assert.True(w.Upgrade());
        Assert.False(w.Interview(17,answer,rules));
        w.slot+=20; w.reviewed=true; w.selectionMinutes=0;
        Assert.True(w.WatchFromBench(w.slot,nations));
        Assert.True(w.media.Latest.bench);
        Assert.False(w.InterviewOpen);
        Assert.Zero(w.media.reputation);
        w=Restore(w);
        w.slot+=20; w.selectionMinutes=90;
        var game=w.Kickoff(true);
        game.finished=true; game.completed=passes; game.scored=game.goals[0]=goals;
        Assert.True(w.Complete(game,nations));
        int expected=answer==PressAnswer.Decline ? 0 : answer==PressAnswer.Score ?
            goals>0 ? rules.goalReward : -rules.goalPenalty :
            passes>=rules.passTarget ? rules.passReward : -rules.passPenalty;
        Assert.AreEqual(expected,w.media.reputation);
        Assert.AreEqual(expected,w.media.Latest.change);
        Assert.AreEqual(expected<0,!string.IsNullOrEmpty(w.crises.press));
        int baseRep=(w.played-w.unusedGames)*2+w.wins+w.goals*3+w.trust;
        Assert.AreEqual(Math.Clamp(baseRep+expected,0,100),w.Reputation);
        Assert.AreEqual((w.Overall*70+w.Reputation*30+50)/100,w.Selection);
        Assert.AreEqual(PressAnswer.Pending,w.media.promise);
        Assert.AreEqual(3,w.media.reports.Count);
        Assert.False(w.Complete(game,nations));
        Assert.AreEqual(expected,w.media.reputation);
        Assert.True(w.Book(w.slot,0));
        Assert.False(w.InterviewOpen);
    }

    [Test]
    public void PressRecordsCupPenaltyResultBeforeTheDrawChanges()
    {
        var w=SignedPlayer("MAS");
        w.national.selected=true;
        w.slot=w.national.nextSlot=7;
        string rival=w.national.Rival;
        var game=w.Kickoff(true);
        game.finished=game.penalties=true;
        game.penGoals[0]=5; game.penGoals[1]=4;
        Assert.True(w.Complete(game,nations));
        Assert.AreEqual(1,w.media.Latest.result);
        Assert.AreEqual(rival,w.media.Latest.rival);
        StringAssert.Contains("pens 5–4",w.media.Latest.score);
        Assert.True(w.InterviewOpen);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ManagedReturnSurvivesReloadAndClearsAfterFirstAppearance(bool cup)
    {
        var w=SignedPlayer("MAS");
        w.played=4; w.slot=3*21+17;
        Assert.True(w.Book(w.slot,0));
        for(int i=0;i<6;i++)
        {
            Assert.True(w.Resting);
            Assert.Zero(w.Recommended);
            Assert.False(w.Available(2));
            Assert.True(w.Book(w.slot,w.Period==2 ? 11 : 0));
            w=Restore(w);
        }
        Assert.False(w.Resting);
        Assert.True(w.ReturnDue);
        Assert.False(w.Book(w.slot,w.Duty));
        Assert.True(w.Preview(1).managedReturn);
        Assert.True(w.ReturnDue);
        Assert.True(w.Book(w.slot,1));
        if(cup)
        {
            w.national.selected=true;
            w.national.nextSlot=4*21+7;
        }
        Assert.True(w.FastForward(w.slot));
        Assert.AreEqual(cup,w.International);
        w=Restore(w);
        var game=w.Kickoff(true);
        Assert.AreEqual(30,game.minuteLimit);
        int before=w.energy,load=w.fatigue;
        for(int i=0;i<480000 && !game.finished;i++)
        {
            if(game.interval) game.NextHalf();
            game.Step();
        }
        Assert.True(game.finished);
        Assert.AreEqual(30,game.offMinute);
        Assert.False(game.OnPitch);
        Assert.LessOrEqual(game.subs[0],5);
        Assert.LessOrEqual(game.windows[0],3);
        Assert.True(w.Complete(game,nations));
        Assert.AreEqual(before-15,w.energy);
        Assert.AreEqual(load+10,w.fatigue);
        Assert.False(w.managedReturn);
        Assert.False(w.Complete(game,nations));
    }

    [Test] public void WeeklyFocusIsPreviewSafeAndReducedSetbacksSkipAssessment()
    {
        var w=SignedPlayer("MAS");
        w.slot=1;
        Assert.AreEqual(6,w.Preview(2).practice[4]);
        Assert.True(w.FocusAvailable);
        Assert.True(w.Book(1,2));
        w=Restore(w);
        Assert.False(w.FocusAvailable);
        Assert.True(w.Book(2,11));
        Assert.True(w.Book(3,1));
        Assert.True(w.Book(4,2));
        Assert.AreEqual(10,w.practice[4]);
        w.reducedSetbacks=true; w.played=4; w.slot=80;
        Assert.True(w.Book(80,0));
        Assert.False(w.Resting);
        Assert.True(w.FocusAvailable);
    }

    [TestCase("SGP",14)]
    [TestCase("MAS",22)]
    [TestCase("FRA",34)]
    [TestCase("JPN",38)]
    [TestCase("ENG",46)]
    public void EqualLeaguePerformanceEarnsEqualMatchPractice(string code,int games)
    {
        var w=SignedPlayer(code);
        Assert.AreEqual(games,w.SeasonGames);
        for(int i=0;i<games;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var g=w.Kickoff(true);
            Assert.False(g.knockout);
            g.finished=true; g.goals[0]=g.scored=1;
            Assert.True(w.Complete(g,nations));
            if(i==2) w=Restore(w);
        }
        Assert.AreEqual(6,w.media.reports.Count);
        Assert.AreEqual(0,w.media.reputation);
        Assert.AreEqual(51,w.ratings[4]);
        Assert.AreEqual(8,w.practice[4]);
        Assert.AreEqual(1,w.honours.Count);
    }

    [Test] public void EveryCountryOffersThreeDistinctBottomDivisionClubs()
    {
        foreach(var nation in nations)
        {
            var w=Player(); w.offerSeed=7239;
            Assert.True(w.Shortlist(nation));
            var pool=new LeaguePyramid(nation,w.startYear,0).table.Skip(nation.Offset(nation.leagues.Length-1)).Select(t=>t.name);
            Assert.AreEqual(3,w.offers.Length);
            Assert.AreEqual(3,w.offers.Distinct().Count());
            Assert.True(w.offers.All(pool.Contains));
            var saved=Restore(w);
            Assert.True(saved.Shortlist(nation));
            CollectionAssert.AreEqual(w.offers,saved.offers);
            Assert.False(saved.Sign(nations,nation.code,"unlisted"));
            Assert.True(saved.Sign(nations,nation.code,w.offers[2]));
            Assert.False(saved.Sign(nations,nation.code,w.offers[0]));
            Assert.AreEqual(nation.strength-1,saved.division);
            Assert.AreEqual(nation.code,saved.national.country);
            Assert.AreEqual(w.offers[2],Restore(saved).Team(0));
        }
    }

    [Test] public void SignedClubMovesAcrossTiersWithoutLosingIdentity()
    {
        var w=Player(); w.offerSeed=872101;
        w.Shortlist(nations.Single(n=>n.code=="ENG"));
        string club=w.offers[0];
        Assert.True(w.Sign(nations,"ENG",club));
        foreach(int target in new[]{1,0,1,2})
        {
            bool win=w.division>target;
            int games=w.SeasonGames;
            for(int i=0;i<games;i++)
            {
                w.slot=w.played*21+16;
                var game=w.Kickoff(true);
                Assert.AreEqual(club,game.squad[0].team);
                Assert.AreEqual(w.Team(w.Opponent),game.squad[11].team);
                Assert.AreNotEqual(game.TeamCode(0),game.TeamCode(1));
                game.goals[win ? 0 : 1]=10;
                game.finished=true;
                Assert.True(w.Complete(game));
            }
            w=Restore(w);
            Assert.AreEqual(target,w.division);
            Assert.AreEqual(club,w.Team(0));
            Assert.AreEqual(68,w.roster.Distinct().Count());
        }
    }

    [Test] public void EveryDivisionHasOneHomeAndOneAwayAgainstEachOpponent()
    {
        foreach(int count in nations.SelectMany(n=>n.sizes).Concat(new[]{9,13}))
        {
            var seen=new bool[count,count];
            int games=2*(count-1);
            for(int day=0;day<AcademyWeek.CalendarDay(games,count);day++)
            {
                var busy=new bool[count];
                for(int pair=0;pair<(count+1)/2;pair++)
                {
                    int home=AcademyWeek.Club(day,pair,false,count);
                    int away=AcademyWeek.Club(day,pair,true,count);
                    if(home>=count || away>=count) continue;
                    Assert.False(busy[home] || busy[away] || seen[home,away]);
                    seen[home,away]=busy[home]=busy[away]=true;
                }
                Assert.AreEqual(count-count%2,busy.Count(b=>b));
            }
            for(int a=0;a<count;a++)
            for(int b=0;b<count;b++) Assert.AreEqual(a!=b,seen[a,b]);
        }
    }

    [TestCase("ENG",46)]
    [TestCase("MAS",22)]
    [TestCase("GER",38)]
    public void SignedCalendarSurvivesReloadAndEndsOnlyAfterBothLegs(string code,int games)
    {
        var w=Player(1); w.offerSeed=872101;
        w.Shortlist(nations.Single(n=>n.code==code));
        Assert.True(w.Sign(nations,code,w.offers[0]));
        Assert.AreEqual(games,w.SeasonGames);
        var venues=new System.Collections.Generic.HashSet<string>();
        for(int i=0;i<games;i++)
        {
            Assert.True(w.FastForward(w.slot));
            Assert.AreEqual(2026,w.Year);
            Assert.AreEqual(i,w.Round);
            Assert.Zero(w.honours.Count);
            var g=w.Kickoff(true);
            Assert.AreEqual(w.Away,g.awayFixture);
            Assert.True(venues.Add(g.squad[11].team+g.awayFixture));
            g.finished=true; g.goals[0]=5;
            Assert.True(w.Complete(g,nations));
            if(i+1==games/2) w=Restore(w);
        }
        Assert.AreEqual(games,w.honours.Single().games);
        Assert.AreEqual(2027,w.Year);
        Assert.Zero(w.Round);
        Assert.AreEqual(w.Teams,w.points.Length);
        Assert.AreEqual(w.Teams,w.Standings().Length);
    }

    [Test] public void InternationalCallUpsFollowTwoPromotionsAndAChangeOfSeasonLength()
    {
        var w=Player(99); w.offerSeed=872101;
        w.Shortlist(nations.Single(n=>n.code=="ENG"));
        Assert.True(w.Sign(nations,"ENG",w.offers[0]));
        for(int i=0;i<100 && w.Season<3;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var g=w.Kickoff(true);
            g.finished=true; g.goals[0]=3;
            Assert.True(w.Complete(g,nations));
        }
        Assert.AreEqual(92,w.played);
        Assert.AreEqual(38,w.SeasonGames);
        Assert.AreEqual(2028,w.Year);
        for(int i=0;i<2;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var g=w.Kickoff(true);
            g.finished=true;
            Assert.True(w.Complete(g,nations));
        }
        Assert.True(w.FastForward(w.slot));
        Assert.True(w.International);
        Assert.True(w.national.Global);
        Assert.AreEqual(3,w.Week);
        Assert.AreEqual(2,w.Round);
    }

    [Test] public void AllNationsHaveDistinctLeaguesAndPromotion()
    {
        Assert.AreEqual(64,nations.Select(n=>n.code).Distinct().Count());
        Assert.AreEqual(102,nations.SelectMany(n=>n.leagues).Distinct().Count());
        Assert.AreEqual(1,nations.Single(n=>n.code=="MAS").leagues.Length);
        foreach(var n in nations)
        {
            Assert.AreEqual(n.strength,n.leagues.Length);
            var final=new LeaguePyramid(n,2026,n.Games(0)).table;
            var next=new LeaguePyramid(n,2027,0).table;
            Assert.AreEqual(final.Length,next.Select(t=>t.name).Distinct().Count());
            Assert.AreEqual(final.Sum(t=>t.goals),final.Sum(t=>t.against));
            for(int tier=1;tier<n.leagues.Length;tier++)
            {
                int i=n.Offset(tier);
                Assert.True(next.Skip(n.Offset(tier-1)).Take(n.Count(tier-1)).Any(t=>t.name==final[i].name));
                Assert.True(next.Skip(i).Take(n.Count(tier)).Any(t=>t.name==final[i-1].name));
            }
        }
    }

    [Test] public void AbilityReputationAndNationMatter()
    {
        bool Pick(int ability,int wins,string code)
        {
            var w=Player(ability); w.wins=wins; w.played=6;
            Assert.True(w.Register(nations,code));
            Assert.False(w.Register(nations,"ARG"));
            w.slot=w.national.nextSlot-8;
            Assert.True(w.Book(w.slot,0));
            return Restore(w).national.selected;
        }
        Assert.False(Pick(67,0,"MAS"));
        Assert.True(Pick(67,6,"MAS"));
        Assert.True(Pick(80,0,"MAS"));
        Assert.False(Pick(80,0,"ENG"));
    }

    [Test] public void CupsDoNotConsumeClubFixtures()
    {
        var w=Player(90);
        Assert.True(w.Register(nations,"MAS"));
        for(int cup=0;cup<2;cup++)
        {
            int rounds=cup==0 ? 4 : 6;
            Assert.AreEqual(cup==1,w.national.Global);
            for(int i=0;i<rounds;i++)
            {
                w.slot=w.national.nextSlot-8;
                Assert.True(w.Book(w.slot,0));
                w=Restore(w);
                Assert.True(w.FastForward(w.slot));
                Assert.True(w.International);
                var match=w.Kickoff(true);
                Assert.AreEqual(w.national.Rival,match.squad[11].team);
                match.goals[0]=1; match.finished=true;
                Assert.True(w.Complete(match));
                Assert.False(w.Complete(match));
                Assert.Zero(w.played);
                Assert.AreEqual(0,w.points.Sum());
            }
            Assert.AreEqual(cup+1,w.national.trophies);
        }
        Assert.AreEqual(10,w.national.caps);
    }

    [Test] public void AdvanceFromOpeningWeekToMalaysiaDebut()
    {
        var w=Player(69);
        Assert.True(w.Register(nations,"MAS"));
        for(int i=0;i<6;i++)
        {
            Assert.True(w.FastForward(w.slot));
            Assert.False(w.International);
            var club=w.Kickoff(true);
            club.finished=true;
            Assert.True(w.Complete(club));
        }
        Assert.True(w.FastForward(w.slot));
        Assert.True(w.International);
        var game=Restore(w).Kickoff(true);
        game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
        for(int i=0;i<480000 && !game.finished;i++)
        {
            if(game.interval) game.NextHalf();
            game.Step();
        }
        Assert.True(w.Complete(game));
        Assert.AreEqual(1,w.national.caps);
        Assert.AreEqual(6,w.played);
        Assert.True(w.FastForward(w.slot));
        Assert.False(w.International);
        Assert.AreEqual(7,w.Week);
    }

    [Test] public void DrawGoesToShootoutAndSettlesOnce()
    {
        var w=Player(90);
        w.Register(nations,"MAS");
        w.slot=w.national.nextSlot-8;
        w.Book(w.slot,0); w.FastForward(w.slot);
        var g=w.Kickoff(true);
        g.period=2; g.periodTick=FullMatch.Half+3600; g.added=3600;
        g.Step();
        Assert.True(g.penalties);
        for(int i=0;i<30000 && !g.finished;i++) g.Step();
        Assert.True(g.finished);
        Assert.AreNotEqual(g.penGoals[0],g.penGoals[1]);
        string stage=w.national.Stage;
        Assert.True(w.Complete(g));
        Assert.AreEqual(1,w.national.caps);
        var debut=w.media.Feed(false).First();
        Assert.AreEqual(FeedTopic.International,debut.story.topic);
        StringAssert.Contains(stage,debut.Detail);
        StringAssert.Contains(w.national.lastScore,debut.Detail);
    }
}
