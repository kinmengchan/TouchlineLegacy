using System;
using NUnit.Framework;
using UnityEngine;
using Touchline.Domain;

public class CareerHonoursTests
{
    static AcademyCatalogue Pack() => JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
    [Test]
    public void ExhibitionPlansFollowTheClubCatalogue()
    {
        var clubs=Pack().clubs;
        var g=FullMatch.Start(872101);
        for(int i=0;i<2;i++)
            Assert.AreEqual(ClubPlan.From(clubs[i]),g.PlanFor(i));
        foreach(var club in clubs)
            Assert.IsNotEmpty(club.pattern);
    }

    [TestCase(PressAnswer.Decline,"P")]
    [TestCase(PressAnswer.Create,"T")]
    [TestCase(PressAnswer.Score,"S")]
    public void InterviewsShapeIdentityOncePerAppearance(PressAnswer answer,string code)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        for(int i=0;i<pack.personality.threshold;i++)
        {
            w.energy=100; w.fatigue=0;
            RoomMatch(w,4,true);
            Assert.IsNull(w.personality.Lead(pack.personality));
            Assert.True(w.Interview(w.slot,answer,pack.media));
            Assert.False(w.Interview(w.slot,answer,pack.media));
        }
        var copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(copy.Upgrade());
        Assert.AreEqual(code,copy.personality.Lead(pack.personality).code);
    }

    [Test]
    public void OnlyPublishedRepliesCountAndOldChoicesFade()
    {
        var pack=Pack();
        var w=Sign(pack);
        var rules=pack.personality;
        var post=w.PhoneFeed(false)[0];
        var people=FamilyCity().rules;
        w.personality.history="RR";
        w.PreviewReply(post,TerraceChoice.Challenge,pack.terrace,people);
        Assert.AreEqual("RR",w.personality.history);
        Assert.True(w.Respond(w.slot,w.lifeRevision,post,TerraceChoice.Challenge,pack.terrace,people));
        Assert.AreEqual("R",w.personality.Lead(rules).code);
        w.personality.history="RRRTTT";
        Assert.IsNull(w.personality.Lead(rules));
        w.personality.history="RRRRRTTTT";
        Assert.IsNull(w.personality.Lead(rules));
        w.personality.history+="T";
        Assert.AreEqual("T",w.personality.Lead(rules).code);
        w.personality=default;
        Assert.True(w.Upgrade());
        Assert.IsNull(w.personality.Lead(rules));
        w.personality.history="X";
        Assert.False(w.Upgrade());
        w.personality.history="";
        w.personality.version=2;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void PersonalityVisitUsesOneRealAfternoonAndOneBondPerSeason()
    {
        var pack=Pack();
        var rules=pack.personality;
        foreach(var path in rules.paths)
        {
            var w=Sign(pack);
            w.personality.history=new string(path.code[0],rules.threshold);
            Assert.False(w.PersonalityReady(rules));
            w.slot=1;
            var preview=w.Preview(path.session);
            int revision=w.lifeRevision,bond=w.city.Find(path.person).teamBond;
            Assert.False(w.MeetContact(1,revision+1,path.code,rules));
            Assert.False(w.MeetContact(1,revision,"?",rules));
            Assert.True(w.MeetContact(1,revision,path.code,rules));
            Assert.AreEqual(2,w.slot);
            Assert.AreEqual(preview.energy,w.energy);
            Assert.AreEqual(bond+1,w.city.Find(path.person).teamBond);
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            w.slot=4;
            w.personality.history=path.code=="P" ? "TTT" : "PPP";
            Assert.False(w.PersonalityReady(rules));
            w.seasonsDone++;
            Assert.True(w.PersonalityReady(rules));
        }
    }

    [Test]
    public void ManagerFitRewardsKeepingYourWordAndBidsRespectWageLimits()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.played=w.SeasonGames/2;
        w.slot=w.played*21;
        var baseline=pack.lifestyle.transfers;
        var favourite=w.ManagerPreference(pack.personality);
        Assert.AreEqual(baseline.keptTrust,w.ManagerTerms(pack).keptTrust);
        foreach(var path in pack.personality.paths)
        {
            w.personality.history=new string(path.code[0],3);
            var terms=w.ManagerTerms(pack);
            Assert.AreEqual(baseline.keptTrust+(path==favourite ? pack.personality.managerTrust : 0),terms.keptTrust);
            Assert.AreEqual(baseline.renewalPremium+path.renewal,terms.renewalPremium);
            var bid=w.RivalPreview(terms);
            Assert.AreEqual(Math.Min(bid.room,w.Choices()[1].bonus+baseline.bidPremium+path.bid),bid.bonus);
        }
        w.personality.history=new string(favourite.code[0],3);
        Assert.True(w.AnswerManager(w.slot,w.lifeRevision,true,w.ManagerTerms(pack)));
        w.personality.history="PPPTTT";
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(favourite.code,w.ManagerPreference(pack.personality).code);
        Assert.AreEqual(baseline.keptTrust+pack.personality.managerTrust,w.saga.terms.keptTrust);
        Assert.AreEqual(baseline.keptTrust,w.ManagerTerms(pack).keptTrust);
    }

    [Test]
    public void CampaignOfferRespectsReputationAndLocksFeeWithoutEditingCatalogue()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.slot=1;
        var original=pack.lifestyle.campaigns[1];
        int fee=original.fee;
        w.personality.history="SSS";
        w.lifestyle.jobs=original.requiredJobs-1;
        Assert.False(w.SignCampaign(1,w.lifeRevision,pack.lifestyle,1,pack.personality));
        w.trust=original.reputation;
        Assert.False(w.CanSignCampaign(original));
        Assert.True(w.SignCampaign(1,w.lifeRevision,pack.lifestyle,1,pack.personality));
        int locked=fee+w.personality.Lead(pack.personality).feeBoost;
        Assert.AreEqual(fee,original.fee);
        w.personality.history="TTT";
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(locked,w.lifestyle.agreement.fee);
        int before=w.credits;
        Assert.True(w.FulfilCampaign(1,w.lifeRevision,false));
        Assert.AreEqual(before+locked,w.credits);
        Assert.False(w.SignCampaign(w.slot,w.lifeRevision,pack.lifestyle,0,pack.personality));
    }

    [Test]
    public void RivalChallengeKeepsHigherTargetEvenWhenNextChoiceChangesIdentity()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        RoomMatch(w,win:true);
        w.personality.history="RRR";
        var r=w.RoomTerms(pack);
        Assert.Greater(r.passTarget,pack.squadLife.passTarget);
        Assert.Greater(r.bondLoss,pack.squadLife.bondLoss);
        Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,w.RoomTopic(r),r,false));
        w.personality.history="TTT";
        Assert.Greater(w.RoomTerms(pack).bondGain,pack.squadLife.bondGain);
        Assert.AreEqual(pack.squadLife.passTarget,w.RoomTerms(pack).passTarget);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        RoomMatch(w,pack.squadLife.passTarget,true);
        StringAssert.Contains("of "+r.passTarget+" passes",w.room.report);
    }

    static AcademyWeek LeaveFirstClub(AcademyCatalogue pack,bool promised,bool loan=false)
    {
        var w=Sign(pack);
        w.seasonsDone=1;
        w.pastGames=w.played=w.SeasonGames;
        w.slot=w.played*21+1;
        if(promised) Assert.True(w.AnswerManager(w.slot,w.lifeRevision,true,pack.lifestyle.transfers));
        Assert.True(w.AcceptDeal(w.Season,loan ? 2 : 1));
        return w;
    }

    [TestCase(false,1)]
    [TestCase(true,2)]
    public void SharesRepairTheActualDepartureAndUnlockALaterHomecoming(bool promised,int visits)
    {
        var pack=Pack();
        var w=LeaveFirstClub(pack,promised);
        var club=w.journey.firstClub;
        Assert.AreEqual(w.formerClub,club);
        for(int i=visits;i>0;i--)
        {
            Assert.True(w.SignCampaign(w.slot,w.lifeRevision,pack.lifestyle,0));
            Assert.AreEqual(1-i,w.PreviewCampaign(true).SupporterMemory(club));
            Assert.AreEqual(-i,w.SupporterMemory(club));
            Assert.False(w.journey.invited);
            Assert.True(w.FulfilCampaign(w.slot,w.lifeRevision,true));
            w.slot+=20;
        }
        Assert.True(w.journey.invited);
        Assert.IsNull(w.Homecoming());
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.seasonsDone++;
        w.pastGames=w.played+=w.SeasonGames;
        w.slot=w.played*21+1;
        Assert.AreEqual(club,w.Homecoming().club);
        Assert.False(w.SignHomecoming(w.slot,w.lifeRevision-1,club));
        Assert.True(w.SignHomecoming(w.slot,w.lifeRevision,club));
        Assert.AreEqual(club,w.Team(0));
        Assert.AreEqual(0,w.weeklyBonus);
        Assert.IsNull(w.Homecoming());
        Assert.False(w.Window);
        Assert.True(w.Upgrade());
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ReunionFollowsAnActualFixtureAndTheSameShirtHolder(bool friendly)
    {
        var pack=Pack();
        var w=LeaveFirstClub(pack,false);
        Assert.False(w.TunnelOpen);
        int opponent=Array.IndexOf(w.roster,w.journey.firstClub)-w.Offset(w.division);
        w.played=w.pastGames+opponent-1;
        Assert.AreEqual(w.journey.firstClub,w.Team(w.Opponent));
        RoomMatch(w,4,true);
        Assert.True(w.TunnelOpen);
        var next=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        next.seasonsDone+=LeagueHistory.SquadSize;
        Assert.False(next.TunnelOpen);
        Assert.True(w.AnswerReunion(w.slot,w.lifeRevision,friendly,pack.squadLife));
        Assert.AreEqual(friendly ? 0 : 1,w.continuity.Recall("race/"+w.journey.partner));
        Assert.False(w.AnswerReunion(w.slot,w.lifeRevision,!friendly,pack.squadLife));
    }

    [Test]
    public void CoachFarewellIsOncePerChangeAndLoansDoNotCreateDepartures()
    {
        var pack=Pack();
        var w=LeaveFirstClub(pack,false,true);
        Assert.False(w.CommunityReturn);
        Assert.AreEqual(0,w.journey.departure);
        w.journey=default;
        Assert.True(w.Upgrade());
        Assert.IsTrue(string.IsNullOrEmpty(w.journey.firstClub));
        w.newManagerYear=w.Year;
        int trust=w.trust;
        Assert.True(w.TrainAfterDeparture(w.slot,w.lifeRevision,true,pack.squadLife));
        Assert.AreEqual(trust+pack.squadLife.coachGain,w.trust);
        w.slot+=2;
        Assert.False(w.TrainAfterDeparture(w.slot,w.lifeRevision,false,pack.squadLife));
        w.journey.version=2;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void RealSeasonRolloversProduceTheFirstManagerDeparture()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        var club=w.Team(0);
        int first=LeagueHistory.CoachSince(club,w.Year);
        while(LeagueHistory.CoachSince(club,w.Year)==first)
        {
            Assert.Less(w.Season,6);
            Assert.False(w.CoachFarewell);
            while(!w.Matchday)
                Assert.True(w.Book(w.slot,w.ReturnDue ? 1 : w.Available(0) ? 0 : 1));
            if(w.Reserve) Assert.True(w.WatchFromBench(w.slot,pack.nations));
            else
            {
                var match=w.Kickoff(true);
                match.finished=true;
                match.goals[0]=1;
                Assert.True(w.Complete(match,pack.nations));
            }
        }
        Assert.True(w.CoachFarewell);
        StringAssert.Contains("The manager left "+club,w.journey.history);
        while(w.Period!=1) Assert.True(w.Book(w.slot,w.Available(0) ? 0 : 1));
        Assert.True(w.TrainAfterDeparture(w.slot,w.lifeRevision,false,pack.squadLife));
        Assert.False(w.CoachFarewell);
    }

    [Test]
    public void SummerExchangesAreStableAcrossTableOrderAndKeepEachPlayerUnique()
    {
        var pack=Pack();
        var w=Sign(pack);
        var clubs=(string[])w.roster.Clone();
        Array.Reverse(clubs);
        int moves=0,prospects=0,veterans=0;
        for(int year=2026;year<2046;year++)
        {
            var a=new WorldSquads("ENG",w.roster,year,2026,pack.worldPlayers);
            var b=new WorldSquads("ENG",clubs,year,2026,pack.worldPlayers);
            var next=new WorldSquads("ENG",clubs,year+1,2026,pack.worldPlayers);
            var ids=new System.Collections.Generic.HashSet<string>();
            CollectionAssert.AreEqual(a.moves,b.moves);
            foreach(var club in clubs)
            for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
            {
                var player=a.Player(club,shirt);
                Assert.True(ids.Add(player.id));
                Assert.AreEqual(player.id,b.Player(club,shirt).id);
                Assert.AreEqual(shirt,LeagueHistory.Shirt(club,LeagueHistory.Intake(club,year,shirt)));
                var later=next.Player(club,shirt);
                if(player.origin!=club) moves++;
                if(player.prospect) prospects++;
                if(player.veteran) veterans++;
                if(player.id==later.id)
                {
                    Assert.AreEqual(player.age+1,later.age);
                    Assert.AreEqual(player.potential,later.potential);
                    if(player.veteran) Assert.Less(later.overall,player.overall);
                    if(player.prospect && later.age<pack.worldPlayers.academyAge+pack.worldPlayers.tradeAfter)
                        Assert.Greater(later.overall,player.overall);
                }
            }
        }
        Assert.Greater(moves,0);
        Assert.Greater(prospects,0);
        Assert.Greater(veterans,0);
    }

    [Test]
    public void ClubRehearsalsUseTheSameReadWindowAsTraining()
    {
        var w=Sign(Pack());
        w.slot=16;
        w.chemistry=60;
        Assert.AreEqual(0,w.Kickoff(false).partnerReadV1);
        w.pairPractice=3;
        Assert.AreEqual(5,w.Kickoff(false).partnerReadV1);
    }

    [Test]
    public void GeneratedTeamKeepsIndividualSkillsAfterDefaultRosterLoad()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.slot=16;
        var g=w.Kickoff(false,pack.nations);
        var saved=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(g));
        for(int id=1;id<=22;id++) saved.SetFallbackProfile(id,new int[24]);
        CollectionAssert.AreEqual(g.pace,saved.pace);
        CollectionAssert.AreEqual(g.keeperRatings,saved.keeperRatings);
        CollectionAssert.AreEqual(g.strengthV1,saved.strengthV1);
        Assert.True(Array.Exists(g.keeperStyleV1,v=>v!=0));
        Assert.AreNotEqual(0,g.passingV1[19]);
        int actor=20;
        saved.SetSquadProfile(29,g.footballers[actor-1],g.pace[actor-1],
            w.ActiveSquads.Player(w.Team(w.Opponent),9).style,pack.worldPlayers.styleBonus);
        Assert.AreEqual(g.strengthV1[19],saved.strengthV1[28]);
        Assert.AreEqual(g.finishingV1[19],saved.finishingV1[28]);
    }

    [Test]
    public void NationalTeamsUseTheirOwnProfilesWhenWorldIsEnabled()
    {
        var pack=Pack();
        var w=new AcademyWeek {ratings=new int[24]};
        w.EnableWorld(pack.worldPlayers);
        Assert.True(w.Register(pack.nations,"MAS"));
        w.national.draw=new[]{"MAS","JPN"};
        w.national.selected=true; w.slot=w.national.nextSlot;
        var g=w.Kickoff(true,pack.nations);
        Assert.AreEqual("national/MAS/9",g.footballers[8]);
        Assert.AreEqual("national/JPN/9",g.footballers[19]);
        Assert.IsNull(g.footballers[6]);
        CollectionAssert.AreEqual(g.keeperStyleV1,w.Kickoff(true,pack.nations).keeperStyleV1);
    }

    [Test]
    public void LeagueOpponentsRememberResultsAndRegistrationsSurviveReload()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.reducedSetbacks=true;
        w.slot=16;
        string club=w.Team(w.Opponent);
        var nine=w.ActiveSquads.Player(club,9);
        var match=w.Kickoff(true);
        Assert.AreEqual(9,match.legacyFaces[8]);
        Assert.AreEqual(20,match.legacyFaces[19]);
        Assert.AreEqual(nine.id,match.footballers[19]);
        Assert.AreEqual(nine.overall,match.pace[19]);
        Assert.AreEqual(nine.overall,match.throughPassingV1[19]);
        StringAssert.EndsWith(match.themV1.Label,w.ActiveSquads.Coach(club));
        Assert.AreEqual(w.ActiveSquads.MatchPlan(club),match.themV1.coach);
        Assert.AreEqual(w.ActiveSquads.MatchPlan(w.Team(0)),match.usV1.coach);
        for(int k=0;k<4;k++)
        {
            Assert.AreEqual(w.ActiveSquads.Player(club,1).overall,match.keeperRatings[4+k]);
            Assert.AreEqual(w.ActiveSquads.Player(w.Team(0),1).overall,match.keeperRatings[k]);
        }
        Assert.AreEqual(w.ActiveSquads.Player(club,16).id,match.footballers[31]);
        Assert.True(string.IsNullOrEmpty(match.footballers[6]));
        var saved=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(match));
        saved.finished=true;
        saved.goals[0]=2;
        saved.assistsV1=saved.createdShotsV1=saved.completed=1;
        Assert.True(w.Complete(saved));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(1,w.campaign.assistsV1);
        Assert.Zero(w.campaign.internationalAssistsV1);
        Assert.AreEqual(1,w.PreviousMeeting(nine.id).games);
        w.played=w.Teams-1;
        Assert.AreEqual(club,w.Team(w.Opponent));
        StringAssert.Contains("0–2",w.RematchLine());
        w.seasonsDone+=LeagueHistory.SquadSize;
        Assert.IsNull(w.RematchLine());
        w.worldVersion=99;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void GlobalBallotUsesScoutedStartersAndKeepsTheSameSeedAfterReload()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        var award=new SeasonRecord {year=w.Year,club=w.Team(0)};
        award.Vote(w,pack.nations);
        var entries=new System.Collections.Generic.HashSet<string>();
        foreach(var nation in pack.nations)
        {
            var league=new LeaguePyramid(nation,w.Year,w.SeasonGames,w);
            for(int i=0;i<league.Count(0);i++)
            {
                string club=league.table[i].name;
                var player=league.squads.Standout(club,nation.code==w.national.country && club==w.Team(0));
                entries.Add(player.name+" · "+nation.code+" / "+club);
            }
        }
        foreach(string line in award.ballot)
            Assert.True(System.Linq.Enumerable.Any(entries,entry=>line.Contains(entry)),line);
        var copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(copy.Upgrade());
        string[] original=award.ballot;
        award.Vote(copy,pack.nations);
        CollectionAssert.AreEqual(original,award.ballot);
    }

    static AcademyWeek MarketWindow(AcademyCatalogue pack)
    {
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.EnableMarket(pack.market);
        w.seasonsDone=2;
        w.pastGames=w.played=w.SeasonGames*2;
        w.slot=w.played*21+1;
        w.reducedSetbacks=true;
        Array.Fill(w.ratings,68);
        return w;
    }

    [TestCase(OverseasTerms.Salary)]
    [TestCase(OverseasTerms.Release)]
    [TestCase(OverseasTerms.Loan)]
    public void OverseasRegistrationPreservesPassportAndBooksOnlyClubMoney(OverseasTerms choice)
    {
        var pack=Pack();
        var w=MarketWindow(pack);
        string home=w.Team(0);
        int cash=w.credits;
        var offer=w.OverseasOffer(pack.nations,choice);
        Assert.NotNull(offer);
        Assert.AreNotEqual("ENG",offer.destination.code);
        int funds=w.TransferFunds(offer.destination.code,offer.club);
        int seller=w.TransferFunds("ENG",home);
        Assert.False(w.SignOverseas(w.slot,w.lifeRevision-1,pack.nations,choice,offer));
        Assert.True(w.SignOverseas(w.slot,w.lifeRevision,pack.nations,choice,offer));
        Assert.False(w.SignOverseas(w.slot,w.lifeRevision,pack.nations,choice,offer));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(cash,w.credits);
        Assert.AreEqual(seller+offer.fee,w.TransferFunds("ENG",home));
        Assert.AreEqual(funds-offer.fee,w.TransferFunds(w.ClubCountry,offer.club));
        Assert.AreEqual(offer.destination.code,w.ClubCountry);
        Assert.AreEqual("ENG",w.national.country);
        Assert.AreEqual(offer.club,w.Team(0));
        Assert.AreEqual(offer.destination.Games(offer.tier),w.SeasonGames);
        Assert.AreEqual(w.ClubCountry,w.ActiveSquads.country);
        Assert.AreEqual(offer.bonus,w.weeklyBonus);
        if(choice==OverseasTerms.Loan)
        {
            Assert.AreEqual(home,w.loanParent);
            int season=w.Season;
            while(w.Season==season)
            {
                while(!w.Matchday) Assert.True(w.Book(w.slot,w.ReturnDue ? 1 : w.Available(0) ? 0 : 1));
                if(w.Reserve) Assert.True(w.WatchFromBench(w.slot,pack.nations));
                else
                {
                    var game=w.Kickoff(true);
                    game.finished=true;
                    game.goals[0]=1;
                    Assert.True(w.Complete(game,pack.nations));
                }
            }
            Assert.AreEqual("ENG",w.ClubCountry);
            Assert.AreEqual(home,w.Team(0));
            Assert.AreEqual(w.Teams,w.points.Length);
            Assert.True(w.Upgrade());
        }
        else
        {
            w.played=w.pastGames+w.SeasonGames/2;
            w.slot=w.played*21;
            int fee=w.Choices()[1].fee;
            if(choice==OverseasTerms.Release) Assert.Less(fee,w.Valuation);
            else Assert.AreEqual(w.Valuation,fee);
            Assert.True(w.AcceptDeal(w.Season,1));
            Assert.AreEqual(fee,w.pendingDeal.fee);
            Assert.AreEqual(funds-offer.fee,w.TransferFunds(w.ClubCountry,offer.club));
        }
    }

    [Test]
    public void DeadlineChangesQuotesAndBlockedRegistrationLeavesThePlayerInPlace()
    {
        var pack=Pack();
        var w=MarketWindow(pack);
        var early=w.OverseasOffer(pack.nations,OverseasTerms.Release);
        w.slot=w.played*21+15;
        Assert.True(w.DeadlineDay);
        var late=w.OverseasOffer(pack.nations,OverseasTerms.Release);
        Assert.AreNotEqual(early.club,late.club);
        Assert.False(w.SignOverseas(w.slot,w.lifeRevision,pack.nations,OverseasTerms.Release,early));
        string club=w.Team(0);
        var domestic=w.Choices()[1];
        w.continuity.accounts.Add(new ClubAccount {club=domestic.club,net=-w.TransferFunds(w.ClubCountry,domestic.club)});
        Assert.False(w.AcceptDeal(w.Season,1));
        Assert.AreEqual(club,w.Team(0));
        Assert.True(w.Window);
        w.marketVersion=99;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void BottomFinishCanEndAManagerTenureEarly()
    {
        var pack=Pack();
        var w=MarketWindow(pack);
        string club=w.Team(0);
        if(LeagueHistory.CoachSince(club,w.Year+1)==w.Year+1) w.seasonsDone++;
        int year=w.Year;
        w.played=w.pastGames+w.SeasonGames-1;
        Array.Fill(w.points,40);
        w.points[0]=0;
        RoomMatch(w);
        Assert.AreEqual(year+1,w.ManagerSince(club,w.Year));
        Assert.True(w.ActiveSquads.Dismissed(club));
        Assert.True(w.CoachFarewell);
        StringAssert.Contains("sacked",w.journey.history);
        var copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(copy.Upgrade());
        Assert.AreEqual(w.ActiveSquads.Coach(club),copy.ActiveSquads.Coach(club));
    }

    [Test]
    public void OverseasPlayerCanRepairSupporterTrustAndReturnThroughTheOriginalLeague()
    {
        var pack=Pack();
        var w=MarketWindow(pack);
        var home=w.Team(0);
        w.coachScore=100;
        w.trust=100;
        Array.Fill(w.ratings,95);
        var flexible=w.OverseasOffer(pack.nations,OverseasTerms.Release);
        var salary=w.OverseasOffer(pack.nations,OverseasTerms.Salary);
        Assert.AreEqual(flexible.club,salary.club);
        Assert.Greater(salary.bonus,flexible.bonus);
        Assert.True(w.SignOverseas(w.slot,w.lifeRevision,pack.nations,OverseasTerms.Release,flexible));
        Assert.AreEqual(-1,w.SupporterMemory(home));
        Assert.True(w.SignCampaign(w.slot,w.lifeRevision,pack.lifestyle,0));
        Assert.True(w.FulfilCampaign(w.slot,w.lifeRevision,true));
        Assert.AreEqual(0,w.SupporterMemory(home));
        Assert.True(w.journey.invited);
        Assert.IsNull(w.OverseasOffer(pack.nations,OverseasTerms.Return));
        w.seasonsDone++;
        w.played+=w.SeasonGames;
        w.pastGames=w.played;
        w.slot=w.played*21+1;
        var back=w.OverseasOffer(pack.nations,OverseasTerms.Return);
        Assert.NotNull(back);
        Assert.AreEqual(home,back.club);
        Assert.True(w.SignOverseas(w.slot,w.lifeRevision,pack.nations,OverseasTerms.Return,back));
        Assert.AreEqual(home,w.Team(0));
        Assert.AreEqual("ENG",w.ClubCountry);
        Assert.False(w.journey.invited);
        Assert.True(w.Upgrade());
    }

    [Test]
    public void ShortSeasonChampionQualifiesWithoutCountingCupGamesInTable()
    {
        var pack=Pack();
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24],reducedSetbacks=true};
        w.EnableWorld(pack.worldPlayers);
        w.Shortlist(Array.Find(pack.nations,n=>n.code=="SGP"));
        Assert.True(w.Sign(pack.nations,"SGP",w.offers[0]));
        w.PrepareCups(pack.nations);
        Assert.IsNull(w.continentalCup);
        while(w.Year==2026 && w.slot<400)
        {
            if(!w.Matchday) { Assert.True(w.Book(w.slot,w.Available(0) ? 0 : 1)); continue; }
            w.reviewed=false;
            var game=w.Kickoff(true,pack.nations);
            game.finished=true; game.goals[0]=3; game.completed=10;
            Assert.True(w.Complete(game,pack.nations));
            Assert.False(w.Complete(game,pack.nations));
        }
        Assert.AreEqual(14,w.played);
        Assert.AreEqual(3,w.cupAppearances);
        Assert.AreEqual(1,w.clubTrophies.Count);
        Assert.Zero(w.national.caps);
        w.PrepareCups(pack.nations);
        Assert.True(w.continentalCup.Playing);
        Assert.AreEqual(7,w.continentalCup.dates.Length);
        foreach(var date in w.continentalCup.dates)
        {
            Assert.False(Array.Exists(w.domesticCup.dates,x=>x==date));
            Assert.Less(date,(w.pastGames+w.SeasonGames)*21);
        }
        w.slot=w.continentalCup.Next;
        w.reviewed=false;
        var continental=w.Kickoff(true,pack.nations);
        Assert.False(continental.knockout);
        Assert.True(continental.clubCup);
        Assert.IsNotEmpty(continental.footballers[11]);
    }

    [TestCase(2,true)]
    [TestCase(0,false)]
    public void ReturnLegUsesSavedAggregateAndReversesVenue(int conceded,bool shootout)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.PrepareCups(pack.nations);
        var draw=w.continentalCup=CupDraw.Create("Test Crown",w.Team(0),
            new[]{w.Team(0),"A","B","C"},w.Year,true);
        draw.dates=new[]{1,7,22};
        w.slot=1;
        var first=w.Kickoff(true);
        first.goals[0]=2; first.finished=true;
        Assert.True(w.Complete(first));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot=7;
        var game=w.Kickoff(true);
        Assert.AreEqual(2,game.aggregateLead);
        Assert.AreNotEqual(first.awayFixture,game.awayFixture);
        game.period=2; game.periodTick=FullMatch.Half; game.added=1; game.hold=0;
        game.goals[1]=conceded;
        for(int i=0;i<30000 && !game.finished;i++) game.Step();
        Assert.True(game.finished);
        Assert.AreEqual(shootout,game.penalties);
        Assert.True(w.Complete(game));
        Assert.AreEqual(2,w.continentalCup.Remaining);
        Assert.True(w.media.Latest.score.Contains("agg"));
        Assert.Zero(w.played);
    }

    [Test]
    public void InjuredCupPlayerCanWatchWithoutEarningAppearance()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.PrepareCups(pack.nations);
        var draw=w.domesticCup;
        draw.field=new[]{w.Team(0),w.Team(1)};
        draw.dates=new[]{7};
        w.slot=7; w.returnSlot=10;
        Assert.True(w.CupBench);
        Assert.True(w.WatchFromBench(7,pack.nations));
        Assert.AreEqual(1,draw.Remaining);
        Assert.Zero(w.cupAppearances+w.played+w.lastXp);
    }

    [Test]
    public void AllNationsHaveDistinctCupSlotsOutsideLeagueAndNationalDates()
    {
        var pack=Pack();
        foreach(var country in pack.nations)
        {
            var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            w.Shortlist(country);
            Assert.True(w.Sign(pack.nations,country.code,w.offers[0]));
            w.seasonsDone=2;
            w.pastGames=w.played=2*w.SeasonGames;
            w.slot=w.played*21;
            w.continuity.leagues.Add(new LeagueHistory {country=country.code,nextYear=w.Year,qualifier=w.roster[0]});
            w.PrepareCups(pack.nations);
            Assert.AreEqual(w.roster.Length,w.domesticCup.Remaining);
            var dates=new System.Collections.Generic.HashSet<int>();
            foreach(var draw in new[]{w.domesticCup,w.continentalCup})
            foreach(int date in draw.dates)
            {
                Assert.True(dates.Add(date),country.code);
                int week=date/21-w.pastGames;
                Assert.That(week,Is.InRange(1,w.SeasonGames-1));
                Assert.True(date%21==1 || date%21==7 && (week>=13 || week%2==1));
            }
        }
    }

    [Test]
    public void ByeAndEliminationAdvanceRemoteTiesWithoutMovingLeague()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.PrepareCups(pack.nations);
        var draw=w.domesticCup;
        draw.field=new[]{w.Team(0),w.Team(1),w.Team(2),w.Team(3),w.Team(4)};
        draw.dates=new[]{1,7,13};
        w.slot=1;
        Assert.IsNull(w.CupToday);
        Assert.True(w.FastForward(1));
        Assert.AreEqual(7,w.slot);
        var game=w.Kickoff(true);
        game.finished=true; game.goals[1]=1;
        Assert.True(w.Complete(game));
        Assert.True(w.FastForward(8));
        Assert.AreEqual(16,w.slot);
        Assert.AreEqual(1,draw.Remaining);
        Assert.AreNotEqual(w.Team(0),draw.field[0]);
        Assert.Zero(w.clubTrophies.Count+w.played);
    }

    static AcademyWeek BusySaturday(AcademyCatalogue pack)
    {
        var w=Sign(pack);
        w.PrepareCups(pack.nations);
        w.EnableRotation(pack.rotation);
        w.domesticCup.field=new[]{w.Team(0),w.Team(1)};
        w.domesticCup.dates=new[]{7};
        w.slot=7;
        var cup=w.Kickoff(true);
        cup.finished=true; cup.goals[1]=1;
        Assert.True(w.Complete(cup));
        Assert.True(w.FastForward(w.slot));
        Assert.AreEqual(16,w.slot);
        w.energy=100; w.sharpness=100; w.fatigue=23;
        return w;
    }

    [Test]
    public void SavedCupLoadCapsSaturdayAndActualSubstitutionCostsThirtyMinutes()
    {
        var pack=Pack();
        var w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(BusySaturday(pack)));
        Assert.True(w.Upgrade());
        w.EnableRotation(pack.rotation);
        Assert.AreEqual(90,w.RecentMinutes);
        Assert.AreEqual(60,w.Recommended);
        Assert.AreEqual(pack.rotation.knockPercent,w.KnockChance(60,0));
        Assert.Zero(w.KnockChance(30,10));
        var g=w.Kickoff(true,pack.nations,true);
        g.periodTick=30*60*FullMatch.Hz-1;
        g.Step();
        Assert.False(g.OnPitch);
        Assert.AreEqual(30,g.offMinute);
        g.finished=true;
        Assert.True(w.Complete(g,pack.nations));
        Assert.AreEqual(85,w.energy);
        Assert.AreEqual(33,w.fatigue);
        Assert.AreEqual(120,w.RecentMinutes);
        Assert.True(w.FastForward(w.slot));
        Assert.Zero(w.RecentMinutes);
        Assert.False(w.CanRestFixture);
        Assert.False(w.WatchFromBench(w.slot,pack.nations,true));
    }

    [Test]
    public void VoluntaryRestAdvancesLeagueExactlyOnceWithoutPersonalCredit()
    {
        var pack=Pack();
        var w=BusySaturday(pack);
        int xp=w.xp;
        Assert.False(w.WatchFromBench(16,pack.nations));
        Assert.True(w.WatchFromBench(16,pack.nations,true));
        Assert.False(w.WatchFromBench(16,pack.nations,true));
        Assert.AreEqual(1,w.played);
        Assert.AreEqual(1,w.unusedGames);
        Assert.AreEqual(xp,w.xp);
        Assert.AreEqual(90,w.RecentMinutes);
        Assert.AreEqual(100,w.energy);
        Assert.AreEqual(23,w.fatigue);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void KnockRespectsSettingsAndManagedReturn(bool reduced)
    {
        var pack=Pack();
        pack.rotation.knockPercent=100;
        var w=BusySaturday(pack);
        w.reducedSetbacks=reduced;
        var g=w.Kickoff(true);
        g.offMinute=60; g.finished=true;
        Assert.True(w.Complete(g,pack.nations));
        Assert.AreEqual(!reduced,w.Resting);
        if(reduced) return;
        while(w.Resting) Assert.True(w.Book(w.slot,0));
        Assert.True(w.ReturnDue);
        Assert.True(w.Book(w.slot,1));
        Assert.True(w.FastForward(w.slot));
        Assert.AreEqual(30,w.Kickoff(true).minuteLimit);
    }

    [Test]
    public void MissedInternationalStillResolvesWithoutCap()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableRotation(pack.rotation);
        w.national.selected=true;
        w.slot=w.national.nextSlot;
        w.returnSlot=w.slot+1;
        Assert.True(w.International);
        Assert.True(w.WatchFromBench(w.slot,pack.nations));
        Assert.Zero(w.national.caps+w.played+w.RecentMinutes);
        Assert.False(w.International);
        Assert.True(w.media.Latest.bench);
    }

    [Test]
    public void CongestedSeasonKeepsLeagueAndCupsMovingWithAutomaticRecovery()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.PrepareCups(pack.nations);
        w.EnableRotation(pack.rotation);
        int limited=0,starts=0,rounds=w.SeasonGames;
        while(w.Year==2026 && w.slot<rounds*21)
        {
            if(!w.Matchday) Assert.True(w.FastForward(w.slot));
            if(w.MustWatch) { Assert.True(w.WatchFromBench(w.slot,pack.nations)); continue; }
            var game=w.Kickoff(true,pack.nations);
            if(w.RotationMinutes<90) limited++;
            starts++;
            game.finished=true; game.goals[0]=2; game.completed=10;
            game.offMinute=game.minuteLimit;
            Assert.True(w.Complete(game,pack.nations));
        }
        Assert.AreEqual(rounds,w.played);
        Assert.Greater(limited,0);
        Assert.AreEqual(starts,w.played-w.unusedGames+w.cupAppearances+w.national.caps);
        TestContext.WriteLine($"Starts {starts}, rotation limits {limited}, league bench {w.unusedGames}");
    }

    [Test]
    public void RotationPreservesShirtsAndFiveDistinctSubstitutionsAcrossReload()
    {
        var pack=Pack();
        var w=BusySaturday(pack);
        w.EnableWorld(pack.worldPlayers);
        var game=w.Kickoff(true,pack.nations,true);
        int rotated=w.OutgoingShirt-1;
        Assert.AreEqual(w.IncomingShirt+11,game.squad[rotated].id);
        Assert.AreEqual(w.ActiveSquads.Player(w.Team(0),w.IncomingShirt).id,
            game.footballers[game.squad[rotated].id-1]);
        game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
        var seen=new System.Collections.Generic.HashSet<int>();
        var previous=new int[11];
        void Check()
        {
            for(int i=0;i<11;i++)
            {
                int actor=game.squad[i].id;
                if(previous[i]!=actor) Assert.True(seen.Add(actor),"Reused shirt "+actor);
                previous[i]=actor;
            }
        }
        Check();
        game.periodTick=30*60*FullMatch.Hz-1;
        game.Step(); Check();
        game.interval=true;
        game.NextHalf(); Check();
        foreach(int minute in new[]{15,30})
        {
            game.periodTick=minute*60*FullMatch.Hz-1;
            game.Step(); Check();
        }
        Assert.AreEqual(5,game.subs[0]);
        Assert.AreEqual(16,seen.Count);
        Assert.True(seen.Contains(w.OutgoingShirt));
    }

    [TestCase(10,30)]
    [TestCase(9,0)]
    public void ReserveGetsAChanceAfterRivalPlaysCupAndMustEarnTheNextStart(int passes,int earned)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.EnableRotation(pack.rotation);
        w.PrepareCups(pack.nations);
        w.domesticCup.field=new[]{w.Team(0),w.Team(1)};
        w.domesticCup.dates=new[]{7};
        w.slot=7; w.reviewed=true; w.selectionMinutes=0;
        Assert.True(w.WatchFromBench(7,pack.nations));
        Assert.AreEqual(90,w.WingMinutes);
        Assert.True(w.FastForward(w.slot));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.EnableRotation(pack.rotation);
        Assert.True(w.WingChance);
        Assert.False(w.MustWatch);
        Assert.False(w.WatchFromBench(w.slot,pack.nations));
        var game=w.Kickoff(true,pack.nations);
        Assert.AreEqual(30,game.minuteLimit);
        game.periodTick=30*60*FullMatch.Hz-1; game.Step();
        game.finished=true; game.completed=passes;
        Assert.True(w.Complete(game,pack.nations));
        Assert.AreEqual(earned,w.selectionMinutes);
        Assert.AreEqual(30,w.RecentMinutes);
        Assert.IsNotEmpty(w.wingReport);
        if(earned==0)
        {
            var trained=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(trained.Upgrade());
            trained.EnableRotation(pack.rotation);
            Assert.True(trained.FastForward(trained.slot));
            Assert.AreEqual(30,trained.selectionMinutes);
            Assert.False(trained.MustWatch);
        }
        // Isolate the match outcome from the independent recall earned by club drills.
        while(!w.Matchday) Assert.True(w.Book(w.slot,1));
        Assert.Zero(w.WingMinutes);
        Assert.AreEqual(earned==0,w.MustWatch);
    }

    [TestCase(8)]
    [TestCase(14)]
    public void AbsenceSurvivesMatchReloadAndExpiresForTheSameMember(int shirt)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.EnableRotation(pack.rotation);
        w.slot=16; w.injuredMember=w.SquadMember(shirt); w.fitDay=9;
        var g=w.Kickoff(true,pack.nations);
        if(shirt==8) Assert.AreEqual(8,g.restedActor);
        g=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(g));
        g.interval=true; g.NextHalf();
        foreach(int minute in new[]{15,30})
        {
            g.periodTick=minute*60*FullMatch.Hz-1;
            g.Step();
        }
        Assert.AreEqual(4,g.subs[0]);
        Assert.Zero(g.clubMinutes[shirt]);
        int total=0;
        foreach(int minutes in g.clubMinutes) total+=minutes;
        Assert.AreEqual(990,total);
        g.finished=true;
        Assert.True(w.Complete(g,pack.nations));
        Assert.Zero(w.TeammateMinutes(shirt));
        Assert.AreEqual(4,w.DaysOut(shirt));
        Assert.True(w.FastForward(w.slot));
        Assert.Zero(w.DaysOut(shirt));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void OnlyOverloadedTeammateCanPickUpSeededKnock(bool reduced)
    {
        var pack=Pack();
        pack.rotation.teammatePercent=100;
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.EnableRotation(pack.rotation);
        w.slot=16; w.reducedSetbacks=reduced;
        foreach(int shirt in new[]{8,10})
            w.clubShifts.Add(new AcademyWeek.ClubShift {member=w.SquadMember(shirt),day=2,minutes=90});
        int rested=w.OutgoingShirt,other=rested==8 ? 10 : 8;
        var game=w.Kickoff(true,pack.nations);
        game.finished=true;
        Assert.True(w.Complete(game,pack.nations));
        Assert.AreEqual(90,w.TeammateMinutes(rested));
        Assert.AreEqual(180,w.TeammateMinutes(other));
        Assert.AreEqual(reduced ? 0 : pack.rotation.teammateDays,w.DaysOut(other));
        Assert.Zero(w.DaysOut(rested));
        Assert.False(w.Complete(game,pack.nations));
        Assert.AreEqual(180,w.TeammateMinutes(other));
    }

    [Test]
    public void WingOpeningHonoursClearanceAndFourthAppearanceReview()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableWorld(pack.worldPlayers);
        w.EnableRotation(pack.rotation);
        w.reviewed=true; w.selectionMinutes=0; w.slot=16;
        w.injuredMember=w.SquadMember(14); w.fitDay=7;
        w.returnSlot=16;
        Assert.True(w.MustWatch);
        Assert.False(w.WingChance);
        w.returnSlot=0;
        Assert.True(w.WingChance);
        w.reviewCount=3;
        w.reviewForm=w.reviewRole=270;
        var game=w.Kickoff(true,pack.nations);
        game.completed=10; game.finished=true; game.offMinute=30;
        Assert.True(w.Complete(game,pack.nations));
        Assert.Zero(w.reviewCount);
        Assert.AreEqual(90,w.selectionMinutes);
        StringAssert.Contains("review",w.wingReport);
    }

    [TestCase(true,4)]
    [TestCase(true,3)]
    [TestCase(false,0)]
    public void BreakthroughReplyIsPrivateAndTheCoachWaitsForAnAppearance(bool promise,int passes)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.EnableRotation(pack.rotation);
        w.EnableWorld(pack.worldPlayers);
        w.slot=16;
        var game=w.Kickoff(true);
        game.goals[0]=game.scored=2; game.completed=2; game.finished=true;
        Assert.True(w.Complete(game));
        Assert.True(w.CoachWaiting);
        Assert.True(w.media.stories.Exists(s=>s.topic==FeedTopic.Spotlight && !string.IsNullOrEmpty(s.fan)));
        int slot=w.slot,revision=w.lifeRevision,bond=w.SquadBond(14);
        Assert.False(w.AnswerBreakthrough(slot-1,revision,promise,pack.squadLife));
        Assert.True(w.AnswerBreakthrough(slot,revision,promise,pack.squadLife));
        Assert.False(w.AnswerBreakthrough(slot,revision,!promise,pack.squadLife));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.EnableRotation(pack.rotation);
        Assert.False(w.CoachWaiting);
        Assert.AreEqual(bond+(promise ? 0 : pack.squadLife.bondGain),w.SquadBond(14));
        if(!promise) return;
        w.slot=37; w.reviewed=true; w.selectionMinutes=0;
        Assert.True(w.WatchFromBench(37,pack.nations));
        Assert.AreEqual(4,w.breakthrough.target);
        w.slot=58; w.selectionMinutes=90;
        int trust=w.trust;
        game=w.Kickoff(true); game.completed=passes; game.finished=true;
        Assert.True(w.Complete(game));
        Assert.Zero(w.breakthrough.target);
        Assert.AreEqual(trust+(passes==4 ? pack.squadLife.coachGain : 0),w.trust);
        Assert.False(w.PhoneFeed(false).Exists(item=>item.Title=="A word after the whistle"));
        Assert.True(w.PhoneFeed(true).Exists(item=>item.Title=="A word after the whistle"));
    }

    static AcademyWeek Sign(AcademyCatalogue pack)
    {
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        w.Shortlist(Array.Find(pack.nations,n=>n.code=="ENG"));
        Assert.True(w.Sign(pack.nations,"ENG",w.offers[0]));
        return w;
    }
    static void RoomMatch(AcademyWeek w,int passes=0,bool win=false)
    {
        w.slot=w.played*21+16;
        var g=w.Kickoff(true);
        g.finished=true;
        g.completed=g.userPasses=passes;
        if(win) g.goals[0]=1;
        Assert.True(w.Complete(g));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ManagerChallengeWaitsForLeagueMinutesAndOnlyCountsPersonalGoals(bool scored)
    {
        var pack=Pack();
        var w=Sign(pack);
        RoomMatch(w);
        var rules=w.RoomTerms(pack);
        int revision=w.lifeRevision;
        Assert.False(w.MeetCoach(w.slot,revision-1,OfficeChoice.CutInside,rules));
        Assert.True(w.MeetCoach(w.slot,revision,OfficeChoice.CutInside,rules));
        Assert.False(w.MeetCoach(w.slot,revision,OfficeChoice.RequestMove,rules));
        Assert.True(w.SquadRival(14));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot=37; w.reviewed=true; w.selectionMinutes=0;
        Assert.True(w.WatchFromBench(w.slot,pack.nations));
        Assert.True(w.room.officePlan);
        w.slot=58; w.selectionMinutes=90;
        int before=w.trust;
        var g=w.Kickoff(true);
        g.finished=true; g.goals[0]=1; g.scored=scored ? 1 : 0;
        Assert.True(w.Complete(g,pack.nations));
        Assert.False(w.room.officePlan);
        Assert.AreEqual(before+(scored ? rules.officeTrust : -rules.coachGain),w.trust);
        Assert.False(w.OfficeOpen(rules));
    }

    [Test]
    public void ManagerTrainingUsesCurrentFocusAndRepairsShirtRivalry()
    {
        var pack=Pack();
        var w=Sign(pack);
        RoomMatch(w);
        w.newManagerYear=w.Year;
        w.continuity.Remember("race/"+w.SquadMember(14),1);
        var r=w.RoomTerms(pack);
        Assert.True(w.MeetCoach(w.slot,w.lifeRevision,OfficeChoice.TrainTogether,r));
        w.slot=22; w.energy=100;
        Assert.True(w.Book(w.slot,w.CoachDrill(w.Team(0),w.Year)));
        RoomMatch(w);
        Assert.False(w.SquadRival(14));
        Assert.AreEqual(r.bondGain,w.SquadBond(14));
        Assert.False(w.room.officePlan);
    }

    [Test]
    public void TransferRequestExtendsOnlyNextWindowAndNeverSigns()
    {
        var pack=Pack();
        var w=Sign(pack);
        RoomMatch(w);
        var r=w.RoomTerms(pack);
        int trust=w.trust;
        w.loanParent="Parent";
        Assert.False(w.MeetCoach(w.slot,w.lifeRevision,OfficeChoice.RequestMove,r));
        w.loanParent=null;
        Assert.True(w.MeetCoach(w.slot,w.lifeRevision,OfficeChoice.RequestMove,r));
        Assert.AreEqual(trust-r.requestCost,w.trust);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.played=w.SeasonGames/2; w.slot=w.played*21+1;
        string home=w.Team(0);
        var terms=w.ManagerTerms(pack);
        Assert.True(w.RequestedMove);
        Assert.True(w.AnswerManager(w.slot,w.lifeRevision,false,terms));
        Assert.AreEqual(terms.bidSlots+r.requestSlots,w.saga.deadline-w.slot);
        Assert.False(w.RequestedMove);
        Assert.AreEqual(home,w.Team(0));
        Assert.True(w.RivalLive);
    }

    static AcademyWeek VeteranWeek(AcademyCatalogue pack,int age=33)
    {
        var w=Sign(pack);
        w.seasonsDone=age-16;
        w.pastGames=w.played=w.SeasonGames*w.seasonsDone;
        w.slot=w.played*21+1;
        w.ratings[9]=68; w.ratings[10]=71;
        w.EnableWorld(pack.worldPlayers);
        return w;
    }

    [TestCase(32,68,71,-1)]
    [TestCase(33,68,71,10)]
    [TestCase(36,69,68,9)]
    [TestCase(37,45,45,-1)]
    public void VeteranPacePreviewMatchesSeasonRollover(int age,int acceleration,int speed,int index)
    {
        var pack=Pack();
        var w=VeteranWeek(pack,age);
        w.ratings[9]=acceleration; w.ratings[10]=speed;
        w.played+=w.SeasonGames-1;
        Assert.AreEqual(index,w.PaceAtRisk);
        RoomMatch(w);
        Assert.AreEqual(age+1,w.Age);
        Assert.AreEqual(speed-(index==10 ? 1 : 0),w.ratings[10]);
        Assert.AreEqual(acceleration-(index==9 ? 1 : 0),w.ratings[9]);
        Assert.True(w.Upgrade());
    }

    [Test]
    public void VeteranCanRetrainAndMentorOneRealYoungerTeammatePerSeason()
    {
        var pack=Pack();
        var w=VeteranWeek(pack);
        int shirt=w.JuniorShirt;
        Assert.Greater(shirt,0);
        Assert.AreNotEqual(7,shirt);
        Assert.Less(w.ActiveSquads.Player(w.Team(0),shirt).age,w.Age);
        string member=w.SquadMember(shirt);
        Assert.False(w.MentorJunior(w.slot,w.lifeRevision,"stale",pack.squadLife));
        Assert.True(w.MentorJunior(w.slot,w.lifeRevision,member,pack.squadLife));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(member,w.mentorIdV1);
        Assert.AreEqual(pack.squadLife.bondGain,w.SquadBond(shirt));
        w.slot+=2;
        Assert.False(w.MentorJunior(w.slot,w.lifeRevision,member,pack.squadLife));
        Assert.False(w.ChangeWingRole(w.slot,w.lifeRevision-1,true));
        Assert.True(w.ChangeWingRole(w.slot,w.lifeRevision,true));
        w.slot=w.played*21+16;
        Assert.True(w.Kickoff(false).widePlaymakerV1);
        w.slot+=3;
        Assert.True(w.ChangeWingRole(w.slot,w.lifeRevision,false));
        Assert.False(w.playmakerV1);
    }

    [Test]
    public void KnockPersistsAndReserveClearanceRequiresReturnSession()
    {
        var w=Sign(Pack());
        w.played=4; w.slot=3*21+17;
        Assert.True(w.Book(w.slot,0));
        Assert.True(w.Resting);
        Assert.AreEqual(1,w.knocksV1);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.False(w.ReserveRehab(w.slot,w.lifeRevision));
        w.slot=w.returnSlot;
        Assert.True(w.ReturnDue);
        Assert.False(w.ReserveRehab(w.slot,w.lifeRevision));
        Assert.True(w.Book(w.slot,1));
        Assert.AreEqual(30,w.HealthMinutes);
        Assert.True(w.ReserveRehab(w.slot,w.lifeRevision));
        Assert.False(w.managedReturn);
        Assert.Greater(w.HealthMinutes,30);
        Assert.False(w.ReserveRehab(w.slot,w.lifeRevision));
        Assert.AreEqual(1,w.knocksV1);
    }

    [Test]
    public void TestimonialResumesWithoutCountingAsLeagueAndPassesTheChosenChildTheRecord()
    {
        var pack=Pack();
        var w=VeteranWeek(pack);
        w.slot=w.played*21+18;
        w.childYear=w.Year-12;
        w.homeLife.otherYear=w.Year-15;
        string club=w.Team(0);
        for(int i=0;i<pack.familyLife.legendSeasons;i++)
            w.honours.Add(new SeasonRecord {year=w.Year-i-1,club=club,games=12});
        Assert.Null(w.LegendClub(pack.familyLife));
        w.honours[0].leagueTitle=true;
        Assert.Null(w.StartFarewell(w.slot));
        Assert.True(w.BeginHandover(w.slot,pack.familyLife));
        Assert.AreEqual(club,w.legendClubV1);
        int played=w.played,goals=w.goals,xp=w.xp;
        var game=w.StartFarewell(w.slot);
        Assert.AreEqual(87,game.Minute);
        Assert.AreEqual(9,game.owner);
        Assert.True(game.Manual);
        Assert.Null(w.StartFarewell(w.slot));
        Assert.False(w.FinishFarewell(game));
        Assert.False(w.AdvanceHandover(w.continuity.checkpoint));
        Assert.Null(w.Successor(w.slot,new int[24]));
        game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        for(int i=0;i<30000 && !game.finished;i++)
        {
            if(game.pending) game.Timeout();
            game.Step();
        }
        Assert.True(game.finished);
        Assert.False(w.Complete(game,pack.nations));
        Assert.True(w.FinishFarewell(game));
        Assert.False(w.FinishFarewell(game));
        Assert.False(w.FarewellAvailable);
        Assert.AreEqual(played,w.played);
        Assert.AreEqual(goals,w.goals);
        Assert.AreEqual(xp,w.xp);
        int intake=w.childYear+16;
        while(w.AdvanceHandover(w.continuity.checkpoint)) {}
        var child=w.Successor(w.slot,new int[24]);
        Assert.AreEqual(intake,child.Year);
        Assert.AreEqual(w.homeLife.otherYear,child.homeLife.siblingYear);
        StringAssert.Contains("Club legend   /   "+club,child.archive[0]);
        StringAssert.Contains(w.testimonialResultV1,child.archive[0]);
        Assert.True(string.IsNullOrEmpty(child.testimonialResultV1));
    }

    [Test]
    public void InjuredParentCanRetireWithoutPlayingAndNoChildCanUseTheEpilogue()
    {
        var pack=Pack();
        var w=VeteranWeek(pack);
        w.slot=w.played*21+18;
        w.returnSlot=w.slot+3;
        Assert.True(w.BeginHandover(w.slot,pack.familyLife));
        Assert.Null(w.StartFarewell(w.slot));
        Assert.True(w.AdvanceHandover(w.continuity.checkpoint));
        Assert.False(w.FarewellAvailable);
    }

    [TestCase(1,true)]
    [TestCase(2,false)]
    public void FamilyMovementReflectsTheLaneAndReversesDefenderIntent(int half,bool closing)
    {
        var w=Sign(Pack());
        w.generation=2;
        w.hideComparisonV1=true;
        Array.Fill(w.ratings,64);
        var parent=FullMatch.Start(872101,Situation.Escape);
        parent.period=half;
        parent.squad[14].vx=closing ? -80 : 80;
        var film=w.parentMomentV1=TechniqueFilm.BeginMoment(parent);
        Assert.AreEqual(14,film.markerSlot);
        Assert.AreEqual(closing,film.closing);
        Assert.AreEqual(8000*parent.Direction(0),film.frames[0].playerX);
        Assert.True(parent.Choose(MatchAction.Carry,0,650));
        for(int i=0;i<60;i++) { parent.Step(); film.SampleMoment(parent); }
        Assert.AreEqual(21,film.frames.Count);
        Assert.True(w.JoinIntake());
        var game=w.StartIntake(0);
        for(int step=0;step<3;step++)
        {
            for(int i=0;i<180 && !game.pending;i++) game.Step();
            Assert.True(game.pending);
            if(step==1)
            {
                Assert.AreEqual(!closing,game.familyPressV1);
                Assert.AreEqual(-parent.Direction(0),Math.Sign(game.squad[14].x-game.squad[FullMatch.User].x));
            }
            Assert.True(game.Choose(new[]{MatchAction.Cushion,MatchAction.Carry,MatchAction.Recover}[step],0,650));
            game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
            for(int i=0;i<240 && !game.finished;i++) game.Step();
            Assert.True(w.GradeEpisode(game,out var next));
            game=next;
        }
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.True(w.CanCompare && w.hideComparisonV1);
        Assert.AreEqual(3,w.IntakeScore);
        Assert.AreEqual(90,w.Recommended);
        var frames=w.trialMomentV1.frames;
        Assert.Greater(frames.Count,1);
        Assert.AreEqual(closing,frames[1].markerY>frames[0].markerY);
        Assert.AreEqual(21,w.parentMomentV1.frames.Count);
        Assert.Zero(w.xp);
    }

    static CityPack FamilyCity() => JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);

    [TestCase(1)]
    [TestCase(2)]
    public void LettersRememberActualConversationsAndWaitAcrossSeasons(int route)
    {
        var pack=Pack();
        var city=FamilyCity();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        for(int round=1;round<=4;round++)
        {
            RoomMatch(w,4,true);
            if(round<4) Assert.True(w.AnswerTalk(w.slot,round,2));
        }
        Assert.AreEqual(3,w.letters.Count);
        Assert.AreEqual(Correspondent.Rival,w.letters[2].role);
        Assert.False(w.letters[2].kept);
        Assert.True(w.letters[0].kept);
        Assert.False(w.LetterReady(w.letters[2],city));
        var legacy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        legacy.letterVersion=0; legacy.letters=null;
        Assert.True(legacy.Upgrade());
        Assert.True(legacy.Upgrade());
        Assert.AreEqual(3,legacy.letters.Count);
        Assert.False(legacy.LetterReady(legacy.letters[0],city));
        w.slot+=city.rules.callbackDays*3;
        foreach(var l in w.letters.ToArray())
        {
            int now=w.slot,rev=w.lifeRevision;
            Assert.True(w.LetterReady(l,city));
            Assert.False(w.ReplyLetter(now,rev+1,l,city,route));
            Assert.True(w.ReplyLetter(now,rev,l,city,route));
            Assert.False(w.ReplyLetter(now,w.lifeRevision,l,city,route));
            Assert.AreEqual(now,w.slot);
        }
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot+=city.rules.callbackDays*3;
        Assert.False(w.LetterReady(w.letters[0],city));
        int games=w.SeasonGames;
        // Resolve the remaining league fixtures, including the real summer transition.
        while(w.played<games)
        {
            w.energy=100; w.fatigue=0;
            RoomMatch(w,4,true);
        }
        Assert.AreEqual(2,w.Season);
        w.slot=21*games+1;
        w.energy=100; w.fatigue=0;
        int[] expected=route==1 ? new[]{5,13,4} : new[]{11,3,8};
        for(int i=0;i<3;i++)
        {
            var l=w.letters[i];
            Assert.AreEqual(expected[i],l.Activity);
            Assert.True(w.LetterReady(l,city));
            int now=w.slot;
            w.returnSlot=now+1;
            Assert.False(w.ReplyLetter(now,w.lifeRevision,l,city,1));
            w.returnSlot=0;
            w.energy=0;
            Assert.False(w.ReplyLetter(now,w.lifeRevision,l,city,1));
            w.energy=100;
            int bond=w.city.Find(l.person).teamBond;
            var note=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(note.ReplyLetter(now,note.lifeRevision,l,city,2));
            Assert.AreEqual(now,note.slot);
            Assert.AreEqual(bond,note.city.Find(l.person).teamBond);
            Assert.True(note.letters[i].Finished);
            var preview=w.Preview(l.Activity);
            Assert.NotNull(preview);
            Assert.False(w.letters[i].Finished);
            Assert.True(w.ReplyLetter(now,w.lifeRevision,l,city,1));
            Assert.AreEqual(now+1,w.slot);
            Assert.AreEqual(preview.energy,w.energy);
            Assert.AreEqual(bond+(i==2 && route==2 ? 0 : 1),w.city.Find(l.person).teamBond);
            if(i==2) Assert.AreEqual(route==2,w.city.Find(l.person).teamRival);
            Assert.False(w.ReplyLetter(w.slot,w.lifeRevision,l,city,1));
            Assert.True(w.letters[i].Finished);
            w.slot+=2;
        }
        w.letters.Add(w.letters[0]);
        Assert.False(w.Upgrade());
    }

    [Test]
    public void MarriedPlansSurviveReloadAndMissedPlansCanBeRepaired()
    {
        var pack=Pack();
        var w=Sign(pack);
        var people=FamilyCity();
        var rules=pack.familyLife;
        w.homeLife=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(PersonalBeat.None,w.PersonalInvite(people,rules,out _));
        w.seasonsDone=2;
        w.city.stories=new[]{new CityStory {person="mei",decisions=new[]{Connection.Meet,Connection.Date,
            Connection.Cooperate,Connection.Couple,Connection.Marry}}};
        int trust=w.city.Find("mei").Trust(people.rules);
        Assert.AreEqual(PersonalBeat.Marriage,w.PersonalInvite(people,rules,out var who));
        int rev=w.lifeRevision;
        Assert.True(w.ReplyPersonal(0,rev,people,rules,who,PersonalBeat.Marriage,true));
        Assert.False(w.ReplyPersonal(0,rev,people,rules,who,PersonalBeat.Marriage,true));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot=w.homeLife.due;
        Assert.AreEqual(trust-rules.trustLoss,w.Preview(0).city.Find(who).Trust(people.rules));
        Assert.AreEqual(trust,w.city.Find(who).Trust(people.rules));
        Assert.True(string.IsNullOrEmpty(w.crises.home));
        Assert.True(w.FastForward(w.slot));
        Assert.AreEqual(who,w.crises.home);
        Assert.AreEqual(trust-rules.trustLoss,w.city.Find(who).Trust(people.rules));
        Assert.AreEqual(46,w.room.morale);
        w.slot=23;
        Assert.AreEqual(PersonalBeat.Repair,w.PersonalInvite(people,rules,out var same));
        Assert.AreEqual(who,same);
        Assert.True(w.ReplyPersonal(w.slot,w.lifeRevision,people,rules,same,PersonalBeat.Repair,true));
        Assert.True(w.SpendEvening(w.slot,w.lifeRevision));
        Assert.AreEqual(trust,w.city.Find(who).Trust(people.rules));
        Assert.True(w.city.Find(who).Married);
        Assert.AreEqual(rules.familyGain,w.family);
    }

    [Test]
    public void FriendInvitationsRequireBondAndDecliningIsFree()
    {
        var pack=Pack();
        var w=Sign(pack);
        var people=FamilyCity();
        w.city.TeamConnection("adi",false);
        Assert.AreEqual(PersonalBeat.None,w.PersonalInvite(people,pack.familyLife,out _));
        w.city.TeamConnection("adi",false);
        Assert.AreEqual(PersonalBeat.Friend,w.PersonalInvite(people,pack.familyLife,out var id));
        int credits=w.credits,revision=w.city.revision;
        Assert.True(w.ReplyPersonal(0,w.lifeRevision,people,pack.familyLife,id,PersonalBeat.Friend,false));
        Assert.Zero(w.slot);
        Assert.AreEqual(credits,w.credits);
        Assert.AreEqual(revision,w.city.revision);
        Assert.AreEqual(PersonalBeat.None,w.PersonalInvite(people,pack.familyLife,out _));
    }

    [TestCase(0,"dragon")]
    [TestCase(4,"dragon")]
    [TestCase(5,"scrapbook")]
    [TestCase(12,"scrapbook")]
    [TestCase(13,"nerves")]
    [TestCase(17,"nerves")]
    [TestCase(18,"away days")]
    public void HomeLetterKeepsTheOriginalEvening(int age,string memory)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.seasonsDone=age+3;
        w.slot=2;
        w.childYear=w.Year-age;
        Assert.True(w.ReplyPersonal(w.slot,w.lifeRevision,FamilyCity(),pack.familyLife,
            AcademyWeek.ChildContact,PersonalBeat.Child,true));
        Assert.True(w.SpendEvening(w.slot,w.lifeRevision));
        StringAssert.Contains(memory,w.homeLife.report);
        w.seasonsDone++;
        var loaded=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(w.homeLife.report,loaded.letters[0].origin);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void SiblingsShareFamilyMemoriesAndOneOptionalParentLesson(bool adopt)
    {
        var pack=Pack();
        var w=Sign(pack);
        var people=FamilyCity();
        var r=pack.familyLife;
        w.seasonsDone=2; w.slot=2;
        Assert.True(w.PlanFamily(w.slot,adopt));
        w.slot=5;
        Assert.False(w.WelcomeSibling(w.slot,w.lifeRevision,!adopt));
        w.seasonsDone++;
        int start=w.NextYear;
        Assert.True(w.WelcomeSibling(w.slot,w.lifeRevision,!adopt));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(adopt,w.adopted);
        Assert.AreEqual(w.Year-1,w.childYear);
        Assert.AreEqual(start,w.NextYear);
        Assert.AreEqual(!adopt,w.homeLife.otherAdopted);
        int selectionRevision=w.lifeRevision;
        Assert.True(w.SwapSuccessor(w.slot,selectionRevision));
        Assert.False(w.SwapSuccessor(w.slot,selectionRevision));
        Assert.AreEqual(!adopt,w.adopted);
        Assert.AreEqual(w.Year,w.childYear);
        for(int i=1;i<=r.mentorVisits;i++)
        {
            w.slot=21*i+2;
            Assert.True(w.ReplyPersonal(w.slot,w.lifeRevision,people,r,AcademyWeek.ChildContact,PersonalBeat.Child,true));
            int rev=w.lifeRevision;
            Assert.True(w.SpendEvening(w.slot,rev));
            Assert.False(w.SpendEvening(w.slot,rev));
        }
        w.slot+=15;
        var next=w.Successor(w.slot,new int[24]);
        Assert.NotNull(next);
        Assert.True(next.homeLife.mentor);
        Assert.AreEqual(w.homeLife.otherYear,next.homeLife.siblingYear);
        Assert.AreEqual(adopt,next.homeLife.siblingAdopted);
        Assert.Zero(next.childYear);
        Assert.Zero(next.homeLife.otherYear);
        Assert.AreEqual(17,next.Year-next.homeLife.siblingYear);
        Assert.AreEqual(w.childYear+16,next.startYear);
        Assert.True(next.archive.Exists(x=>x.Contains("Sibling born")));
        Assert.True(next.Shortlist(Array.Find(pack.nations,n=>n.code=="ENG")));
        Assert.True(next.Sign(pack.nations,"ENG",next.offers[0]));
        next.slot=1;
        Assert.True(next.ParentSession(1,next.lifeRevision,false));
        Assert.AreEqual(2,next.slot);
        Assert.False(next.ParentSession(2,next.lifeRevision,true));
        Assert.AreEqual(r.familyGain,next.family);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void EitherChildCanBeChosenUntilRetirementIsConfirmed(bool younger)
    {
        var w=Sign(Pack());
        w.seasonsDone=4; w.slot=18;
        w.childYear=w.Year-2;
        w.homeLife.otherYear=w.Year;
        w.homeLife.otherAdopted=true;
        if(younger) Assert.True(w.SwapSuccessor(w.slot,w.lifeRevision));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(younger,w.adopted);
        Assert.True(w.BeginHandover(w.slot));
        Assert.False(w.SwapSuccessor(w.slot,w.lifeRevision));
        while(w.AdvanceHandover(w.continuity.checkpoint)) {}
        var child=w.Successor(w.slot,new int[24]);
        Assert.AreEqual(w.Year+(younger ? 16 : 14),child.startYear);
        Assert.AreEqual(!younger,child.homeLife.siblingAdopted);
        Assert.AreEqual(younger ? 18 : 14,child.Year-child.homeLife.siblingYear);
        Assert.False(child.SwapSuccessor(child.slot,child.lifeRevision));
    }

    [Test]
    public void ExistingYoungerSuccessorKeepsTheirPlaceAndSiblingDoesNotBecomeAnHeir()
    {
        var w=Sign(Pack());
        w.seasonsDone=4;
        w.slot=18;
        w.childYear=w.Year;
        w.adopted=true;
        w.homeLife.otherYear=w.Year-2;
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        var next=w.Successor(w.slot,new int[24]);
        Assert.AreEqual(w.childYear+16,next.startYear);
        Assert.AreEqual(w.homeLife.otherYear,next.homeLife.siblingYear);
        next=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(next));
        Assert.True(next.Upgrade());
        next.slot=2*14*21+18;
        Assert.AreEqual(20,next.Year-next.homeLife.siblingYear);
        Assert.Zero(next.childYear);
        var third=next.Successor(next.slot,new int[24]);
        Assert.AreEqual(next.Year+16,third.startYear);
        Assert.Zero(third.homeLife.siblingYear);
    }

    [Test]
    public void RoomPreviewCannotFulfilPromisesAndWeeklyMoodReturnsTowardNeutral()
    {
        var pack=Pack();
        var w=Sign(pack);
        var r=pack.squadLife;
        w.room=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(50,w.room.morale);
        RoomMatch(w,win:true);
        Assert.AreEqual(52,w.room.morale);
        Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,SquadTopic.Partnership,r,true));
        Assert.False(w.AnswerRoom(w.slot,w.lifeRevision,SquadTopic.Partnership,r,false));
        w.slot=20;
        Assert.True(w.Book(w.slot,0));
        Assert.AreEqual(51,w.room.morale);
        w.slot=22;
        Assert.True(w.Preview(13).room.trained);
        Assert.False(w.room.trained);
        RoomMatch(w);
        Assert.AreEqual(47,w.room.morale);
        StringAssert.Contains("No. 9",w.crises.room);
        Assert.Zero(w.SquadBond(9));
        w.slot=41;
        Assert.True(w.Book(w.slot,0));
        Assert.AreEqual(48,w.room.morale);
    }

    [Test]
    public void ShirtChallengeWaitsOnBenchAndCanBecomeFriendship()
    {
        var pack=Pack();
        var r=pack.squadLife;
        var w=Sign(pack);
        w.played=2; w.slot=43;
        Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,SquadTopic.ShirtRace,r,false));
        Assert.True(w.SquadRival(14));
        w.reviewed=true; w.selectionMinutes=0; w.slot=58;
        Assert.True(w.WatchFromBench(w.slot,pack.nations));
        Assert.AreEqual(SquadPlan.Compete,w.room.plan);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.selectionMinutes=60;
        int trust=w.trust;
        RoomMatch(w,r.passTarget);
        Assert.AreEqual(trust+r.coachGain,w.trust);
        Assert.AreEqual(SquadPlan.None,w.room.plan);
        foreach(int round in new[]{5,8})
        {
            w.played=round; w.slot=round*21+1;
            w.energy=100; w.fatigue=0;
            Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,SquadTopic.ShirtRace,r,true));
            Assert.True(w.Book(w.slot,w.room.drill));
            RoomMatch(w);
            Assert.False(w.SquadRival(14));
        }
        Assert.GreaterOrEqual(w.SquadBond(14),r.friendAt);
        string member=w.SquadMember(14);
        while(w.SquadMember(14)==member) w.seasonsDone++;
        Assert.Zero(w.SquadBond(14));
    }

    [Test]
    public void CaptaincyEarnedThroughTrainingCanBeLostAndDoesNotFollowATransfer()
    {
        var pack=Pack();
        var w=Sign(pack);
        var r=pack.squadLife;
        for(int round=1;round<=4;round++)
        {
            RoomMatch(w);
            if(round>2) continue;
            w.slot=round*21+1; w.energy=100; w.fatigue=0;
            Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,w.RoomTopic(r),r,true));
            Assert.True(w.Book(w.slot,w.room.drill));
        }
        w.reviewed=false;
        Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,SquadTopic.Armband,r,true));
        Assert.True(w.room.captain);
        var copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(copy.Upgrade());
        Assert.True(copy.room.captain);
        copy.played=copy.pastGames=copy.SeasonGames; copy.seasonsDone++;
        Assert.True(copy.AcceptDeal(copy.Season,1));
        Assert.False(copy.room.captain);
        Assert.Zero(copy.room.appearances);
        RoomMatch(w);
        for(int i=0;i<r.captainMisses;i++)
        {
            if(i==1) Assert.AreEqual(SquadTopic.TeamTalk,w.RoomTopic(r));
            Assert.True(w.AnswerRoom(w.slot,w.lifeRevision,w.RoomTopic(r),r,true));
            RoomMatch(w);
        }
        Assert.False(w.room.captain);
        StringAssert.Contains("armband",w.room.report);
    }

    [Test]
    public void CompetingOfferExpiresWithoutRemovingTheOriginalRoutes()
    {
        var pack=Pack();
        var w=Sign(pack);
        var rules=pack.lifestyle.transfers;
        w.saga=default;
        Assert.True(w.Upgrade());
        Assert.False(w.AnswerManager(0,w.lifeRevision,false,rules));
        w.played=w.SeasonGames/2;
        w.slot=w.played*21;
        var original=w.Choices();
        Assert.False(w.AnswerManager(w.slot,w.lifeRevision-1,false,rules));
        Assert.True(w.AnswerManager(w.slot,w.lifeRevision,false,rules));
        Assert.False(w.AnswerManager(w.slot,w.lifeRevision,true,rules));
        var bid=w.Choices()[3];
        foreach(var d in original) Assert.AreNotEqual(d.club,bid.club);
        Assert.LessOrEqual(bid.bonus,bid.room);
        int quote=bid.bonus+w.AgentRaise(bid,pack.lifestyle.agent);
        Assert.True(w.CounterOffer(w.slot,w.lifeRevision,3,bid.club,quote,pack.lifestyle.agent));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot=w.saga.deadline-1;
        Assert.AreEqual(quote,w.Choices()[3].bonus);
        Assert.True(w.Book(w.slot,0));
        Assert.False(w.AcceptDeal(w.Season,3));
        Assert.AreEqual(3,w.Choices().Length);
        for(int i=0;i<3;i++) Assert.AreEqual(original[i].club,w.Choices()[i].club);
        Assert.False(w.AnswerManager(w.slot,w.lifeRevision,false,rules));
        Assert.True(w.AcceptDeal(w.Season,0));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void LoyaltyIsRememberedByTheOriginalClub(bool renew)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.played=w.pastGames=w.SeasonGames;
        w.seasonsDone=1;
        w.slot=w.played*21+15;
        var rules=pack.lifestyle.transfers;
        var club=w.Team(0);
        var renewal=w.Choices()[0];
        int oldTrust=w.trust;
        Assert.True(w.AnswerManager(w.slot,w.lifeRevision,true,rules));
        Assert.AreEqual(Math.Min(renewal.room,renewal.bonus+rules.renewalPremium),w.Choices()[0].bonus);
        Assert.True(w.AcceptDeal(w.Season,renew ? 0 : 1));
        Assert.AreEqual(renew ? 1 : -2,w.SupporterMemory(club));
        Assert.AreEqual(!renew,w.crises.transfer==club);
        if(renew) Assert.AreEqual(oldTrust+rules.keptTrust,w.trust);
        else StringAssert.Contains("said you’d stay",w.saga.news);
        Assert.False(w.AcceptDeal(w.Season,0));
    }

    [TestCase(false,false)]
    [TestCase(true,false)]
    [TestCase(false,true)]
    public void RivalPreContractRequiresRegistrationBeforeFansReact(bool overBudget,bool promoted)
    {
        bool fail=overBudget || promoted;
        var pack=Pack();
        var w=Sign(pack);
        w.played=w.SeasonGames/2;
        w.slot=w.played*21+15;
        var home=w.Team(0);
        Assert.True(w.AnswerManager(w.slot,w.lifeRevision,false,pack.lifestyle.transfers));
        Assert.AreEqual(w.slot+1,w.saga.deadline);
        var buyer=w.Choices()[3].club;
        Assert.True(w.AcceptDeal(w.Season,3));
        Assert.True(string.IsNullOrEmpty(w.saga.news));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        if(overBudget) w.pendingDeal.bonus=10000;
        w.played=w.SeasonGames-1;
        w.slot=w.played*21+16;
        for(int i=0;i<w.Teams;i++) w.points[i]=30;
        int target=Array.IndexOf(w.roster,buyer)-w.Offset(w.division);
        w.points[target]=45;
        if(!promoted) w.points[target==1 ? 2 : 1]=60;
        var g=w.Kickoff(true);
        g.finished=true;
        Assert.True(w.Complete(g));
        Assert.False(w.Reserved);
        int registeredIndex=Array.IndexOf(w.roster,buyer);
        Assert.AreEqual(promoted,registeredIndex<w.Offset(w.division));
        Assert.AreEqual(fail ? home : buyer,w.Team(0));
        Assert.AreEqual(fail ? 0 : -1,w.SupporterMemory(home));
        Assert.AreEqual(fail,string.IsNullOrEmpty(w.saga.news));
    }

    [Test]
    public void AgentCounterSurvivesReloadAndCannotExceedTheClubBudget()
    {
        var pack=Pack();
        var a=pack.lifestyle.agent;
        var w=Sign(pack);
        w.agent=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(a.startingTrust,w.AgentTrust(a));
        w.played=w.SeasonGames/2;
        w.slot=w.played*21;
        w.coachScore=70;
        var choices=w.Choices();
        Assert.AreEqual(0,w.AgentRaise(choices[1],a));
        var d=choices[0];
        int quote=d.bonus+a.raise,rev=w.lifeRevision;
        Assert.False(w.CounterOffer(w.slot,rev,0,d.club,quote+1,a));
        Assert.False(w.CounterOffer(w.slot,rev-1,0,d.club,quote,a));
        Assert.False(w.CounterOffer(w.slot,rev,0,"Wrong club",quote,a));
        Assert.True(w.CounterOffer(w.slot,rev,0,d.club,quote,a));
        Assert.False(w.CounterOffer(w.slot,w.lifeRevision,2,choices[2].club,choices[2].bonus+a.raise,a));
        Assert.False(w.Reserved);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(quote,w.Choices()[0].bonus);
        Assert.AreEqual(choices[2].bonus,w.Choices()[2].bonus);
        Assert.True(w.AcceptDeal(w.Season,0));
        Assert.AreEqual(quote,w.pendingDeal.bonus);
        Assert.Zero(w.agent.registrations);
    }

    [Test]
    public void AgentRecommendsDifferentClubsForMinutesAndWages()
    {
        var pay=new AcademyWeek.Deal {minutes=30,bonus=10};
        var play=new AcademyWeek.Deal {minutes=90,bonus=5};
        var deals=new[]{pay,play};
        Assert.AreSame(pay,AcademyWeek.RecommendDeal(deals,true));
        Assert.AreSame(play,AcademyWeek.RecommendDeal(deals,false));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AgentSponsorNegotiationIsOptionalAndChangesTrust(bool met)
    {
        var pack=Pack();
        var r=pack.lifestyle;
        var w=Sign(pack);
        w.trust=20;
        w.lifestyle.jobs=r.partnershipJobs;
        w.agent.misses=1;
        Assert.False(w.SignPartner(0,w.lifeRevision,r,0,true));
        w.agent.misses=0;
        var before=w.AgentTrust(r.agent);
        var standard=r.contracts[0];
        Assert.True(w.SignPartner(0,w.lifeRevision,r,0,true));
        var terms=w.lifestyle.sponsor.terms;
        Assert.AreEqual(standard.target+r.agent.extraTargets[0],terms.target);
        Assert.AreEqual(standard.bonus+r.agent.extraBonus[0],terms.bonus);
        Assert.AreEqual(standard.target,r.contracts[0].target);
        int balance=w.credits;
        for(int i=0;i<terms.games;i++)
        {
            w.slot=i*21+16;
            var game=w.Kickoff(true);
            game.finished=true;
            game.userPasses=game.completed=i==0 ? (met ? terms.target : standard.target) : 0;
            Assert.True(w.Complete(game,pack.nations));
        }
        Assert.AreEqual(before+(met ? r.agent.hitTrust : -r.agent.missTrust),w.AgentTrust(r.agent));
        Assert.AreEqual(balance+(met ? terms.bonus : 0),w.credits);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void SponsorIgnoresInternationalAppearancesAndUnusedSubstitutes(bool international)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.lifestyle.jobs=pack.lifestyle.partnershipJobs;
        w.trust=20;
        Assert.True(w.SignPartner(0,w.lifeRevision,pack.lifestyle,1));
        if(international)
        {
            w.national.selected=true;
            w.slot=w.national.nextSlot;
            var match=w.Kickoff(true);
            match.finished=true;
            match.scored=match.goals[0]=2;
            Assert.True(w.Complete(match));
        }
        else
        {
            w.slot=16;
            w.reviewed=true;
            w.selectionMinutes=0;
            Assert.True(w.WatchFromBench(w.slot,pack.nations));
        }
        Assert.True(w.lifestyle.sponsor.Active);
        Assert.Zero(w.lifestyle.sponsor.games);
        Assert.Zero(w.lifestyle.sponsor.total);
        Assert.IsTrue(string.IsNullOrEmpty(w.media.Latest.sponsorUpdate));
    }

    [TestCase(0,true)]
    [TestCase(0,false)]
    [TestCase(1,true)]
    [TestCase(1,false)]
    public void ExclusivePartnerSettlesOnceAfterClubAppearances(int brand,bool success)
    {
        var pack=Pack();
        var rules=pack.lifestyle;
        var w=Sign(pack);
        Assert.False(w.SignPartner(0,w.lifeRevision,rules,brand));
        w.lifestyle.jobs=rules.partnershipJobs;
        Assert.False(w.SignPartner(0,w.lifeRevision,rules,brand));
        w.trust=20;
        Assert.True(w.SignCampaign(0,w.lifeRevision,rules,0));
        Assert.False(w.SignPartner(0,w.lifeRevision,rules,brand));
        Assert.True(w.CancelCampaign(0,w.lifeRevision));
        Assert.False(w.SignPartner(0,w.lifeRevision-1,rules,brand));
        Assert.True(w.SignPartner(0,w.lifeRevision,rules,brand));
        Assert.False(w.SignPartner(0,w.lifeRevision,rules,1-brand));
        Assert.False(w.SignCampaign(0,w.lifeRevision,rules,1-brand));
        Assert.True(w.CanSignCampaign(rules.campaigns[brand]));
        var terms=rules.contracts[brand];
        rules.contracts[brand].bonus++;
        int target=terms.target-(success ? 0 : 1);
        for(int i=0;i<terms.games;i++)
        {
            w.slot=i*21+16;
            var game=w.Kickoff(i%2==0);
            game.finished=true;
            game.completed=game.userPasses=terms.goals ? 10 : i==0 ? target : 0;
            game.scored=game.goals[0]=terms.goals && i==0 ? target : 0;
            int before=w.credits;
            Assert.True(w.Complete(game,pack.nations));
            Assert.False(w.Complete(game,pack.nations));
            bool done=i+1==terms.games;
            Assert.AreEqual(before+(success && done ? terms.bonus : 0),w.credits);
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            Assert.AreEqual(!done,w.lifestyle.sponsor.Active);
            StringAssert.Contains(rules.campaigns[brand].name,w.media.Latest.sponsorUpdate);
            if(!done) Assert.AreEqual(target,w.lifestyle.sponsor.total);
        }
        Assert.AreEqual(success ? terms.reward : -terms.penalty,w.lifestyle.sponsor.rep);
        Assert.True(w.CanSignCampaign(rules.campaigns[1-brand]));
    }

    [Test]
    public void LifestyleMigratesAndChargesOnceWithoutChangingAbility()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.lifestyle=default;
        Assert.True(w.Upgrade());
        var rules=pack.lifestyle;
        int balance=w.credits,rev=w.lifeRevision,ovr=w.Overall;
        Assert.False(w.Shop(0,rev,rules,LifestyleItem.Car));
        Assert.True(w.Shop(0,rev,rules,LifestyleItem.Boots));
        Assert.False(w.Shop(0,rev,rules,LifestyleItem.Boots));
        Assert.True(w.lifestyle.Wears(LifestyleItem.Boots));
        Assert.True(w.Shop(0,w.lifeRevision,rules,LifestyleItem.Boots));
        Assert.False(w.lifestyle.Wears(LifestyleItem.Boots));
        Assert.True(w.Shop(0,w.lifeRevision,rules,LifestyleItem.Boots));
        Assert.AreEqual(balance-rules.prices[2],w.credits);
        Assert.AreEqual(ovr,w.Overall);
        w.slot=16;
        Assert.True(w.Kickoff(true).cyanBoots);
        Assert.False(w.Shop(16,w.lifeRevision,rules,LifestyleItem.Boots));
    }

    [Test]
    public void TransportAndRoomsRespectAgeBalanceAndHome()
    {
        var pack=Pack();
        var w=Sign(pack);
        bool Buy(LifestyleItem item)=>w.Shop(w.slot,w.lifeRevision,pack.lifestyle,item);
        w.credits=0;
        Assert.False(Buy(LifestyleItem.Bicycle));
        w.credits=2000;
        Assert.False(Buy(LifestyleItem.Car));
        Assert.False(Buy(LifestyleItem.Cinema));
        Assert.True(Buy(LifestyleItem.DiningRoom));
        Assert.True(Buy(LifestyleItem.Bicycle));
        Assert.False(Buy(LifestyleItem.Bicycle));
        Assert.AreEqual(JourneyKind.Bicycle,w.Journey(new LifeRoute{trip="club"}));
        var town=new LifeRoute{trip="town"};
        Assert.AreEqual(JourneyKind.Travel,w.Journey(town));
        w.seasonsDone=2;
        Assert.True(Buy(LifestyleItem.Car));
        Assert.AreEqual(JourneyKind.Car,w.Journey(town));
        w.apartment=true;
        Assert.True(Buy(LifestyleItem.Cinema));
    }

    [Test]
    public void CampaignSurvivesReloadAndPaysOnceForAnAfternoon()
    {
        var pack=Pack();
        var w=Sign(pack);
        var rules=pack.lifestyle;
        Assert.False(w.SignCampaign(0,w.lifeRevision,rules,1));
        Assert.True(w.SignCampaign(0,w.lifeRevision,rules,0));
        Assert.Null(w.PreviewCampaign(false));
        w.slot=1;
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        int rev=w.lifeRevision,balance=w.credits,bond=w.family,team=w.chemistry;
        var d=rules.campaigns[0];
        var preview=w.PreviewCampaign(true);
        Assert.AreEqual(balance+d.fee,w.PreviewCampaign(false).credits);
        Assert.AreEqual(balance,w.credits);
        Assert.True(w.FulfilCampaign(1,rev,true));
        Assert.AreEqual(2,w.slot);
        Assert.AreEqual(preview.credits,w.credits);
        Assert.AreEqual(balance+d.fee-d.share,w.credits);
        Assert.AreEqual(preview.fatigue,w.fatigue);
        Assert.AreEqual(bond+d.family,w.family);
        Assert.AreEqual(team+d.chemistry,w.chemistry);
        Assert.False(w.FulfilCampaign(1,rev,true));
        Assert.False(w.SignCampaign(2,w.lifeRevision,rules,0));
        w.slot=22;
        Assert.True(w.SignCampaign(22,w.lifeRevision,rules,0));
        Assert.True(w.FulfilCampaign(22,w.lifeRevision,false));
        w.slot=43;
        w.trust=20;
        Assert.True(w.SignCampaign(43,w.lifeRevision,rules,1));
        Assert.True(w.CancelCampaign(43,w.lifeRevision));
        Assert.False(w.CampaignLive);
        Assert.True(w.SignCampaign(43,w.lifeRevision,rules,0));
        w.slot=62;
        Assert.True(w.Book(62,0));
        Assert.Zero(w.lifestyle.bookedWeek);
        Assert.AreEqual(2,w.lifestyle.jobs);
    }

    [Test]
    public void EveryPersonalRouteMatchesPreviewAndPreservesAFreeAlternative()
    {
        var pack=Pack();
        Assert.AreEqual(7,pack.lifeEvents.Length);
        foreach(var e in pack.lifeEvents)
        for(int choice=0;choice<2;choice++)
        {
            var w=Sign(pack);
            w.played=1; w.slot=22; w.lastResult=1;
            if(e.id=="bus" && !w.Away) { w.played++; w.slot+=21; }
            if(e.id=="child") w.childYear=w.Year-6;
            if(e.id=="album") w.lifeSeen.Add("keys");
            var pool=new[]{e};
            Assert.AreSame(e,w.LifeOffer(pool),e.id);
            Assert.True(Array.Exists(e.routes,r=>r.cost==0));
            string before=JsonUtility.ToJson(w);
            int slot=w.slot;
            var next=w.PreviewLife(pool,e.id,choice);
            Assert.NotNull(next,e.id);
            Assert.AreEqual(before,JsonUtility.ToJson(w));
            Assert.True(w.ChooseLife(pool,slot,0,e.id,choice));
            Assert.AreEqual(JsonUtility.ToJson(next),JsonUtility.ToJson(w));
            Assert.False(w.ChooseLife(pool,slot,0,e.id,choice));
            Assert.AreEqual(150-e.routes[choice].cost,w.credits);
            Assert.AreEqual(1,w.lifeHistory.Count);
            Assert.Null(w.LifeOffer(pool));
        }
    }

    [Test]
    public void PersonalStoriesRotateThroughTwoSeasonsWithNoPurchases()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        string previous=null;
        int moves=0,weeks=0;
        while(w.Season<3)
        {
            int before=w.played;
            while(!w.Matchday)
            {
                if(w.LifeOffer(pack.lifeEvents) is LifeEvent e)
                {
                    Assert.AreNotEqual(previous,e.id);
                    Assert.AreEqual(e.id,w.LifeOffer(pack.lifeEvents).id);
                    previous=e.id;
                    if(e.id=="keys") moves++;
                    int index=Array.FindIndex(e.routes,r=>r.cost==0 && w.energy+r.energy>=0);
                    Assert.True(w.ChooseLife(pack.lifeEvents,w.slot,w.lifeRevision,e.id,index));
                    weeks++;
                }
                else Assert.True(w.Book(w.slot,w.ReturnDue ? 1 : w.Available(0) ? 0 : 1));
            }
            if(w.Reserve) Assert.True(w.WatchFromBench(w.slot,pack.nations));
            else
            {
                var match=w.Kickoff(true);
                match.finished=true; match.goals[0]=1;
                Assert.True(w.Complete(match,pack.nations));
            }
            Assert.Greater(w.played,before);
        }
        Assert.AreEqual(1,moves);
        Assert.True(w.lifeSeen.Contains("album"));
        Assert.GreaterOrEqual(weeks,28);
        Assert.AreEqual(24,w.ledger.Count);
        Assert.AreEqual(12,w.lifeHistory.Count);
        Assert.AreEqual(150+60*(w.slot/21),w.credits);
    }

    [Test]
    public void TravelAndHomePurchasesSaveTimeWithoutSellingRatings()
    {
        var pack=Pack();
        var pool=Array.FindAll(pack.lifeEvents,e=>e.id=="lights");
        var w=Sign(pack); w.slot=1;
        var free=w.PreviewLife(pool,"lights",0);
        Assert.AreEqual(3,free.slot);
        Assert.True(w.ManageLife(1,0,LivingChoice.TravelPass));
        Assert.False(w.ManageLife(1,0,LivingChoice.TravelPass));
        Assert.False(w.ChooseLife(pool,1,0,"lights",0));
        Assert.True(w.PassReady);
        Assert.True(w.ChooseLife(pool,1,w.lifeRevision,"lights",0));
        Assert.AreEqual(2,w.slot);
        Assert.False(w.PassReady);
        Assert.AreEqual(120,w.credits);
        Assert.True(w.ManageLife(2,w.lifeRevision,LivingChoice.Camera));
        Assert.Zero(w.credits);
        Assert.False(w.ManageLife(2,w.lifeRevision,LivingChoice.Apartment));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.True(w.cameraOwned);
        w.slot=22;
        Assert.AreEqual(JourneyKind.HomeCamera,w.Journey(pool[0].routes[0]));
        var home=w.PreviewLife(pool,"lights",0);
        Assert.NotNull(home);
        Assert.AreEqual(23,home.slot);
        CollectionAssert.AreEqual(w.Preview(11).practice,home.practice);
        CollectionAssert.AreEqual(w.ratings,home.ratings);
        Assert.True(w.Book(w.slot,11));
    }

    [Test]
    public void DepositRentAndCancellationSurviveReloadAndSundayPreviews()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.slot=20; w.credits=500;
        Assert.True(w.ManageLife(20,0,LivingChoice.Apartment));
        Assert.Zero(w.credits);
        Assert.AreEqual(40,w.Preview(0).credits);
        Assert.AreEqual(1,w.ledger.Count);
        Assert.True(w.Book(20,0));
        Assert.AreEqual(40,w.credits);
        Assert.AreEqual(3,w.ledger.Count);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot=22;
        var pool=Array.FindAll(pack.lifeEvents,e=>e.id=="gate");
        Assert.True(w.ChooseLife(pool,22,w.lifeRevision,"gate",0));
        Assert.AreEqual(23,w.slot);
        Assert.AreEqual(480,w.DepositReturn);
        Assert.True(w.ManageLife(23,w.lifeRevision,LivingChoice.MoveOut));
        Assert.False(w.ManageLife(23,w.lifeRevision,LivingChoice.MoveOut));
        Assert.AreEqual(520,w.credits);
        Assert.AreEqual(60,w.WeeklyNet);
    }

    [Test]
    public void FamilyFollowUpRequiresTheMoveAndFixturesBlockOutings()
    {
        var pack=Pack();
        var pool=Array.FindAll(pack.lifeEvents,e=>e.id=="keys" || e.id=="album");
        var w=Sign(pack); w.slot=1; w.credits=0;
        Assert.AreEqual("keys",w.LifeOffer(pool).id);
        Assert.False(w.ChooseLife(pool,1,0,"keys",1));
        Assert.True(w.ChooseLife(pool,1,0,"keys",0));
        w.slot=22;
        Assert.AreEqual("album",w.LifeOffer(pool).id);
        Assert.True(w.ChooseLife(pool,22,w.lifeRevision,"album",-1));
        Assert.AreEqual(22,w.slot);
        Assert.Zero(w.credits);
        Assert.AreEqual(1,w.lifeHistory.Count);
        w.slot=49;
        w.national.year=w.Year; w.national.nextSlot=w.slot; w.national.selected=true;
        Assert.True(w.International);
        Assert.Null(w.LifeOffer(pool));
        Assert.False(w.ChooseLife(pool,49,w.lifeRevision,"album",0));
    }

    [TestCase(3,2)]
    [TestCase(13,4)]
    public void WeeklyTrainingTracksThePersonAndChargesOnlyOnce(int drill,int followUp)
    {
        var w=Sign(Pack());
        var opening=w.WeeklyInvite();
        Assert.False(w.AnswerClub(0,opening.contact,drill));
        w.slot=1;
        Assert.False(w.AnswerClub(0,opening.contact,drill));
        Assert.False(w.AnswerClub(1,opening.contact,2));
        int energy=w.energy;
        Assert.True(w.AnswerClub(1,opening.contact,drill));
        Assert.AreEqual(energy-AcademyWeek.Sessions[drill].cost,w.energy);
        Assert.AreEqual(2,w.slot);
        Assert.Null(w.WeeklyInvite());
        Assert.False(w.AnswerClub(2,opening.contact,0));
        w.slot=22;
        var coach=w.WeeklyInvite();
        Assert.AreNotEqual(opening.contact,coach.contact);
        Assert.True(w.AnswerClub(22,coach.contact,0));
        Assert.AreEqual(22,w.slot);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.Null(w.WeeklyInvite());
        w.slot=43;
        Assert.AreEqual(followUp,w.WeeklyInvite().first);
        StringAssert.Contains(AcademyWeek.Sessions[drill].name,w.WeeklyInvite().history);
        int index=w.Offset(w.division);
        string club=w.roster[index];
        w.roster[index]=w.roster[index+1];
        Assert.False(w.AnswerClub(43,opening.contact,drill));
        StringAssert.DoesNotContain("Last time",w.WeeklyInvite().history);
        w.roster[index]=club;
        Assert.AreEqual(followUp,w.WeeklyInvite().first);
        w.slot=64;
        Assert.AreEqual("The blind side",w.WeeklyInvite().title);
        w.returnSlot=65;
        Assert.Null(w.WeeklyInvite());
        w.slot=65;
        Assert.Null(w.WeeklyInvite());
    }

    [Test]
    public void DepartedMentorsLeaveInstructionsWithoutBypassingTheTrial()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.journal.AddRange(new[]{"court0","court1"});
        w.slot=1;
        Assert.True(w.Visit(1,Array.Find(pack.events,e=>e.id=="court2")));
        w.slot=10;
        Assert.True(w.Visit(10,Array.Find(pack.events,e=>e.id=="partner0")));
        Assert.True(w.Visit(11,Array.Find(pack.events,e=>e.id=="partner1")));
        Assert.False(w.MentorLetter(Technique.Stepover));
        Assert.False(w.MentorLetter(Technique.Curl));
        w.seasonsDone+=LeagueHistory.SquadSize;
        w.slot=22;
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        foreach(var id in new[]{Technique.Stepover,Technique.Curl,Technique.Chip})
        {
            Assert.True(w.MentorLetter(id));
            Assert.True(w.MentorAvailable(id));
            Assert.AreNotEqual(TechniqueBook.CoachCue(id),w.MentorBrief(id));
            Assert.False(w.skillBook.Ready(id));
        }
        Assert.NotNull(w.BookLesson(w.slot,9,(int)Technique.Stepover,true));
    }

    [Test]
    public void HundredSignedHandoversResumeWithoutRepeatingASeason()
    {
        var pack=Pack();
        var country=Array.Find(pack.nations,n=>n.code=="MAS");
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        for(int i=0;i<100;i++)
        {
            Assert.True(w.Shortlist(country));
            CollectionAssert.AllItemsAreUnique(w.offers);
            Assert.True(w.Sign(pack.nations,country.code,w.offers[0]));
            Assert.False(w.Sign(pack.nations,country.code,w.offers[0]));
            // Complete two domestic calendars with supplied scores, then retire on Sunday.
            while(w.Season<3)
            {
                w.slot=w.played*21+16;
                var fixture=w.Kickoff(true);
                fixture.finished=true;
                fixture.goals[0]=2;
                Assert.True(w.Complete(fixture));
            }
            w.slot++;
            w.chemistry=12;
            w.childYear=w.Year;
            Assert.True(w.BeginHandover(w.slot));
            Assert.False(w.BeginHandover(w.slot));
            int year=w.Year;
            Assert.True(w.AdvanceHandover(year));
            Assert.Null(w.Successor(w.slot,w.ratings));
            string json=JsonUtility.ToJson(w);
            w=JsonUtility.FromJson<AcademyWeek>(json);
            Assert.True(w.Upgrade());
            Assert.False(w.AdvanceHandover(year));
            for(int jump=1;jump<16;jump++) Assert.True(w.AdvanceHandover(year+jump));
            Assert.False(w.AdvanceHandover(year+16));
            var history=w.continuity.Find(country.code);
            Assert.AreEqual((i+1)*18,history.champions.Count);
            for(int j=history.champions.Count-18;j<history.champions.Count;j++)
                StringAssert.StartsWith((2026+j).ToString(),history.champions[j]);
            CollectionAssert.AllItemsAreUnique(history.champions);
            CollectionAssert.AllItemsAreUnique(history.clubs);
            foreach(string club in history.clubs)
            {
                var people=new System.Collections.Generic.HashSet<string>();
                for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
                    Assert.True(people.Add(LeagueHistory.Member(club,year,shirt)));
                int retained=0;
                for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
                    if(people.Contains(LeagueHistory.Member(club,year+1,shirt))) retained++;
                Assert.AreEqual(LeagueHistory.SquadSize-1,retained);
            }
            w=w.Successor(w.slot,w.ratings);
            Assert.AreEqual(year+16,w.Year);
            Assert.AreEqual(16,w.continuity.digest.Count);
            Assert.Zero(w.chemistry);
            Assert.Zero(w.continuity.formerPartners.Count);
            CollectionAssert.AreEqual(history.clubs,Array.ConvertAll(new LeaguePyramid(country,w.Year,0,w).table,t=>t.name));
        }
    }

    [Test]
    public void FormerPartnerTimingFollowsThePersonAndNeverTheShirt()
    {
        var w=Sign(Pack());
        w.seasonsDone=1; w.pastGames=w.played=w.SeasonGames;
        string origin=w.Team(0);
        w.chemistry=19; w.pairPractice=3; w.trust=12;
        Assert.True(w.AcceptDeal(w.Season,1));
        Assert.Zero(w.chemistry);
        Assert.Zero(w.trust);
        Assert.Zero(w.pairPractice);
        Assert.AreEqual(19,w.continuity.Recall(w.PartnerAt(origin,w.Year)));
        Assert.Zero(w.continuity.Recall(w.PartnerAt(origin,w.Year+LeagueHistory.SquadSize)));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.AreEqual(19,w.continuity.Recall(w.PartnerAt(origin,w.Year)));
        // Place the old club at the next transfer destination to force a reunion.
        int joined=w.Year;
        w.seasonsDone++;
        w.coachScore=0;
        int from=Array.IndexOf(w.roster,origin);
        int to=Array.IndexOf(w.roster,w.Choices()[1].club);
        (w.roster[from],w.roster[to])=(w.roster[to],w.roster[from]);
        Assert.True(w.AcceptDeal(w.Season,1));
        Assert.AreEqual(origin,w.Team(0));
        Assert.AreEqual(LeagueHistory.CoachSince(origin,joined)==LeagueHistory.CoachSince(origin,w.Year) ? 12 : 0,w.trust);
        Assert.AreEqual(w.PartnerAt(origin,joined)==w.PartnerAt(origin,w.Year) ? 3 : 0,w.pairPractice);
        Assert.AreEqual(w.PartnerAt(origin,joined)==w.PartnerAt(origin,w.Year) ? 19 : 0,w.chemistry);
        w.slot=18;
        var next=w.Successor(w.slot,w.ratings);
        Assert.Zero(next.chemistry);
        Assert.Zero(next.continuity.Recall(w.PartnerAt(origin,joined)));
    }

    [Test]
    public void RetirementPreservesPlayedResultsAndBranchesIndependently()
    {
        var w=Sign(Pack());
        w.seasonsDone=2;
        w.played=w.SeasonGames-1;
        w.slot=w.played*21-3;
        w.points[0]=3*w.played;
        w.scored[0]=10*w.played;
        string club=w.Team(0);
        string before=JsonUtility.ToJson(w);
        var next=w.Successor(w.slot,w.ratings);
        Assert.AreEqual(before,JsonUtility.ToJson(w));
        Assert.AreEqual("D2",next.continuity.digest[0].Split('/')[1].Split('·')[0].Trim());
        var history=next.continuity.Find("ENG");
        Assert.AreEqual(16,history.champions.Count);
        Assert.True(Array.Exists(history.clubs,s=>s==club));
        Assert.True(Array.Exists(history.budgets,b=>b!=LeagueHistory.OpeningBudget));
        string stable=JsonUtility.ToJson(history);
        next=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(next));
        Assert.True(next.Upgrade());
        Assert.AreEqual(stable,JsonUtility.ToJson(next.continuity.Find("ENG")));
    }

    [Test]
    public void SecondUnusedFixtureClosesStoryWithoutCreditingAReplacement()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        w.trust=-50;
        for(int i=0;i<4;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var match=w.Kickoff(true);
            match.finished=true; match.losses=40;
            Assert.True(w.Complete(match));
        }
        w.journal.AddRange(new[]{"shirt0","shirt1"});
        Assert.True(w.Visit(w.slot,Array.Find(pack.events,e=>e.id=="shirt2")));
        w.slot=4*21+16;
        Assert.True(w.WatchFromBench(w.slot,null));
        Assert.True(w.AwaitingReview);
        w.slot=5*21+16;
        Assert.True(w.WatchFromBench(w.slot,null));
        Assert.False(w.AwaitingReview);
        StringAssert.Contains("bench",w.callbacks[0].reply);
        Assert.AreEqual(6,w.callbacks[0].round);
    }

    [Test]
    public void ReviewCanBenchAndRecallWithoutCreditingTheReplacement()
    {
        Assert.AreEqual(35,AcademyWeek.SelectionScore(100,0,0,0));
        Assert.AreEqual(25,AcademyWeek.SelectionScore(0,100,0,0));
        Assert.AreEqual(20,AcademyWeek.SelectionScore(0,0,100,0));
        Assert.AreEqual(20,AcademyWeek.SelectionScore(0,0,0,100));
        var w=Sign(Pack());
        w.reducedSetbacks=true;
        w.trust=-50;
        for(int i=0;i<4;i++)
        {
            Assert.True(w.FastForward(w.slot));
            var match=w.Kickoff(true);
            match.finished=true; match.losses=40;
            Assert.True(w.Complete(match));
        }
        Assert.True(w.Reserve);
        w.slot=4*21+16;
        int xp=w.xp,energy=w.energy;
        Assert.Throws<InvalidOperationException>(()=>w.Kickoff(false));
        Assert.True(w.WatchFromBench(w.slot,null));
        Assert.False(w.WatchFromBench(w.slot,null));
        Assert.AreEqual(5,w.played);
        Assert.AreEqual(4,w.campaign.games);
        Assert.AreEqual(xp,w.xp);
        Assert.AreEqual(energy,w.energy);
        w.slot=5*21+1; w.energy=100; w.fatigue=0;
        Assert.True(w.Book(w.slot,13));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.True(w.Reserve);
        w.slot=5*21+4;
        Assert.True(w.Book(w.slot,13));
        Assert.False(w.Reserve);
        Assert.AreEqual(30,w.Recommended);
        w.returnSlot=w.slot+1;
        Assert.Zero(w.Recommended);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void MidseasonTermsSurviveReloadAndRevalidateBeforeRegistration(bool failed)
    {
        var pack=Pack();
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(w.Shortlist(Array.Find(pack.nations,n=>n.code=="MAS")));
        Assert.True(w.Sign(pack.nations,"MAS",w.offers[0]));
        string original=w.Team(0);
        w.played=w.SeasonGames/2;
        w.slot=w.played*21;
        w.coachScore=failed ? 100 : 0;
        var deal=w.Choices()[1];
        Assert.LessOrEqual(deal.bonus,deal.room);
        Assert.True(w.AcceptDeal(1,1));
        Assert.False(w.AcceptDeal(1,2));
        Assert.AreEqual(original,w.Team(0));
        Assert.Zero(w.weeklyBonus);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.True(w.Reserved);
        w.played=w.SeasonGames-1;
        w.slot=w.played*21+16;
        int target=Array.IndexOf(w.roster,deal.club);
        for(int i=0;i<w.Teams;i++) w.points[i]=30;
        w.points[target]=failed ? 0 : 60;
        var last=w.Kickoff(true);
        last.finished=true;
        Assert.True(w.Complete(last));
        Assert.False(w.Reserved);
        Assert.AreEqual(failed ? original : deal.club,w.Team(0));
        if(failed) Assert.True(string.IsNullOrEmpty(w.formerClub));
        else
        {
            Assert.AreEqual(original,w.formerClub);
            Assert.Zero(w.newManagerYear);
        }
        Assert.AreEqual(failed ? 0 : deal.bonus,w.weeklyBonus);
        Assert.AreEqual(failed,w.Window);
        Assert.AreEqual(0,w.Round);
        if(failed) StringAssert.Contains("fell through",w.contractNote);
        else Assert.AreEqual(deal.minutes,w.Recommended);
    }

    [TestCase("owen")]
    [TestCase("adi")]
    [TestCase("malik")]
    public void ContactOpensTrainingButNeverAwardsAnAutomaticBonus(string person)
    {
        var pack=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
        var w=Sign(Pack());
        w.played=4; w.slot=4*21+1;
        w.reviewed=true; w.selectionMinutes=0;
        Assert.False(w.GuestSession(w.slot,pack.rules,person));
        w.city.stories=new[]{new CityStory {person=person,decisions=person=="malik" ?
            new[]{Connection.Meet,Connection.Challenge} : new[]{Connection.Cooperate,Connection.Friends}}};
        Assert.True(w.Reserve);
        int slot=w.slot,energy=w.energy;
        var drill=w.GuestDrill(pack.rules,person);
        Assert.GreaterOrEqual(drill,0);
        Assert.True(w.GuestSession(slot,pack.rules,person));
        Assert.AreEqual(slot+1,w.slot);
        Assert.AreEqual(energy-AcademyWeek.Sessions[drill].cost,w.energy);
        Assert.AreEqual(person=="owen" ? 30 : 0,w.Recommended);
        if(person=="adi") Assert.AreEqual(2,w.practice[1]);
        if(person=="malik") Assert.Greater(w.practice[0],2);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot+=2;
        Assert.False(w.GuestSession(w.slot,pack.rules,person));
    }

    [Test]
    public void OutOfContractReserveCanReopenOffersThroughOpenTraining()
    {
        var w=Sign(Pack());
        w.seasonsDone=1;
        w.pastGames=w.played=w.SeasonGames;
        w.slot=w.played*21+1;
        w.reviewed=true;
        Assert.True(w.OpenTraining);
        Assert.IsEmpty(w.Choices());
        Assert.False(w.AcceptDeal(w.Season,0));
        Assert.True(w.Book(w.slot,13));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        w.slot+=2;
        Assert.True(w.Book(w.slot,13));
        Assert.False(w.OpenTraining);
        Assert.AreEqual(3,w.Choices().Length);
        Assert.True(w.AcceptDeal(w.Season,0));
        Assert.False(w.Window);
        w.selectionVersion=2;
        Assert.False(w.Upgrade());
    }

    [TestCase(null,"L")]
    [TestCase("L","L")]
    [TestCase("R","R")]
    public void PreferredFootAppliesToTrialAndMatch(string foot,string expected)
    {
        var w=Sign(Pack());
        w.preferredFootV1=foot;
        Assert.True(w.JoinIntake());
        Assert.AreEqual(expected,w.StartIntake(0).squad[FullMatch.User].foot);
        var season=Sign(Pack());
        season.preferredFootV1=foot;
        season.slot=16;
        var game=season.Kickoff(false);
        Assert.AreEqual(expected,game.squad[FullMatch.User].foot);
        game.ballFoot=Boot.Auto;
        Assert.AreEqual(expected=="R" ? Boot.Right : Boot.Left,game.ContactFoot);
    }

    [TestCase(0,30)]
    [TestCase(1,30)]
    [TestCase(2,30)]
    [TestCase(4,30)]
    [TestCase(3,60)]
    [TestCase(5,60)]
    [TestCase(6,60)]
    [TestCase(7,90)]
    public void EntranceGradesOnceAcrossReloadAndOffersFreshPractice(int mask,int minutes)
    {
        var w=Sign(Pack());
        System.Array.Fill(w.ratings,64);
        Assert.AreEqual(90,w.Recommended);
        Assert.True(w.JoinIntake());
        Assert.False(w.JoinIntake());
        Assert.AreEqual(30,w.Recommended);
        var game=w.StartIntake(0);
        int start=game.squad[FullMatch.User].x;
        for(int i=0;i<3;i++)
        {
            Assert.False(w.Book(0,1));
            Assert.Null(w.StartIntake(0));
            Assert.False(w.GradeEpisode(game,out _));
            for(int k=0;k<180 && !game.pending;k++) game.Step();
            Assert.True(game.pending);
            Assert.AreEqual(i,game.lessonAttempt);
            if((mask & 1<<i)==0) Assert.True(game.Timeout());
            else Assert.True(game.Choose(new[]{MatchAction.Cushion,MatchAction.Carry,MatchAction.Recover}[i],0,650));
            game.Step();
            game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            for(int k=0;k<240 && !game.finished;k++) game.Step();
            Assert.True(w.GradeEpisode(game,out var next));
            Assert.False(w.GradeEpisode(game,out _));
            game=next;
        }
        Assert.IsNull(game);
        Assert.AreEqual(mask,w.intakeMask);
        if(minutes==30) Assert.AreEqual(mask==1 ? 8 : 4,w.IntakeFocus);
        Assert.AreEqual(minutes,w.Recommended);
        Assert.Zero(w.played);
        Assert.Zero(w.xp);
        Assert.Zero(w.slot);
        Assert.False(w.IntakeOpen);
        w.managedReturn=true;
        Assert.AreEqual(30,w.Recommended);
        w.slot=21;
        if(minutes==30)
        {
            Assert.True(w.IntakeOpen);
            Assert.AreNotEqual(start,w.StartIntake(21).squad[FullMatch.User].x);
        }
        else Assert.False(w.IntakeOpen);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void FirstSeasonConversationsFollowRealFixturesAndPersist(int route)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.reducedSetbacks=true;
        int rounds=w.SeasonGames;
        for(int i=0;i<rounds;i++)
        {
            w.slot=21*i+16;
            var g=w.Kickoff(true);
            g.finished=true; g.completed=4; g.scored=g.goals[0]=1;
            g.highlights[0]="23'  Goal · Test"; g.highlights[1]="90'  Full time"; g.eventCount=2;
            Assert.True(w.Complete(g));
            var talk=w.Invitation;
            if(talk==null) continue;
            Assert.AreEqual(i+1,talk.round);
            StringAssert.Contains("1–0",talk.score);
            Assert.AreEqual("23'  Goal · Test",talk.incident);
            Assert.False(w.AnswerTalk(w.slot-1,talk.round,route));
            Assert.True(w.AnswerTalk(w.slot,talk.round,route));
            Assert.False(w.AnswerTalk(w.slot,talk.round,route));
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            if(route==1)
            {
                w.energy=100; w.fatigue=0;
                w.slot=21*i+(talk.drill==11 ? 17 : 19);
                Assert.True(w.Preview(talk.drill).LatestTalk.trained);
                Assert.False(w.LatestTalk.trained);
                Assert.True(w.Book(w.slot,talk.drill));
            }
        }
        Assert.AreEqual(8,w.talks.Count);
        Assert.AreEqual(8,w.PromisesKept);
        Assert.True(w.talks.TrueForAll(t=>t.Resolved));
        Assert.AreEqual(0,w.journal.Count);
        Assert.AreEqual(3,w.city.Find("adi").teamBond);
        Assert.AreEqual(route==2,w.city.Find("malik").teamRival);
        Assert.AreEqual(route==2 ? 5 : 3,w.trust);
        Assert.IsNull(w.Invitation);
        w.slot=18; w.seasonsDone=2;
        var next=w.Successor(w.slot,w.ratings);
        StringAssert.Contains("One last run",next.familyNote);
        Assert.Zero(next.trust);
        Assert.IsEmpty(next.talks);
        Assert.IsEmpty(next.letters);
        Assert.Zero(next.city.Find("adi").teamBond);
    }

    [Test]
    public void PassingOnTeamTalksDoesNotGrantCreditOrReplaceAfterHours()
    {
        var w=Sign(Pack());
        w.reducedSetbacks=true;
        Finish(w,0,0);
        Assert.True(w.AnswerTalk(w.slot,1,3));
        Assert.IsEmpty(w.talks);
        Assert.Zero(w.trust);
        Finish(w,0,0);
        Assert.True(w.AnswerTalk(w.slot,2,2));
        Finish(w,0,0);
        Assert.Zero(w.city.Find("adi").teamBond);
        StringAssert.Contains("three passes",w.LastResponse.reply);
        Assert.True(w.AnswerTalk(w.slot,3,2));
        var people=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
        var malik=Array.Find(people.people,p=>p.id=="malik");
        Assert.GreaterOrEqual(w.city.Find("malik").Rivalry(people.rules),people.rules.rivalAt);
        Assert.True(w.city.Commit(malik,w.Age,w.city.revision,Connection.Meet));
        Assert.AreEqual(1,w.city.stories.Length);
        Assert.AreEqual(1,w.city.Find("malik").Stage);
        Finish(w,2,0);
        Assert.True(w.city.Find("malik").teamRival);
        Assert.Zero(w.trust);
        Finish(w,0,0);
        Assert.False(w.AnswerTalk(w.slot,4,1));
    }

    static void Finish(AcademyWeek w,int passes,int goals)
    {
        Assert.True(w.FastForward(w.slot));
        var game=w.Kickoff(true);
        game.finished=true; game.completed=passes; game.scored=game.goals[0]=goals;
        Assert.True(w.Complete(game));
        Assert.False(w.Complete(game));
    }

    [Test]
    public void OldBadgeRequiresAnActualMeetingAndKeepsTheOpponentInTheJournal()
    {
        var pack=Pack();
        var w=Sign(pack);
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="oldbadge");
        Assert.Null(w.Offer(pool));
        w.formerClub=w.Team(2);
        Assert.Null(w.Offer(pool));
        Finish(w,0,0);
        Assert.AreEqual("oldbadge",w.Offer(pack.turningPoints).id);
        Assert.True(w.Decide(pool,w.slot,"oldbadge",0));
        Finish(w,6,0);
        StringAssert.Contains(w.formerClub,w.LatestChapter.outcome);
        Assert.Null(w.Offer(pool));
    }

    [Test]
    public void ARealChangeOfCoachOpensOneEarlyReview()
    {
        var pack=Pack();
        var w=Sign(pack);
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="newboss");
        Assert.Null(w.Offer(pool));
        for(int year=0;year<4;year++)
        {
            string club=w.Team(0);
            int tenure=LeagueHistory.CoachSince(club,w.Year);
            w.played=w.pastGames+w.SeasonGames-1;
            w.slot=w.played*21+16;
            var g=w.Kickoff(true);
            g.finished=true;
            Assert.True(w.Complete(g));
            if(LeagueHistory.CoachSince(club,w.Year)==tenure)
            {
                Assert.Null(w.Offer(pool));
                continue;
            }
            Assert.AreEqual("newboss",w.Offer(pool).id);
            w.played+=4;
            Assert.Null(w.Offer(pool));
            return;
        }
        Assert.Fail("No manager turnover in a full tenure");
    }

    [Test]
    public void DressingRoomConflictRequiresAnUnkeptPromiseAndExpires()
    {
        var pack=Pack();
        var w=Sign(pack);
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="fracture");
        Finish(w,2,0);
        Assert.True(w.AnswerTalk(w.slot,1,2));
        Assert.Null(w.Offer(pool));
        Finish(w,0,0);
        Assert.AreEqual("fracture",w.Offer(pack.turningPoints).id);
        StringAssert.Contains(w.LastResponse.title,w.MomentContext("fracture"));
        int balance=w.credits;
        Assert.True(w.Decide(pool,w.slot,"fracture",-1));
        Assert.AreEqual(balance,w.credits);
        Assert.Null(w.Offer(pool));
        w.played+=2;
        Assert.Null(w.Offer(pool));
    }

    [TestCase(0,true)]
    [TestCase(0,false)]
    [TestCase(1,true)]
    public void MalikRemembersTheShirtContestAcrossSeasons(int route,bool delivered)
    {
        var pack=Pack();
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="grudge" || e.id=="allies");
        var w=Sign(pack);
        w.city.TeamConnection("malik",true);
        Assert.Null(w.Offer(pool));
        w.seasonsDone=1;
        Assert.True(w.Decide(pool,w.slot,"grudge",route));
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Finish(w,delivered ? 6 : 0,delivered ? 1 : 0);
        if(!delivered) Finish(w,0,0);
        bool truce=route==0 && delivered;
        Assert.AreEqual(!truce,w.city.Find("malik").teamRival);
        Assert.AreEqual(truce ? 1 : 0,w.city.Find("malik").teamBond);
        w.played=w.nextOffer;
        Assert.Null(w.Offer(pool));
        w.seasonsDone++;
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(truce ? "allies" : "grudge",w.Offer(pool).id);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FirstPromiseResolvesOnceAfterReloadAndChangesNextInvitation(bool deliver)
    {
        var pack=Pack();
        var w=Sign(pack);
        var pool=pack.turningPoints;
        Assert.AreEqual(21,pool.Length);
        CollectionAssert.AreEquivalent(new[]{"debut","rescue","scout","drought","partner","cap","derby","family",
            "pressure","move","runin","survival","return","project","legacy","away","oldbadge","newboss",
            "fracture","grudge","allies"},Array.ConvertAll(pool,e=>e.id));
        Assert.AreEqual("debut",w.Offer(pool).id);
        Assert.False(w.Decide(pool,0,"scout",0));
        Assert.True(w.Decide(pool,0,"debut",0));
        Assert.False(w.Decide(pool,0,"debut",1));
        Finish(w,3,0);
        Assert.AreEqual(3,w.progress);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(1,w.GamesLeft);
        Finish(w,deliver ? 3 : 2,0);
        Assert.AreEqual(deliver ? 2 : -1,w.trust);
        Assert.AreEqual(1,w.chapters.Count);
        Assert.AreEqual(deliver,w.LatestChapter.kept);
        Assert.False(w.HasPledge);
        for(int i=0;i<6 && w.Offer(pool)==null;i++) Finish(w,0,1);
        Assert.AreEqual(deliver ? "scout" : "rescue",w.Offer(pool).id);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void PressCrisisBranchesOnlyAfterSummerAndCannotRepeat(bool keep)
    {
        var pack=Pack();
        Assert.AreEqual(36,pack.Moments.Length);
        var w=Sign(pack);
        w.crises=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(1,w.crises.version);
        w.reducedSetbacks=true;
        RoomMatch(w);
        Assert.True(w.Interview(w.slot,PressAnswer.Score,pack.media));
        RoomMatch(w);
        Assert.AreEqual("arc.press",w.Offer(pack.Moments).id);
        Assert.True(w.Decide(pack.Moments,w.slot,"arc.press",1));
        RoomMatch(w,keep ? 7 : 0);
        if(!keep) RoomMatch(w);
        Assert.AreEqual(keep,w.LatestChapter.kept);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        int games=w.SeasonGames;
        while(w.played<games)
        {
            Assert.Null(w.Offer(pack.careerArcs));
            w.energy=100; w.fatigue=0;
            RoomMatch(w,4,true);
        }
        string ending=keep ? "arc.press.kept" : "arc.press.missed";
        Assert.AreEqual(ending,w.Offer(pack.Moments).id);
        StringAssert.Contains(w.LatestChapter.choice,w.MomentContext(ending));
        Assert.True(w.Decide(pack.Moments,w.slot,ending,0));
        RoomMatch(w,8);
        if(w.HasPledge) RoomMatch(w);
        Assert.AreEqual(ending,w.LatestChapter.id);
        w.seasonsDone++;
        w.nextOffer=0;
        Assert.Null(w.Offer(pack.careerArcs));
        w.crises.version=2;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void ComebackAwaitsActualReturnAndOnlyCountsAfternoonRecovery()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.slot=w.returnSlot=1;
        Assert.True(w.Preview(1).managedReturn);
        Assert.True(string.IsNullOrEmpty(w.crises.comeback));
        Assert.True(w.Book(1,1));
        Assert.Null(w.Offer(pack.careerArcs));
        RoomMatch(w);
        Assert.True(w.Decide(pack.careerArcs,w.slot,"arc.return",0));
        Assert.True(w.Book(w.slot,1));
        Assert.Zero(w.progress);
        w.slot=19;
        Assert.True(w.Book(w.slot,1));
        Assert.AreEqual(1,w.progress);
    }

    [Test]
    public void PledgesIgnoreCapsAndPreviewsAndNeverChargeOnDecline()
    {
        var pack=Pack();
        var w=Sign(pack);
        Assert.True(w.Decide(pack.turningPoints,0,"debut",-1));
        Assert.AreEqual(150,w.credits);
        Assert.Zero(w.slot);
        Assert.IsNull(w.Offer(pack.turningPoints));
        w.drought=w.played=3; w.slot=64;
        Assert.True(w.Decide(pack.turningPoints,w.slot,"drought",0));
        Assert.AreEqual(1,w.Preview(2).progress);
        Assert.Zero(w.progress);
        Assert.True(w.Book(64,2));
        Assert.False(w.Book(64,2));
        w.national.selected=true;
        w.slot=w.national.nextSlot;
        var cap=w.Kickoff(true);
        cap.finished=true; cap.goals[0]=1;
        Assert.True(w.Complete(cap));
        Assert.AreEqual(1,w.progress);
        Assert.AreEqual(2,w.GamesLeft);
        Assert.True(w.Book(w.slot,1));
        Assert.True(w.Book(w.slot,1));
        Assert.True(w.Book(w.slot,2));
        Finish(w,0,0);
        Assert.True(w.LatestChapter.kept);
    }

    [TestCase(0)]
    [TestCase(1)]
    public void WindowHonoursThePromiseOnTheLastDayOnlyOnce(int route)
    {
        var pack=Pack();
        var w=Sign(pack);
        w.played=w.SeasonGames-2; w.slot=w.played*21;
        w.chapters.Add(new CareerChapter {season=1,id="debut",kept=true});
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="scout");
        Assert.True(w.Decide(pool,w.slot,"scout",route));
        Finish(w,5,0);
        Finish(w,5,1);
        Assert.AreEqual(2,w.Season);
        w.coachScore=0;
        var deals=w.Choices();
        Assert.AreEqual(route==0 ? w.division-1 : w.division,deals[1].tier);
        Assert.AreEqual(route==1 ? 6 : 0,deals[0].bonus);
        Assert.True(w.AcceptDeal(2,route==1 ? 0 : 1));
        Assert.AreEqual(route==1 ? 6 : 5,w.weeklyBonus);
        Assert.False(w.AcceptDeal(2,0));
    }

    [Test]
    public void DepositCannotOverdrawAndOfferCannotBeReplayed()
    {
        var pack=Pack();
        var w=Sign(pack);
        w.played=20; w.slot=20*21;
        var pool=Array.FindAll(pack.turningPoints,e=>e.id=="project");
        w.credits=44;
        Assert.False(w.Decide(pool,w.slot,"project",0));
        Assert.AreEqual(44,w.credits);
        w.credits=45;
        Assert.True(w.Decide(pool,w.slot,"project",0));
        Assert.Zero(w.credits);
        Assert.False(w.Decide(pool,w.slot,"project",0));
        Assert.Zero(w.credits);
    }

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
    public void CountdownTracksOnlyConfirmedGamesAcrossTheWeekend()
    {
        var w=new AcademyWeek {ratings=new int[24]};
        Assert.AreEqual(16,w.NextKickoffSlot);
        w.slot=16;
        Assert.AreEqual(w.slot,w.NextKickoffSlot);
        w.slot=17;
        Assert.AreEqual(37,w.NextKickoffSlot);
        w.national=new NationalCareer {country="MAS",nextSlot=28};
        Assert.AreEqual(37,w.NextKickoffSlot);
        w.national.selected=true;
        Assert.AreEqual(28,w.NextKickoffSlot);
        w.roster=new string[8];
        w.cupVersion=1;
        w.cupYear=w.Year;
        w.domesticCup=new CupDraw {club="A",field=new[]{"A","B"},dates=new[]{22}};
        Assert.AreEqual(22,w.NextKickoffSlot);
        w.slot=23;
        Assert.AreEqual(28,w.NextKickoffSlot);
        w.slot=28;
        Assert.True(w.Matchday);
        Assert.AreEqual(28,w.NextKickoffSlot);
        w.slot++;
        Assert.AreEqual(37,w.NextKickoffSlot);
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
