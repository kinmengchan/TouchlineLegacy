using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class AcademyTests
{
    [Test]
    public void EachStoryBranchReviewsRealTrainingOnce()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        int branches=0;
        foreach(var e in pack.events)
        {
            if(!e.id.EndsWith("2") && !e.id.EndsWith("3")) continue;
            var w=New();
            w.journal.Add(e.arc+"0"); w.journal.Add(e.arc+"1");
            w.slot=1;
            Assert.True(w.Visit(1,e),e.id);
            Assert.AreEqual(1,w.callbacks.Count,e.id);
            var path=w.callbacks[0];
            w.slot=path.drill==12 ? 5 : 4;
            w.energy=100;
            Assert.True(w.Preview(path.drill).callbacks[0].trained,e.id);
            Assert.False(path.trained);
            Assert.True(w.Book(w.slot,path.drill));
            Assert.True(path.trained);
            w.slot=16;
            var match=w.Kickoff(true);
            match.finished=true; match.goals[0]=2;
            Assert.True(w.Complete(match));
            Assert.False(w.AwaitingReview);
            StringAssert.Contains("2–0",path.score);
            w.slot=2*14*21+18;
            var next=w.Successor(w.slot,w.ratings);
            StringAssert.Contains(path.title,next.parentStory);
            StringAssert.Contains(path.Letter,next.parentStory);
            Assert.IsEmpty(next.callbacks);
            branches++;
        }
        Assert.AreEqual(16,branches);
    }

    [Test]
    public void OnlyTwoRealMissedVisitsRevealLocationAndSpoilersStayOptional()
    {
        var w=New();
        w.invitations=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).events;
        w.slot=7;
        Assert.NotNull(w.Preview(1));
        Assert.IsEmpty(w.missedOnce);
        Assert.True(w.Book(7,1));
        Assert.False(w.ShowLocation("court0"));
        w.slot+=20;
        Assert.True(w.Book(28,1));
        Assert.True(w.ShowLocation("court0"));
        w.hideStoryHints=true;
        var restored=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.False(restored.ShowLocation("court0"));
        restored.hideStoryHints=false;
        Assert.True(restored.ShowLocation("court0"));
    }

    [Test]
    public void StoryWeekRelaxesTheCalendarOnlyAndExpires()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        AcademyCatalogue.Story Story(string id)=>System.Array.Find(pack.events,e=>e.id==id);
        var w=New();
        w.slot=2*14*21+18;
        Assert.False(w.Eligible(Story("press0")));
        Assert.False(w.DelayRetirement(w.slot-1));
        Assert.True(w.DelayRetirement(w.slot));
        Assert.False(w.DelayRetirement(w.slot));
        Assert.False(w.Eligible(Story("press2")));
        foreach(string id in new[]{"press0","press1","press2"}) Assert.True(w.Visit(w.slot,Story(id)),id);
        w.journal.AddRange(new[]{"film0","film1"});
        w.slot++;
        Assert.False(w.Eligible(Story("film2")));
        Assert.True(w.Eligible(Story("film3")));
        w.slot=w.catchUpEnd;
        Assert.False(w.CatchingUp);
        Assert.False(w.Eligible(Story("court0")));
    }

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

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(5)]
    public void BookedTrialRequiresRealOutcomesAndSurvivesReload(int index)
    {
        var w=New(); w.slot=1;
        System.Array.Fill(w.ratings,64);
        int session=TechniqueBook.Session[index];
        Assert.IsNull(w.BookLesson(1,session,index));
        Assert.AreEqual(1,w.slot);
        w.skillBook.sessions[session]=TechniqueBook.Required[index];
        var game=w.BookLesson(1,session,index);
        Assert.NotNull(game);
        Assert.IsNull(w.BookLesson(2,session,index));
        for(int i=0;i<3;i++)
        {
            int side=i==1 ? -1 : 1;
            if(index==0) Assert.True(game.Choose(MatchAction.Feint,side*900,600));
            else if(index<4) Assert.True(game.ChooseDribble((DribbleMove)index,(index==3 ? -1 : 1)*side*900,600));
            else Assert.True(game.Choose(MatchAction.Shoot,-730*side,580,66,index==5 ? ShotMethod.Chip : ShotMethod.Finesse));
            game=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
            for(int tick=0;tick<400 && !game.finished;tick++) game.Step();
            Assert.True(game.finished);
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            Assert.True(w.ResolveLesson(game,out var next));
            Assert.False(w.ResolveLesson(game,out _));
            game=next;
        }
        Assert.IsNull(game);
        Assert.AreEqual("Learned",w.skillBook.Rank((Technique)index),w.last);
        Assert.AreEqual(2,w.slot);
        Assert.AreEqual(80-AcademyWeek.Sessions[session].cost,w.energy);
        Assert.Zero(w.skillBook.Slots);
    }

    [Test]
    public void LiveRondosOpenTrialButRehearsalsAndBookingsAloneDoNot()
    {
        var w=New(); w.slot=1;
        System.Array.Fill(w.ratings,64);
        Assert.NotNull(w.Preview(5));
        Assert.True(w.Book(1,5));
        Assert.Zero(w.skillBook.sessions[5]);
        Assert.False(w.ResolveLesson(FullMatch.Start(872101,Situation.Escape),out _));
        for(int round=0;round<2;round++)
        {
            w.slot=4+3*round;
            var g=w.BookLesson(w.slot,5);
            for(int i=0;i<3;i++)
            {
                g.lessonScanned=i!=2;
                g.targetSlot=7;
                Assert.True(g.Choose(MatchAction.Pass));
                for(int j=0;j<400 && !g.finished;j++) g.Step();
                Assert.True(w.ResolveLesson(g,out var next));
                g=next;
            }
        }
        Assert.True(w.skillBook.Ready(Technique.Feint));
        Assert.False(w.skillBook.Has(Technique.Feint));
    }

    [Test]
    public void KitIsSharedLockedAtKickoffAndCreditsOnlyDistinctCompetitiveFixtures()
    {
        var w=New(); w.slot=16;
        var b=w.skillBook;
        Assert.False(b.Toggle(Technique.Curl));
        b.learned=63;
        Assert.True(b.Toggle(Technique.Stepover));
        Assert.True(b.Toggle(Technique.Curl));
        Assert.True(b.Toggle(Technique.Chip));
        Assert.False(b.Toggle(Technique.Cut));
        var g=w.Kickoff(false);
        Assert.True(g.AllowsShot(ShotMethod.Finesse));
        Assert.False(g.Allows(Technique.Feint));
        g.restart=Restart.None; g.owner=FullMatch.User; g.pending=true;
        Assert.False(g.Choose(MatchAction.Feint));
        Assert.False(g.ChooseDribble(DribbleMove.Cut,900,0));
        Assert.True(g.ChooseDribble(DribbleMove.Stepover,900,0));
        g.successfulMoves=63; g.finished=true;
        Assert.True(w.Complete(g));
        Assert.False(w.Complete(g));
        b.Credit(16,63);
        Assert.AreEqual(1,b.Uses(Technique.Stepover));
        Assert.Zero(b.Uses(Technique.Cut));
        for(int n=1;n<6;n++) b.Credit(16+21*n,63);
        Assert.AreEqual("Reliable",b.Rank(Technique.Stepover));
        Assert.True(b.MirrorDue(Technique.Stepover));
        b.mirrored=TechniqueBook.Bit(Technique.Stepover);
        Assert.AreEqual("Mastered",b.Rank(Technique.Stepover));
        Assert.True(b.Toggle(Technique.Chip));
        Assert.True(g.AllowsShot(ShotMethod.Chip));
        Assert.Zero(New().skillBook.Slots);
    }

    [Test]
    public void OldStoryRewardsRemainSeparateFromTechniqueMastery()
    {
        var w=JsonUtility.FromJson<AcademyWeek>("{\"version\":3,\"techniques\":[\"Body feint\"]}");
        Assert.True(w.Upgrade());
        Assert.AreEqual("Body feint",w.techniques[0]);
        Assert.Zero(w.skillBook.learned);
        Assert.AreEqual(-1,w.skillBook.activeSlot);
        w.skillBook.version=99;
        Assert.False(w.Upgrade());
    }

    [TestCase(1,false)]
    [TestCase(2,true)]
    public void TrialThresholdRequiresTheNamedMoveAndOnePayment(int passes,bool expected)
    {
        var w=New(); w.slot=1;
        w.skillBook.sessions[9]=3;
        var g=w.BookLesson(1,9,(int)Technique.Stepover);
        for(int j=0;j<3;j++)
        {
            g.finished=true;
            g.successfulMoves=TechniqueBook.Bit(j<passes ? Technique.Stepover : Technique.Feint);
            Assert.True(w.ResolveLesson(g,out var next));
            g=next;
        }
        Assert.AreEqual(expected,w.skillBook.Has(Technique.Stepover));
        Assert.AreEqual(16,80-w.energy);
        Assert.AreEqual(10,w.fatigue);
        Assert.True(w.skillBook.Ready(Technique.Stepover));
        Assert.IsNotEmpty(w.skillBook.feedback);
    }

    [Test]
    public void MirroredPressureRequiresSixFixturesAndAnotherDemonstration()
    {
        var w=New(); w.slot=1;
        System.Array.Fill(w.ratings,64);
        var book=w.skillBook;
        book.learned=1; book.sessions[5]=2;
        Assert.True(book.Toggle(Technique.Feint));
        for(int n=0;n<3;n++) book.Credit(16+21*n,1);
        Assert.AreEqual("Reliable",book.Rank(Technique.Feint));
        Assert.IsNull(w.BookLesson(1,5,0));
        for(int n=3;n<6;n++) book.Credit(16+21*n,1);
        var g=w.BookLesson(1,5,0);
        Assert.Less(g.x,0);
        for(int i=0;i<3;i++)
        {
            Assert.True(g.Choose(MatchAction.Feint,i==1 ? 900 : -900,600));
            for(int j=0;j<100 && !g.finished;j++) g.Step();
            Assert.True(w.ResolveLesson(g,out var next));
            g=next;
        }
        var loaded=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(loaded.Upgrade());
        Assert.AreEqual("Mastered",loaded.skillBook.Rank(Technique.Feint));
        Assert.True(loaded.skillBook.Equipped(Technique.Feint));
        Assert.AreEqual(1,loaded.films.Count);
        Assert.Greater(loaded.films[0].frames.Count,10);
        Assert.AreEqual(Technique.Feint,loaded.films[0].move);
        Assert.AreEqual(1,loaded.films[0].generation);
    }

    [TestCase(Technique.Stepover,"court2")]
    [TestCase(Technique.Curl,"partner0")]
    [TestCase(Technique.Chip,"partner1")]
    public void MentorInvitationNeedsALiveResultAndOpensOnlyOneTrial(Technique id,string story)
    {
        var w=New(); w.slot=1;
        System.Array.Fill(w.ratings,64);
        int session=TechniqueBook.Session[(int)id];
        Assert.IsNull(w.BookLesson(1,session,(int)id,true));
        w.journal.Add(story);
        Assert.True(w.MentorAvailable(id));
        Assert.False(w.skillBook.Ready(id));
        Assert.IsNull(w.BookLesson(1,session,(int)id));
        var g=w.BookLesson(1,session,(int)id,true);
        Assert.True(g.mentorAttempt);
        if(id==Technique.Stepover) Assert.True(g.ChooseDribble(DribbleMove.Stepover,900,600));
        else Assert.True(g.Choose(MatchAction.Shoot,-730,580,66,id==Technique.Curl ? ShotMethod.Finesse : ShotMethod.Chip));
        for(int j=0;j<400 && !g.finished;j++) g.Step();
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.True(w.Upgrade());
        Assert.True(w.ResolveLesson(g,out var next));
        Assert.IsNull(next);
        Assert.True(w.skillBook.Ready(id),w.last);
        Assert.False(w.skillBook.Has(id));
        Assert.False(w.MentorAvailable(id));
        Assert.Zero(w.skillBook.sessions[session]);
        Assert.False(w.ResolveLesson(g,out _));
        w.skillBook.sessions[session]=TechniqueBook.Required[(int)id];
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(TechniqueBook.Bit(id),w.skillBook.mentorAccess);
        Assert.Zero(w.skillBook.Slots);
    }

    [Test]
    public void FailedMentorSessionLeavesBothRoutesOpen()
    {
        var w=New(); w.slot=1;
        w.journal.Add("court2");
        var g=w.BookLesson(1,9,1,true);
        Assert.True(g.Choose(MatchAction.Cushion));
        for(int i=0;i<30;i++) g.Step();
        Assert.True(w.ResolveLesson(g,out _));
        Assert.True(w.MentorAvailable(Technique.Stepover));
        Assert.False(w.skillBook.Ready(Technique.Stepover));
        w.skillBook.sessions[9]=3;
        Assert.True(w.skillBook.Ready(Technique.Stepover));
        Assert.False(w.MentorAvailable(Technique.Stepover));
    }

    [Test]
    public void FamilyArchiveOnlyOpensOneImmediateParentTrialAndSurvivesReloads()
    {
        var parent=New();
        parent.slot=2*14*21+18;
        parent.skillBook.learned=parent.skillBook.equipped=parent.skillBook.mirrored=3;
        for(int n=0;n<6;n++) parent.skillBook.Credit(16+n*21,3);
        var clip=AcademyWeek.Demonstration(Technique.Feint);
        clip.generation=parent.generation;
        parent.films.Add(clip);
        var child=parent.Successor(parent.slot,parent.ratings);
        var independent=parent.Successor(parent.slot,parent.ratings);
        Assert.AreEqual(2,child.films.Count);
        Assert.True(child.CanStudy(child.films[0]));
        Assert.True(child.Study(child.films[0]));
        Assert.False(child.Study(child.films[1]));
        Assert.True(independent.TrainIndependently());
        Assert.False(independent.Study(independent.films[0]));
        Assert.False(independent.skillBook.Ready(Technique.Feint));
        for(int n=0;n<2;n++)
        {
            child=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(child));
            Assert.True(child.Upgrade());
            Assert.True(child.skillBook.Ready(Technique.Feint));
            Assert.False(child.skillBook.Ready(Technique.Stepover));
            Assert.Zero(child.skillBook.learned);
            Assert.Zero(child.skillBook.Slots);
            Assert.Zero(child.skillBook.Uses(Technique.Feint));
            Assert.Zero(child.chemistry);
            Assert.AreEqual(JsonUtility.ToJson(clip),JsonUtility.ToJson(child.films[0]));
            CollectionAssert.AreEqual(independent.ratings,child.ratings);
        }
        child.slot=2*14*21+18;
        var grandchild=child.Successor(child.slot,parent.ratings);
        Assert.AreEqual(2,grandchild.films.Count);
        Assert.False(grandchild.Study(grandchild.films[0]));
        Assert.False(grandchild.skillBook.Ready(Technique.Feint));
        var late=parent.Successor(parent.slot,parent.ratings);
        late.played=14;
        Assert.False(late.CanStudy(late.films[0]));
    }

    [Test]
    public void CoachDemosHaveMovementAndDoNotChangeCareer()
    {
        var w=New();
        string before=JsonUtility.ToJson(w);
        for(int i=0;i<TechniqueBook.Count;i++)
        {
            var clip=AcademyWeek.Demonstration((Technique)i);
            Assert.AreEqual((Technique)i,clip.move);
            Assert.Greater(clip.frames.Count,5);
            Assert.LessOrEqual(clip.frames.Count,182);
            Assert.AreNotEqual(clip.frames[0].ballY,clip.frames[clip.frames.Count-1].ballY);
            Assert.AreEqual(JsonUtility.ToJson(clip),JsonUtility.ToJson(AcademyWeek.Demonstration((Technique)i)));
        }
        Assert.AreEqual(before,JsonUtility.ToJson(w));
    }

    static AcademyWeek New() => new AcademyWeek { ratings=new int[24] };

    [Test]
    public void LegacyLoadAndFatigueThresholds()
    {
        var w=JsonUtility.FromJson<AcademyWeek>("{\"version\":1,\"slot\":16,\"energy\":35,\"fatigue\":69}");
        w.ratings=new int[24];
        Assert.True(w.Upgrade());
        Assert.AreEqual(3,w.version);
        Assert.False(w.Resting || w.ReturnDue || w.managedReturn);
        var g=w.Kickoff(false);
        Assert.False(g.lowEnergy || g.heavyLegs);
        w.energy=34; w.fatigue=70;
        g=w.Kickoff(false);
        Assert.True(g.lowEnergy && g.heavyLegs);
        Assert.AreEqual(145,g.SprintSpeed);
        g.sprintTicks=15*FullMatch.Hz;
        Assert.AreEqual(130,g.SprintSpeed);
        g.sprintTicks*=20;
        Assert.AreEqual(10,g.SprintLoad);
        w.version=99;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void SixtyMinuteRecommendationIsEnforced()
    {
        var w=New(); w.energy=56; w.fatigue=48; w.sharpness=80; w.slot=14;
        Assert.AreEqual(64,w.Preview(2).Readiness);
        Assert.True(w.Book(14,2));
        w.slot=16; // Start a fixture with the forecast state.
        var game=w.Kickoff(true);
        Assert.AreEqual(60,game.minuteLimit);
        game.period=2; game.periodTick=15*60*FullMatch.Hz-1;
        game.Step();
        Assert.AreEqual(60,game.offMinute);
        Assert.False(game.OnPitch);
    }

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
    public void FirstAppearanceAndSpendingSurviveReload()
    {
        var w=New();
        w.slot=16; w.ratings[9]=73; w.practice[9]=15;
        var g=w.Kickoff(true);
        Assert.False(w.Complete(g));
        Assert.Zero(w.statPoints);
        g.finished=true;
        Assert.True(w.Complete(g));
        Assert.AreEqual(130,w.lastXp);
        Assert.AreEqual(30,w.xp);
        Assert.AreEqual(2,w.Level);
        Assert.True(w.lastLevelUp);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.False(w.Complete(g));
        Assert.AreEqual(1,w.statPoints);
        Assert.False(w.Allocate(9,72,1));
        Assert.False(w.Allocate(9,73,2));
        Assert.False(w.Allocate(-1,0,1));
        Assert.False(w.Allocate(20,0,1));
        w.ratings[10]=81;
        Assert.False(w.Allocate(10,81,1));
        Assert.True(w.Allocate(9,73,1));
        Assert.False(w.Allocate(9,73,1));
        Assert.Zero(w.statPoints);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.AreEqual(74,w.ratings[9]);
        Assert.AreEqual(15,w.practice[9]);
        w.slot+=20;
        Assert.AreEqual(74,w.Kickoff(false).burst[6]);
    }

    [Test]
    public void WinAndStrongPerformanceCarryExcessXpToNextLevel()
    {
        var w=New();
        w.slot=16; w.levelsEarned=1; w.xp=105;
        var g=w.Kickoff(false);
        g.goals[0]=1; g.scored=1; g.completed=3; g.finished=true;
        Assert.True(w.Complete(g));
        Assert.AreEqual(50,w.lastXp);
        Assert.AreEqual(45,w.xp);
        Assert.AreEqual(3,w.Level);
        Assert.AreEqual(1,w.statPoints);
        w.ratings[4]=79;
        Assert.True(w.Allocate(4,79,1));
        Assert.AreEqual(80,w.ratings[4]);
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
