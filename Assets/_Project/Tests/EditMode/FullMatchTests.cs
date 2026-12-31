using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class FullMatchTests
{
    [TestCase(30)]
    [TestCase(60)]
    public void PlannedExitWarnsBeforeTheCoachTakesYouOff(int limit)
    {
        var g=FullMatch.Start(872101);
        g.minuteLimit=limit;
        g.period=limit==30 ? 1 : 2;
        g.periodTick=(limit-(g.period-1)*45-10)*60*FullMatch.Hz-1;
        Assert.False(g.ExitSoon);
        g.periodTick++;
        Assert.True(g.ExitSoon);
        Assert.AreEqual(limit,g.PlannedExit);
        g.periodTick+=10*60*FullMatch.Hz-1;
        g.Step();
        Assert.AreEqual(limit,g.offMinute);
        Assert.False(g.Manual);
        Assert.False(g.ExitSoon);
        Assert.Zero(g.PlannedExit);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ManualPassNearRunnerStillFollowsRequestedLane(int half)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.period=half;
        int d=g.Direction(0);
        g.y=g.squad[FullMatch.User].y=0;
        g.squad[8].x=g.x+1500*d; g.squad[8].y=10000*d;
        g.squad[8].vx=g.squad[8].vy=0;
        Assert.False(g.AimsAtFeet(8,0,1000*d));
        var point=g.PassTarget(8,50,0,1000*d,MatchAction.Pass);
        Assert.True(g.DeliverPad(8,50,0,1000*d));
        Assert.AreEqual(g.originX,g.requestedPassX);
        Assert.AreEqual(17000*d,g.requestedPassY);
        Assert.AreEqual(point.X,g.requestedPassX);
        Assert.AreEqual(point.Y,g.requestedPassY);
    }

    [Test]
    public void WingAndCentralPadsUseDifferentFlightsAndSkills()
    {
        var wing=FullMatch.Start(872101,Situation.Cross);
        Assert.True(wing.CrossContext);
        Assert.True(FullMatch.Start(872101,Situation.Corner).CrossContext);
        var central=FullMatch.Start(872101,Situation.Escape);
        Assert.False(central.CrossContext);
        central.longPass=35;
        int error=central.DeliveryError(MatchAction.Lob,23000,false);
        central.longPass=90;
        Assert.Less(central.DeliveryError(MatchAction.Lob,23000,false),error);
        FullMatch Kick(MatchAction action,int power=75,int ax=0)
        {
            var g=Restore(wing);
            Assert.True(g.DeliverPad(8,power,ax,0,action));
            Assert.AreEqual(action,g.lastMove);
            return g;
        }
        var early=Kick(MatchAction.Early);
        var floated=Kick(MatchAction.Loft);
        var driven=Kick(MatchAction.Driven);
        Assert.Greater(early.requestedPassY,floated.requestedPassY);
        Assert.Less(driven.duration,floated.duration);
        Assert.Less(driven.rise,early.rise);
        Assert.Less(early.rise,floated.rise);
        Assert.Less(Kick(MatchAction.Low).rise,driven.rise);
        Assert.Less(Kick(MatchAction.Lob,90).duration,Kick(MatchAction.Lob,45).duration);
        var manual=Kick(MatchAction.Early,65,1000);
        Assert.AreEqual(wing.y,manual.requestedPassY);
        Assert.Greater(manual.requestedPassX,wing.x);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void WidePlaymakerDropsInsideButManualSteeringStillWins(int half)
    {
        var game=FullMatch.Start(872101);
        game.period=half; game.hold=0; game.restart=Restart.None;
        game.team=0; game.owner=7;
        int d=game.Direction(0);
        game.squad[7].x=game.x=0;
        game.squad[7].y=game.y=0;
        game.squad[FullMatch.User].x=22000*d;
        game.squad[FullMatch.User].y=10000*d;
        game.squad[FullMatch.User].vx=game.squad[FullMatch.User].vy=0;
        for(int i=11;i<22;i++) game.squad[i].y=39000*d;
        var winger=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
        game.widePlaymakerV1=true;
        var manual=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
        manual.steerX=manual.steerY=700*d;
        game.Step(); winger.Step(); manual.Step();
        Assert.Less(game.squad[FullMatch.User].vy*d,0);
        Assert.Less(game.squad[FullMatch.User].vx*d,0);
        Assert.Greater(winger.squad[FullMatch.User].vy*d,0);
        Assert.Greater(manual.squad[FullMatch.User].vy*d,0);
        Assert.Greater(manual.squad[FullMatch.User].vx*d,0);
    }

    [Test]
    public void BothTeamsKeepRegisteredShirtsThroughSubstitutions()
    {
        for(int shirt=1;shirt<=16;shirt++)
        {
            Assert.AreEqual(shirt,FullMatch.ShirtNumber(shirt<=11 ? shirt : shirt+11));
            Assert.AreEqual(shirt,FullMatch.ShirtNumber(shirt<=11 ? shirt+11 : shirt+16));
        }
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void FarWingerAttacksInsideAndNearWingerStaysWide(int half,int side)
    {
        var g=FullMatch.Start(872101);
        g.period=half;
        g.hold=0; g.restart=Restart.None; g.delegated=true;
        int d=g.Direction(side),baseSlot=11*side;
        g.team=side; g.owner=baseSlot+7;
        g.squad[g.owner].x=g.x=-21000*d;
        g.squad[g.owner].y=g.y=25000*d;
        for(int i=(1-side)*11;i<(2-side)*11;i++) g.squad[i].y=39000*d;
        int far=baseSlot+6,near=baseSlot+10;
        g.squad[far].x=22000*d; g.squad[near].x=-22000*d;
        g.squad[far].y=g.squad[near].y=27000*d;
        g.Step();
        Assert.Less(g.squad[far].vx*d,0);
        Assert.Greater(g.squad[far].vy*d,0);
        Assert.Less(g.squad[near].vx*d,0);
        Assert.Zero(g.OffsideMask(side)&(1<<far));
    }

    static FullMatch IncomingStrike(int half,int speed,bool keeper,int offset)
    {
        var g=FullMatch.Start(872101);
        g.hold=0; g.restart=Restart.None; g.period=half;
        int d=g.Direction(0);
        g.team=0; g.owner=g.receiver=-1;
        g.lastKicker=FullMatch.User; g.lastMove=MatchAction.Shoot; g.shot=true;
        g.tick=100; g.duration=30; g.flight=24;
        g.targetY=52111*d; g.originY=g.targetY-speed*g.duration*d;
        g.y=g.originY+speed*g.flight*d;
        for(int i=0;i<22;i++) g.squad[i].x=g.squad[i].y=0;
        int slot=keeper ? 11 : 14;
        g.squad[slot].x=-offset*d;
        g.squad[slot].y=g.y+speed*d;
        return g;
    }

    [TestCase(1)]
    [TestCase(2)]
    public void HardBlockSpillsIntoAMirroredLiveRace(int half)
    {
        var g=IncomingStrike(half,480,false,320);
        int d=g.Direction(0);
        g.Step();
        Assert.True(g.LiveBlock && g.FollowingShot);
        Assert.AreEqual(14,g.blocker);
        Assert.AreEqual(-1,g.owner);
        Assert.Greater(g.targetX*d,0);
        Assert.Less((g.targetY-g.y)*d,0);
        Assert.Greater(g.recovery[14],g.tick);
        var copy=Restore(g);
        for(int i=0;i<26;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [Test]
    public void DefensiveReboundShowsPossessionWithoutChangingTheRace()
    {
        var g=IncomingStrike(1,480,false,320);
        g.Step();
        g.squad[15].x=g.x;
        g.squad[15].y=g.y;
        var control=Restore(g);
        int shown=0;
        g.SetbackShown+=(frame,kind,slot)=>{
            Assert.AreEqual(Setback.ReboundCleared,kind);
            Assert.AreEqual(15,slot);
            Assert.True(frame.LiveBlock);
            shown++;
        };
        g.Step(); control.Step();
        Assert.AreEqual(1,shown);
        Assert.AreEqual(15,g.owner);
        Assert.AreEqual(JsonUtility.ToJson(control),JsonUtility.ToJson(g));
    }

    [Test]
    public void SlowerBlockIsControlledAndShownOnce()
    {
        var g=IncomingStrike(1,275,false,200);
        int shown=0;
        g.SetbackShown+=(sample,kind,slot)=>{
            Assert.AreEqual(Setback.Block,kind);
            Assert.AreEqual(14,slot);
            shown++;
        };
        g.Step();
        Assert.AreEqual(1,shown);
        Assert.AreEqual(14,g.owner);
        Assert.False(g.loose);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void StretchedParryKeepsItsContactForRecovery(int half)
    {
        var g=IncomingStrike(half,480,true,980);
        g.rise=1300;
        g.Step();
        Assert.AreEqual(KeeperOutcome.Parried,g.keeperOutcome);
        Assert.AreEqual(980*g.Direction(0),g.saveOffset);
        Assert.AreEqual(g.height,g.saveHeight);
        Assert.True(g.FollowingShot);
        Assert.False(g.LiveBlock);
        var copy=Restore(g);
        for(int i=0;i<12;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(0,true)]
    [TestCase(980,false)]
    public void CloseStrikeCanHitBodyBeforeKeeperExtends(int offset,bool caught)
    {
        var g=IncomingStrike(1,300,true,offset);
        g.duration=10; g.flight=4;
        g.originY=g.y-1200;
        g.Step();
        Assert.AreEqual(caught,g.keeperOutcome==KeeperOutcome.Caught);
        Assert.AreEqual(!caught,g.shot);
    }

    static FullMatch FinishingChance(int period,int team,bool blocked)
    {
        var g=FullMatch.Start(872101);
        g.delegated=true; g.period=period; g.team=team; g.owner=team*11+8;
        g.hold=0; g.restart=Restart.None; g.tick=g.age=59;
        int d=g.Direction(team),opponents=(1-team)*11;
        for(int i=0;i<22;i++) g.squad[i].x=g.squad[i].y=0;
        g.x=0; g.y=g.squad[g.owner].y=43000*d;
        g.squad[opponents].y=50000*d;
        g.squad[opponents+3].y=45000*d;
        g.squad[opponents+3].x=blocked ? 0 : -9000*d;
        g.squad[team*11+7].x=5000*d;
        g.squad[team*11+7].y=43000*d;
        return g;
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void CoverChangesAnOpenShotToASquarePassAcrossSave(int half,int side)
    {
        var open=FinishingChance(half,side,false);
        open.Step();
        Assert.AreEqual(MatchAction.Shoot,open.lastMove);
        Assert.True(open.shot);
        var closed=FinishingChance(half,side,true);
        var copy=Restore(closed);
        int observed=-1;
        closed.FinishRead+=(lanes,room,depth,height,action)=>observed=lanes;
        closed.Step(); copy.Step();
        Assert.AreEqual(0,observed);
        Assert.AreEqual(MatchAction.Pass,closed.lastMove);
        Assert.AreEqual(side*11+7,closed.receiver);
        Assert.AreEqual(closed.receiver,copy.receiver);
        Assert.AreEqual(closed.random,copy.random);
        Assert.AreEqual(closed.targetY,copy.targetY);
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void OpenFinisherUsesKeeperPositionBeforeRelease(int half,int team)
    {
        var left=FinishingChance(half,team,false);
        var right=Restore(left);
        int keeper=(1-team)*11;
        left.squad[keeper].x=-1500;
        right.squad[keeper].x=1500;
        left.Step(); right.Step();
        Assert.True(left.shot && right.shot);
        Assert.Greater(left.targetX,right.targetX);
        Assert.AreEqual(left.random,right.random);
        int committed=left.targetX;
        left.squad[keeper].x=1700;
        left.Step();
        Assert.AreEqual(committed,left.targetX);
    }

    [TestCase(1499,false)]
    [TestCase(1500,true)]
    public void LowContactIsControlledInsteadOfHeading(int height,bool head)
    {
        var g=FinishingChance(1,0,false);
        g.inAir=true; g.height=height; g.age=0;
        g.Step();
        Assert.AreEqual(head,g.shot);
        if(head) Assert.AreEqual(MatchAction.Head,g.lastMove);
        else Assert.AreEqual(8,g.owner);
    }

    [Test]
    public void BlockedStrikerIgnoresOffsideRunnerAndRechecksTheOpening()
    {
        var g=FinishingChance(1,0,true);
        g.squad[7].y=48000;
        g.Step();
        Assert.AreEqual(8,g.owner);
        Assert.False(g.shot);
        g.squad[14].x=-9000;
        g.tick=g.age=119;
        g.Step();
        Assert.True(g.shot);
    }

    static FullMatch CutbackFlight(int half,int side)
    {
        var g=FullMatch.Start(872101);
        g.period=half; g.hold=0; g.restart=g.launchRestart=Restart.None;
        g.team=side; g.owner=-1; g.lastMove=MatchAction.Cutback;
        g.lastKicker=side*11+6; g.receiver=side*11+9;
        int d=g.Direction(side);
        g.tick=119; g.duration=80; g.flight=18;
        g.originX=22000*d; g.originY=43000*d;
        g.x=17500*d; g.y=40750*d;
        g.targetX=2000*d; g.targetY=33000*d;
        for(int i=0;i<22;i++) { g.squad[i].x=0; g.squad[i].y=0; }
        g.squad[g.receiver].x=g.targetX; g.squad[g.receiver].y=g.targetY;
        int marker=(1-side)*11+3;
        g.squad[marker].x=14500*d; g.squad[marker].y=g.y;
        return g;
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void ReachableCutbackRequiresPhysicalContactAcrossSave(int half,int side)
    {
        var g=CutbackFlight(half,side);
        int marker=(1-side)*11+3;
        g.Step();
        Assert.AreEqual(-1,g.owner);
        Assert.Less(g.squad[marker].vy*g.Direction(side),0);
        var saved=Restore(g);
        for(int i=0;i<18 && g.owner<0;i++) { g.Step(); saved.Step(); }
        Assert.AreEqual(marker,g.owner);
        Assert.AreEqual(g.owner,saved.owner);
        Assert.AreEqual(g.flight,saved.flight);
        Assert.AreEqual(g.random,saved.random);
    }

    [Test]
    public void RecoveringMarkerLeavesCutbackOpen()
    {
        var g=CutbackFlight(1,0);
        g.recovery[14]=g.tick+90;
        for(int i=0;i<65 && g.owner<0;i++) g.Step();
        Assert.AreEqual(9,g.owner);
    }

    [Test]
    public void GroundReadWaitsForObservedFlightAndExcludesLofts()
    {
        var early=CutbackFlight(1,0);
        early.flight=12;
        early.originX=20500; early.originY=42250;
        early.duration=74;
        var high=CutbackFlight(1,0);
        high.rise=3300; high.lastMove=MatchAction.Loft;
        early.Step(); high.Step();
        Assert.Zero(early.squad[14].vy);
        Assert.Zero(high.squad[14].vy);
    }

    static FullMatch WideBall(int half,int side,int wing)
    {
        var g=FullMatch.Start(872101);
        g.period=half; g.hold=0; g.restart=Restart.None;
        g.team=side; g.owner=side*11+wing;
        int d=g.Direction(side),flank=wing==6 ? d : -d;
        for(int i=0;i<22;i++)
        {
            g.squad[i].x=0;
            g.squad[i].y=i/11==side ? 0 : 46000*d;
        }
        g.x=g.squad[g.owner].x=21000*flank;
        g.y=g.squad[g.owner].y=39000*d;
        int back=side*11+(wing==6 ? 1 : 2);
        g.squad[back].x=29000*flank;
        g.squad[back].y=42000*d;
        g.tick=47; g.age=47;
        return g;
    }

    [TestCase(1,0,6)]
    [TestCase(2,0,10)]
    [TestCase(1,1,10)]
    [TestCase(2,1,6)]
    public void WideCarrierReleasesAnOnsideOverlappingBack(int half,int side,int wing)
    {
        var g=WideBall(half,side,wing);
        g.delegated=true;
        g.Step();
        Assert.AreEqual(MatchAction.Pass,g.lastMove);
        Assert.AreEqual(side*11+(wing==6 ? 1 : 2),g.receiver);
        Assert.False(g.ChoosingRun);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void OffsideOverlapLeavesTheDelayedCutbackAvailable(int half)
    {
        var g=WideBall(half,0,6);
        int d=g.Direction(0);
        g.squad[1].y=48000*d;
        g.squad[7].x=5000*d;
        g.squad[7].y=29000*d;
        g.squad[7].vy=50*d;
        g.squad[14].x=g.x;
        g.squad[14].y=g.y+2200*d;
        Assert.AreEqual(7,g.CutbackRunner());
        g.delegated=true;
        g.Step();
        Assert.AreEqual(MatchAction.Cutback,g.lastMove);
        Assert.AreEqual(7,g.receiver);
        // The release lands on a six-tick planning boundary. Use the replanned stride.
        var runner=g.squad[7];
        Assert.AreNotEqual(50*d,runner.vy);
        Assert.AreEqual(runner.y+12*runner.vy,g.targetY);
        Assert.AreEqual(runner.x+12*runner.vx,g.targetX);
        Assert.AreEqual(28441*d,g.targetY);
        Assert.Zero(g.rise);
    }

    [Test]
    public void ManualOverlapLeavesSteeringLiveAcrossSaveAndEndsOnInterception()
    {
        var g=WideBall(1,0,6);
        g.pending=true;
        Assert.True(g.Deliver(1,MatchAction.Pass,75));
        Assert.True(g.ChoosingRun);
        g=Restore(g);
        Assert.True(g.ChoosingRun);
        g.squad[14].x=g.x;
        g.squad[14].y=g.y;
        g.Step();
        Assert.AreEqual(14,g.owner);
        Assert.False(g.ChoosingRun);
    }

    [Test]
    public void ScreenedLateRunnerDoesNotOverrideExplicitDirection()
    {
        var g=WideBall(1,0,6);
        g.squad[7].x=5000; g.squad[7].y=29000;
        g.squad[14].x=13000; g.squad[14].y=34000;
        Assert.AreEqual(-1,g.CutbackRunner());
        g.pending=true;
        Assert.True(g.Deliver(7,MatchAction.Cutback,75));
        Assert.AreEqual(29000,g.targetY);
        Assert.AreEqual(5000,g.targetX);
    }

    [TestCase(1,0,7)]
    [TestCase(2,0,9)]
    [TestCase(1,1,9)]
    [TestCase(2,1,7)]
    public void CentralSupportSplitsByActorAndDrawsHoldingMidfielder(int half,int side,int fast)
    {
        var g=WideBall(half,side,6);
        g.delegated=true; g.age=0;
        int d=g.Direction(side),start=side*11,opposite=(1-side)*11;
        g.x=g.squad[g.owner].x=0;
        g.y=g.squad[g.owner].y=23000*d;
        for(int k=7;k<=9;k+=2)
        {
            g.squad[start+k].x=(k==7 ? -10500 : 10500)*d;
            g.squad[start+k].y=23000*d;
            g.SetRunner(g.squad[start+k].id,k==fast ? 90 : 50,70);
        }
        g.squad[opposite+3].y=27000*d;
        g.squad[opposite+4].y=29000*d;
        g.squad[opposite+5].y=23000*d;
        g.squad[opposite+5].x=(fast==7 ? -8000 : 8000)*d;
        g=Restore(g);
        g.Step();
        Assert.Greater(g.squad[start+fast].vy*d,0);
        Assert.Less(g.squad[start+16-fast].vy*d,0);
        Assert.Greater(g.squad[opposite+5].vy*d,0);
        Assert.Greater(g.squad[opposite+5].vx*d*(fast==7 ? -1 : 1),0);
        Assert.Less(g.squad[opposite+3].vy*d,0);
    }

    [Test]
    public void EqualPaceRunPreferenceTravelsWithTheFootballer()
    {
        var g=WideBall(1,0,6);
        g.delegated=true; g.age=0;
        g.x=g.squad[g.owner].x=0;
        g.y=g.squad[g.owner].y=g.squad[7].y=g.squad[9].y=23000;
        g.footballers=new string[32];
        int left=g.squad[7].id-1,right=g.squad[9].id-1;
        g.footballers[left]="club-a";
        g.footballers[right]="club-n";
        var swapped=Restore(g);
        swapped.footballers[right]=g.footballers[left];
        swapped.footballers[left]=g.footballers[right];
        g.Step(); swapped.Step();
        Assert.Less(g.squad[7].vy*g.squad[9].vy,0);
        Assert.Less(g.squad[7].vy*swapped.squad[7].vy,0);
        Assert.Less(g.squad[9].vy*swapped.squad[9].vy,0);
    }

    [TestCase(1,true)]
    [TestCase(2,true)]
    [TestCase(1,false)]
    public void FinalPassHasOneRatingCategoryThroughSaveAndFinish(int half,bool goal)
    {
        var g=FinishingChance(half,0,false);
        int d=g.Direction(0);
        g.owner=-1; g.lastKicker=FullMatch.User; g.receiver=8;
        g.lastMove=MatchAction.Pass;
        g.originX=g.x=900; g.targetX=0;
        g.originY=g.targetY=g.y;
        g.duration=1;
        g.Step();
        Assert.AreEqual(8,g.owner);
        Assert.AreEqual(1,g.completed);
        Assert.AreEqual(61,g.Rating);
        g=Restore(g);
        g.tick=g.age=59;
        g.Step();
        Assert.True(g.shot);
        Assert.AreEqual(1,g.createdShotsV1);
        Assert.AreEqual(62,g.Rating);
        g=Restore(g);
        // Isolate score attribution from the keeper and random placement.
        g.recovery[11]=g.tick+120;
        g.targetX=goal ? 0 : 6000;
        g.targetY=52111*d; g.rise=550;
        for(int i=0;i<100 && g.shot;i++) g.Step();
        Assert.AreEqual(goal ? 1 : 0,g.goals[0]);
        Assert.AreEqual(goal ? 1 : 0,g.assistsV1);
        Assert.Zero(g.scored);
        Assert.Zero(g.finalReceiverV1);
        Assert.AreEqual(goal ? 67 : 62,g.Rating);
    }

    [Test]
    public void ExtraPassEndsAssistEligibility()
    {
        var g=FinishingChance(1,0,true);
        g.finalReceiverV1=g.squad[g.owner].id;
        g.Step();
        Assert.AreEqual(MatchAction.Pass,g.lastMove);
        Assert.Zero(g.finalReceiverV1);
        Assert.Zero(g.createdShotsV1);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ExposedTouchAtEightMetresTriggersKilnbridgeButNotGlasswater(int half)
    {
        var g=WideBall(half,0,7);
        g.age=0; g.delegated=true;
        int d=g.Direction(0);
        g.x=g.squad[7].x=28000*d;
        g.y=g.squad[7].y=12000*d;
        g.squad[14].x=g.x;
        g.squad[14].y=g.y+8000*d;
        var patient=Restore(g);
        patient.themV1=g.usV1;
        Assert.AreEqual(6850,g.PressRadius(0));
        Assert.AreEqual(9440,g.PressRadius(1));
        Assert.AreEqual(24240,g.WingLane(0));
        Assert.AreEqual(20500,g.WingLane(1));
        g.Step(); patient.Step();
        Assert.Greater(-d*g.squad[14].vy,-d*patient.squad[14].vy);
        Assert.AreEqual(g.random,patient.random);
    }

    [TestCase(64,0,1,0,0)]
    [TestCase(65,0,1,0,1)]
    [TestCase(75,1,0,0,-1)]
    [TestCase(82,2,1,-2,2)]
    [TestCase(85,0,1,1,0)]
    [TestCase(87,0,1,2,-2)]
    public void RoleChangeWaitsForTheNoticeAndUsesAggregate(int minute,int us,int them,int lead,int expected)
    {
        var g=FullMatch.Start(872101);
        g.period=2; g.periodTick=(minute-45)*60*FullMatch.Hz;
        g.returnLeg=lead!=0; g.aggregateLead=lead;
        g.goals[0]=us; g.goals[1]=them; g.hold=300;
        g.Step();
        Assert.AreEqual(expected!=0,g.TacticalNotice);
        Assert.Zero(g.Intent(0));
        g=Restore(g);
        int revision=g.roleRevisionTick;
        for(int i=0;i<180;i++) g.Step();
        Assert.AreEqual(expected,g.Intent(0));
        Assert.AreEqual(-expected,g.Intent(1));
        Assert.AreEqual(revision,g.roleRevisionTick);
        Assert.False(g.TacticalNotice);
    }

    [Test]
    public void TacticalRevisionWaitsForABreakAndResetsAfterEqualiser()
    {
        var g=ThroughFlight(2,0);
        g.periodTick=25*60*FullMatch.Hz;
        g.goals[1]=1; g.Step();
        Assert.Zero(g.roleRevisionTick);
        g=FullMatch.Start(872101);
        g.period=2; g.periodTick=25*60*FullMatch.Hz;
        g.goals[1]=1; g.hold=450;
        for(int i=0;i<185;i++) g.Step();
        Assert.AreEqual(1,g.Intent(0));
        g.goals[0]=1; g.Step();
        Assert.True(g.TacticalNotice);
        StringAssert.Contains("LEVEL",g.Instruction);
        for(int i=0;i<180;i++) g.Step();
        Assert.Zero(g.Intent(0));
    }

    static FullMatch ThroughFlight(int half,int side)
    {
        var g=FullMatch.Start(872101);
        g.period=half; g.team=side; g.delegated=true;
        g.hold=0; g.restart=g.launchRestart=Restart.None;
        int d=g.Direction(side),back=(1-side)*11+3;
        g.owner=-1; g.lastKicker=side*11+5; g.receiver=side*11+8;
        g.lastMove=MatchAction.Through;
        g.tick=119; g.lastPlanTick=114; g.flight=12; g.duration=60;
        g.x=g.originX=g.targetX=0;
        g.originY=17860*d; g.y=22000*d; g.targetY=38560*d;
        for(int i=0;i<22;i++) { g.squad[i].x=30000; g.squad[i].y=0; }
        g.squad[g.receiver].x=0; g.squad[g.receiver].y=34000*d;
        g.squad[back].x=1800*d; g.squad[back].y=28210*d; g.squad[back].vx=-90*d;
        g.squad[back+1].x=9000*d; g.squad[back+1].y=32000*d;
        return g;
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void OneBackInterceptsWhileTheOtherTracksGoalSide(int half,int side)
    {
        var g=ThroughFlight(half,side);
        int back=(1-side)*11+3,d=g.Direction(side);
        var redirected=Restore(g);
        redirected.targetX=6000*d;
        g.Step(); redirected.Step();
        Assert.AreEqual(-1,g.owner);
        Assert.Less(g.squad[back].vx*d,-90);
        Assert.Greater(g.squad[back+1].vy*d,0);
        Assert.AreEqual(g.squad[back],redirected.squad[back]);
        Assert.AreEqual(g.squad[back+1],redirected.squad[back+1]);
        var copy=Restore(g);
        for(int i=0;i<25 && g.owner<0;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(back,g.owner);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [Test]
    public void RecoveringBackCannotWinTheThroughBall()
    {
        var g=ThroughFlight(1,0);
        g.recovery[14]=g.tick+90;
        for(int i=0;i<60 && g.owner<0;i++) g.Step();
        Assert.AreEqual(8,g.owner);
    }

    [TestCase(0)]
    [TestCase(1)]
    public void ThroughBallPlacementRespondsToPressureAndPasserSkill(int side)
    {
        var open=SplitChance(1,side);
        var pressed=Restore(open);
        int marker=(1-side)*11+4;
        pressed.squad[marker].x=0;
        pressed.squad[marker].y=pressed.y-1800*pressed.Direction(side);
        var skilled=Restore(pressed);
        int id=pressed.squad[pressed.owner].id;
        pressed.SetThroughPassing(id,40);
        skilled.SetThroughPassing(id,90);
        var copy=Restore(pressed);
        open.Step(); pressed.Step(); skilled.Step(); copy.Step();
        Assert.AreEqual(MatchAction.Through,pressed.lastMove);
        Assert.Greater(pressed.deliverySpread,skilled.deliverySpread);
        Assert.Greater(skilled.deliverySpread,open.deliverySpread);
        Assert.AreEqual(pressed.requestedPassY,skilled.requestedPassY);
        Assert.AreEqual(pressed.random,skilled.random);
        Assert.AreEqual(JsonUtility.ToJson(pressed),JsonUtility.ToJson(copy));
    }

    [Test]
    public void RestoredPassingProfilesCanGrowWithoutLosingRatings()
    {
        var g=FullMatch.Start(872101);
        g.throughPassingV1=new[]{81};
        g=Restore(g);
        g.SetThroughPassing(32,55);
        Assert.AreEqual(81,g.throughPassingV1[0]);
        Assert.AreEqual(55,g.throughPassingV1[31]);
    }

    static FullMatch SplitChance(int half,int side)
    {
        var g=WideBall(half,side,5);
        int d=g.Direction(side),nine=side*11+8;
        g.delegated=true; g.tick=g.age=59;
        g.x=g.squad[g.owner].x=0;
        g.y=g.squad[g.owner].y=19000*d;
        g.squad[nine].x=3000*d;
        g.squad[nine].y=29000*d;
        return g;
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    public void SlipPassUsesReachableLeadAndSurvivesReload(int half,int side)
    {
        var g=SplitChance(half,side);
        int d=g.Direction(side),nine=side*11+8;
        g.Step();
        Assert.AreEqual(MatchAction.Through,g.lastMove);
        Assert.AreEqual(nine,g.receiver);
        int lead=(g.targetY-g.squad[nine].y)*d-g.squad[nine].vy*d*PassDrill.Reaction;
        Assert.That(lead,Is.InRange(1800,5199));
        var copy=Restore(g);
        for(int i=0;i<90 && g.owner<0;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(nine,g.owner);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase("blocked")]
    [TestCase("offside")]
    [TestCase("recovery")]
    public void DoNotForceSplitPass(string reason)
    {
        var g=SplitChance(1,0);
        if(reason=="blocked") { g.squad[14].x=1500; g.squad[14].y=24500; }
        if(reason=="offside") for(int i=12;i<22;i++) g.squad[i].y=27500;
        if(reason=="recovery") g.recovery[8]=100;
        g.Step();
        Assert.AreEqual(5,g.owner);
    }

    [TestCase(1,0)]
    [TestCase(2,1)]
    public void CutbackCanBeFinishedBeforeTheDefenceResets(int half,int side)
    {
        var g=CutbackFlight(half,side);
        int d=g.Direction(side);
        g.delegated=true;
        g.flight=g.duration-1;
        g.targetY=g.squad[g.receiver].y=37200*d;
        g.x=g.targetX+200*d; g.y=g.targetY;
        g.Step();
        Assert.True(g.cutbackReceiptV1);
        g=Restore(g);
        var marked=Restore(g);
        int marker=(1-side)*11+3;
        marked.squad[marker].x=g.x;
        marked.squad[marker].y=g.y+1900*d;
        for(int i=0;i<18;i++) { g.Step(); marked.Step(); }
        Assert.True(g.shot);
        Assert.False(marked.shot);
        Assert.AreEqual(side==0 ? 1 : 0,g.createdShotsV1);
    }

    [Test]
    public void CutbackGivesTheHumanAChoiceInsideKeyMomentCooldown()
    {
        var g=CutbackFlight(1,0);
        g.lastKicker=10; g.receiver=FullMatch.User;
        g.flight=g.duration-1;
        g.targetY=g.squad[g.receiver].y=37000;
        g.x=g.targetX+200; g.y=g.targetY;
        g.squad[g.receiver].x=g.targetX;
        g.keyMoments=true; g.nextMoment=12000;
        g.Step(); g.Step();
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.True(g.pending);
        Assert.True(g.Choose(MatchAction.Pass));
        Assert.False(g.shot);
    }

    static FullMatch RunOffer(int half)
    {
        var g=WideBall(half,0,7);
        int d=g.Direction(0);
        g.x=g.squad[7].x=0;
        g.y=g.squad[7].y=17000*d;
        g.squad[FullMatch.User].x=9000*d;
        g.squad[FullMatch.User].y=23500*d;
        g.steerY=1000*d;
        g.keyMoments=true;
        g.nextMoment=g.tick+12000;
        return g;
    }

    [TestCase(1)]
    [TestCase(2)]
    public void TimedRunEarnsAnEarlyDeliveryAndARealDecision(int half)
    {
        var g=RunOffer(half);
        g.Step();
        Assert.AreEqual(FullMatch.User,g.receiver);
        Assert.True(g.ReadingWindow && g.readIncoming);
        Assert.Greater((g.targetY-g.squad[FullMatch.User].y)*g.Direction(0),0);
        g.steerY=0;
        g=Restore(g);
        for(int i=0;i<90 && !g.pending;i++) g.Step();
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.True(g.pending && g.tick<g.nextMoment);
    }

    [TestCase("idle")]
    [TestCase("blocked")]
    [TestCase("marked")]
    [TestCase("offside")]
    [TestCase("delegated")]
    [TestCase("recovering")]
    public void CallAloneCannotForceAnEarlyDelivery(string reason)
    {
        var g=RunOffer(1);
        g.Call();
        if(reason=="idle") g.steerY=0;
        if(reason=="blocked") { g.squad[14].x=4500; g.squad[14].y=21000; }
        if(reason=="marked") { g.squad[14].x=9100; g.squad[14].y=24600; }
        if(reason=="offside") for(int i=12;i<22;i++) g.squad[i].y=19000;
        if(reason=="delegated") g.delegated=true;
        if(reason=="recovering") g.recovery[FullMatch.User]=g.tick+90;
        g.Step();
        Assert.AreEqual(7,g.owner);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void OneOfferSurvivesReloadAndOnlyReceiptEarnsImpact(int half)
    {
        var g=RunOffer(half);
        g.age=g.tick=0;
        for(int i=0;i<42;i++) g.Step();
        Assert.AreEqual(1,g.movementV1.offers);
        Assert.Greater(g.movementV1.process,0);
        Assert.LessOrEqual(g.movementV1.process,85);
        Assert.AreEqual(0,g.movementV1.links[8].selected);
        g=Restore(g);
        for(int i=0;i<12 && g.owner==7;i++) g.Step();
        Assert.AreEqual(1,g.movementV1.links[8].recognised);
        Assert.AreEqual(1,g.movementV1.links[8].selected);
        Assert.AreEqual(0,g.movementV1.reached);
        g.steerY=0;
        g=Restore(g);
        for(int i=0;i<90 && !g.pending;i++) g.Step();
        Assert.AreEqual(1,g.movementV1.offers);
        Assert.AreEqual(1,g.movementV1.links[8].reached);
        Assert.AreEqual(1,g.movementV1.reached);
    }

    [TestCase("idle")]
    [TestCase("delegated")]
    [TestCase("offside")]
    public void NoCreditForIneligibleRuns(string reason)
    {
        var g=RunOffer(1);
        g.age=g.tick=0;
        if(reason=="idle") g.steerY=0;
        if(reason=="delegated") g.delegated=true;
        if(reason=="offside") for(int i=11;i<22;i++) g.squad[i].y=17000;
        for(int i=0;i<42;i++) g.Step();
        Assert.AreEqual(0,g.movementV1.offers);
        Assert.AreEqual(reason=="offside",g.movementV1.offsideMinute>0);
    }

    [Test]
    public void OnlyRehearsedPartnerCanReturnEarlier()
    {
        int Release(int actor,int bonus)
        {
            var g=ShortLink(1);
            g.squad[7].id=actor;
            g.partnerReadV1=bonus;
            g.steerY=1000;
            int start=g.tick;
            while(g.owner==7 && g.tick-start<40) g.Step();
            Assert.True(g.returningV1);
            return g.tick-start;
        }
        int ordinary=Release(9,0);
        Assert.AreEqual(ordinary,Release(23,6));
        Assert.AreEqual(ordinary-6,Release(9,6));
    }

    static FullMatch FlankBall(int half)
    {
        var g=WideBall(half,0,7);
        int d=g.Direction(0);
        g.age=0; g.tick=5;
        g.x=g.squad[7].x=2000*d; g.y=g.squad[7].y=21000*d;
        g.squad[6].x=8000*d; g.squad[6].y=28000*d;
        g.squad[8].x=16000*d; g.squad[8].y=33000*d;
        g.squad[13].x=9000*d; g.squad[13].y=27000*d;
        for(int i=14;i<=15;i++)
        {
            g.squad[i].x=-5500*d;
            g.squad[i].y=21000*d;
        }
        g.steerX=1000*d;
        g.Step();
        return g;
    }

    [TestCase(1,true)]
    [TestCase(2,true)]
    [TestCase(1,false)]
    public void OnlyAMarkerFollowingIntoAnOpenLaneCounts(int half,bool clear)
    {
        var g=FlankBall(half);
        Assert.AreEqual(8,g.flankV1.receiver);
        int d=g.Direction(0);
        g.squad[6].x=16200*d;
        for(int i=0;i<18;i++) g.Step();
        Assert.True(g.flankV1.followed);
        Assert.Zero(g.flankV1.decoys);
        g=Restore(g);
        g.squad[13].x=14500*d;
        if(!clear) { g.squad[16].x=9000*d; g.squad[16].y=27000*d; }
        for(int i=0;i<12;i++) g.Step();
        Assert.AreEqual(clear ? 1 : 0,g.flankV1.decoys);
    }

    [Test]
    public void DefenderAlreadyMovingOutsideDoesNotProveADecoy()
    {
        var g=FlankBall(1);
        g.flankV1.markerVx=80;
        g.squad[6].x=16200;
        for(int i=0;i<18;i++) g.Step();
        g.squad[13].x=14500;
        for(int i=0;i<12;i++) g.Step();
        Assert.False(g.flankV1.followed);
        Assert.Zero(g.flankV1.decoys);
    }

    [TestCase(85,false,10000)]
    [TestCase(70,false,7500)]
    [TestCase(85,true,4500)]
    public void PasserProfileShapesTheOverlap(int skill,bool rival,int depth)
    {
        var g=FlankBall(1);
        g.steerX=-1000;
        g.squad[6].x=5500;
        g.throughPassingV1=new int[32];
        g.throughPassingV1[7]=skill;
        if(rival) g.rivalShirtsV1=1<<8;
        for(int i=0;i<12;i++) g.Step();
        Assert.AreEqual(1,g.flankV1.overlaps);
        Assert.AreEqual(depth,g.flankV1.supportDepth);
    }

    [TestCase(14,1)]
    [TestCase(28,0)]
    public void RepeatedRunReadStaysWithDefender(int actor,int expected)
    {
        var g=FlankBall(1);
        g.flankV1.trend=2; g.flankV1.reader=14; g.flankV1.expires=500;
        g.squad[13].id=actor;
        g=Restore(g);
        for(int i=0;i<12;i++) g.Step();
        Assert.AreEqual(expected,g.flankV1.anticipations);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void RecoveringWingerMustCloseAPreviouslyOpenLane(bool open)
    {
        var g=WideBall(1,1,7);
        g.age=0; g.tick=5;
        g.x=g.squad[18].x=1000; g.y=g.squad[18].y=0;
        g.squad[19].x=11000; g.squad[19].y=-12000;
        g.squad[6].x=6000; g.squad[6].y=-1000;
        if(!open) { g.squad[4].x=6000; g.squad[4].y=-6000; }
        g.steerY=-1000;
        g.Step();
        g.squad[6].y=-6000;
        for(int i=0;i<12;i++) g.Step();
        Assert.AreEqual(open ? 1 : 0,g.flankV1.recoveries);
    }

    static FullMatch ShortLink(int half)
    {
        var g=WideBall(half,0,FullMatch.User);
        int d=g.Direction(0);
        g.x=g.squad[FullMatch.User].x=8000*d;
        g.y=g.squad[FullMatch.User].y=g.squad[7].y=20000*d;
        g.pending=g.keyMoments=true;
        Assert.True(g.Deliver(7,MatchAction.Pass,75));
        Assert.True(g.ChoosingRun);
        for(int i=0;i<60 && g.owner<0;i++) g.Step();
        Assert.AreEqual(7,g.owner);
        return g;
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ForwardRunLinksThroughTheMomentCooldown(int half)
    {
        var g=Restore(ShortLink(half));
        g.steerY=g.Direction(0)*1000;
        for(int i=0;i<40 && g.owner==7;i++) { Assert.True(g.LinkedPlay); g.Step(); }
        Assert.True(g.returningV1 && g.ReadingWindow);
        g.steerY=0;
        g=Restore(g);
        for(int i=0;i<80 && !g.pending;i++) { Assert.True(g.LinkedPlay); g.Step(); }
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.True(g.pending && g.tick<g.nextMoment);
        Assert.True(g.Choose(MatchAction.Carry));
        Assert.True(g.LinkedPlay);
    }

    [TestCase("idle")]
    [TestCase("blocked")]
    [TestCase("offside")]
    public void PartnerCanDeclineTheReturn(string reason)
    {
        var g=ShortLink(1);
        if(reason!="idle") g.Call();
        for(int n=0;n<40;n++)
        {
            if(reason=="blocked")
            {
                g.squad[14].x=(g.x+g.squad[FullMatch.User].x)/2;
                g.squad[14].y=(g.y+g.squad[FullMatch.User].y)/2;
            }
            if(reason=="offside")
            {
                int d=g.Direction(0);
                for(int i=12;i<22;i++) g.squad[i].y=10000*d;
                g.squad[FullMatch.User].y=g.y+4000*d;
                Assert.AreNotEqual(0,g.OffsideMask(0)&(1<<FullMatch.User));
            }
            g.Step();
            Assert.AreEqual(7,g.owner);
        }
    }

    [Test]
    public void ParryToShooterKeepsControlUntilNewShot()
    {
        var g=IncomingStrike(1,480,true,980);
        g.rise=1300;
        g.Step();
        Assert.True(g.FollowingShot);
        for(int i=0;i<22;i++) if(i!=FullMatch.User) g.recovery[i]=g.tick+150;
        g.squad[FullMatch.User].x=g.targetX;
        g.squad[FullMatch.User].y=g.targetY;
        for(int n=0;n<120 && !g.pending;n++) { Assert.True(g.LinkedPlay); g.Step(); }
        Assert.True(g.pending && g.secondChance);
        int shots=g.shots[0];
        Assert.True(g.Choose(MatchAction.Shoot));
        Assert.AreEqual(shots+1,g.shots[0]);
        Assert.True(g.LinkedPlay);
    }

    static FullMatch OpenDelivery()
    {
        var g=FullMatch.Start(872101);
        g.hold=0; g.restart=Restart.None; g.owner=-1; g.team=0;
        g.lastKicker=7; g.receiver=FullMatch.User;
        g.x=g.originX=10000; g.targetX=g.squad[FullMatch.User].x=20000;
        g.y=g.originY=g.targetY=g.squad[FullMatch.User].y=0;
        g.duration=40;
        for(int i=0;i<22;i++) if(i!=FullMatch.User) g.squad[i].y=-20000;
        return g;
    }

    [TestCase(true)]
    [TestCase(false)]
    public void FirstTimeKickSurvivesReloadAndOnlyFiresAtContact(bool shoot)
    {
        var g=OpenDelivery();
        Assert.True(shoot ? g.QueueShot(-440,250,82,ShotMethod.Power) : g.QueuePass(8,70));
        Assert.False(g.PrepareTouch(MatchAction.Carry,0,1000));
        Assert.False(g.QueuePass(9,65));
        Assert.Zero(g.decisions);
        g=Restore(g);
        for(int i=0;i<44 && g.decisions==0;i++) g.Step();
        Assert.AreEqual(1,g.decisions);
        Assert.AreEqual(FullMatch.User,g.lastKicker);
        Assert.False(g.TouchPrepared);
        if(shoot)
        {
            Assert.True(g.shot);
            Assert.AreEqual(82,g.shotPower);
            Assert.AreEqual(ShotMethod.Power,g.method);
        }
        else Assert.AreEqual(8,g.receiver);
    }

    [Test]
    public void InterceptionCancelsFirstTimeShot()
    {
        var g=OpenDelivery();
        Assert.True(g.QueueShot(0,0,110,ShotMethod.Normal));
        g.squad[14].x=14000; g.squad[14].y=0;
        for(int i=0;i<40 && g.owner<0;i++) g.Step();
        Assert.GreaterOrEqual(g.owner,11);
        Assert.False(g.TouchPrepared);
        Assert.Zero(g.shots[0]);
        Assert.Zero(g.decisions);
    }

    [Test]
    public void QuietReceiptPlaysThroughUntilTheMarkerArrives()
    {
        var g=OpenDelivery();
        for(int i=0;i<44;i++) g.Step();
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.False(g.pending);
        g.squad[14].x=g.x;
        g.squad[14].y=g.y+1100;
        g.Step();
        Assert.True(g.pending);
        Assert.True(g.Choose(MatchAction.Cushion));
        g.Step();
        Assert.False(g.pending);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void ScanRequestsOnlyTheCurrentPassAcrossSave(bool intercepted)
    {
        var g=OpenDelivery();
        Assert.True(g.ReadingWindow);
        g.RequestReception();
        g=Restore(g);
        Assert.True(g.readIncoming);
        if(intercepted) { g.squad[14].x=g.x; g.squad[14].y=g.y; }
        for(int i=0;i<42 && g.owner<0;i++) g.Step();
        Assert.AreEqual(intercepted ? 14 : FullMatch.User,g.owner);
        g.Step();
        Assert.False(g.readIncoming);
        Assert.AreEqual(!intercepted,g.pending);
    }

    [TestCase(MatchAction.Carry)]
    [TestCase(MatchAction.Push)]
    [TestCase(MatchAction.Cushion)]
    public void PrepareGroundContactOnceAcrossReload(MatchAction action)
    {
        var g=OpenDelivery();
        Assert.True(g.PrepareTouch(MatchAction.Cushion,0,0));
        Assert.True(g.PrepareTouch(action,-600,800));
        Assert.False(g.PrepareTouch(MatchAction.Shoot,0,0));
        Assert.AreEqual(-1,g.owner);
        Assert.Zero(g.decisions);
        var loaded=Restore(g);
        for(int i=0;i<42 && g.decisions==0;i++) { g.Step(); loaded.Step(); }
        Assert.AreEqual(1,g.decisions);
        Assert.AreEqual(action,g.lastMove);
        Assert.False(g.pending || g.TouchPrepared || g.readIncoming);
        if(action==MatchAction.Push) Assert.True(g.touchRace && g.targetX<g.originX);
        if(action==MatchAction.Carry) Assert.AreEqual(-600,g.carryX);
        for(int i=0;i<10;i++) { g.Step(); loaded.Step(); }
        Assert.AreEqual(1,g.decisions);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(loaded));
    }

    [Test]
    public void NoPreparedTouchAfterInterceptionOrDelegation()
    {
        var g=OpenDelivery();
        g.lastMove=MatchAction.Loft;
        Assert.False(g.PrepareTouch(MatchAction.Carry,-500,0));
        g.lastMove=MatchAction.Pass;
        Assert.True(g.PrepareTouch(MatchAction.Carry,-500,0));
        var sim=Restore(g);
        sim.delegated=true;
        sim.Step();
        Assert.False(sim.TouchPrepared);
        g.squad[14].x=g.x; g.squad[14].y=g.y;
        g.Step();
        Assert.AreEqual(14,g.owner);
        Assert.False(g.TouchPrepared || g.readIncoming);
        Assert.Zero(g.decisions);
    }

    [Test]
    public void ReadingWindowHonoursTheClockModeAndPlayerCall()
    {
        var g=OpenDelivery();
        g.duration=73;
        Assert.False(g.ReadingWindow);
        g.flight++;
        Assert.True(g.ReadingWindow);
        g.keyMoments=true;
        Assert.False(g.ReadingWindow);
        g.Call();
        Assert.True(g.ReadingWindow);
        g.delegated=true;
        Assert.False(g.ReadingWindow);
    }

    [Test]
    public void RearChallengeCannotStealDuringDirectedCarry()
    {
        var g=OpenDelivery();
        for(int i=0;i<44;i++) g.Step();
        g.age=32;
        g.squad[14].x=g.x;
        g.squad[14].y=g.y-450;
        g.Step();
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        g.Step();
        Assert.AreEqual(FullMatch.User,g.owner);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void MarkerHoldsGoalSideAndCoverMovesInside(int half)
    {
        var g=FullMatch.Start(872101);
        g.period=half;
        g.delegated=true;
        g.hold=0; g.restart=Restart.None;
        g.owner=7; g.team=0; g.tick=5;
        int d=g.Direction(0);
        for(int i=11;i<22;i++) g.squad[i].y=-30000*d;
        g.squad[7].x=g.x=18000;
        g.squad[7].y=g.y=0;
        g.squad[14].x=17350; g.squad[14].y=1750*d;
        g.squad[15].x=18000; g.squad[15].y=3200*d;
        g.Step();
        Assert.AreEqual(7,g.owner);
        Assert.Zero(g.squad[14].vy);
        Assert.Less(g.squad[14].faceY*d,0);
        Assert.Less(g.squad[15].vx,0);
        Assert.Greater(g.squad[15].vy*d,0);
    }

    [Test]
    public void RearMarkerCannotStealAndFrontChallengeLockSurvivesSave()
    {
        var g=FullMatch.Start(872101);
        g.delegated=true;
        g.hold=0; g.restart=Restart.None;
        g.owner=7; g.team=0; g.tick=31; g.age=30;
        g.squad[7].x=g.x=g.squad[14].x=10000;
        g.squad[7].y=g.y=0;
        g.squad[14].y=-500;
        g.Step();
        Assert.AreEqual(7,g.owner);
        Assert.Zero(g.nextChallenge);
        g.squad[14].y=400;
        g.nextChallenge=g.tick+30;
        var copy=Restore(g);
        Assert.AreEqual(g.nextChallenge,copy.nextChallenge);
        int random=copy.random;
        copy.Step();
        Assert.AreEqual(7,copy.owner);
        Assert.AreEqual(random,copy.random);
    }

    [TestCase(4600,1200,Setback.Wide,"Shot wide")]
    [TestCase(4600,3100,Setback.Over,"Over the bar")]
    [TestCase(0,3100,Setback.Over,"Over the bar")]
    public void MissCueAndResultAgreeAfterGoalKickReset(int x,int rise,Setback cue,string result)
    {
        var g=FullMatch.Start(872101,Situation.Penalty);
        Assert.True(g.Choose(MatchAction.Shoot));
        g.targetX=x; g.rise=rise;
        g.squad[11].x=-25000;
        Setback? shown=null;
        g.SetbackShown+=(frame,kind,opponent)=>shown=kind;
        for(int i=0;i<160 && !shown.HasValue;i++) g.Step();
        Assert.AreEqual(cue,shown);
        Assert.AreEqual(result,g.news);
        Assert.AreEqual(result,Restore(g).news);
        Assert.Zero(g.goals[0]);
    }

    [TestCase(Setback.Dispossessed)]
    [TestCase(Setback.Interception)]
    [TestCase(Setback.MissedTackle)]
    [TestCase(Setback.Save)]
    [TestCase(Setback.Wide)]
    public void SetbackFramePreservesContactAndCannotChangeTheResult(Setback expected)
    {
        var g=FullMatch.Start(872101,expected==Setback.MissedTackle ? Situation.Press :
            expected==Setback.Save || expected==Setback.Wide ? Situation.Penalty : Situation.Escape);
        if(expected==Setback.MissedTackle) Assert.True(g.Choose(MatchAction.Tackle));
        else if(expected==Setback.Dispossessed || expected==Setback.Interception)
        {
            g.squad[14].x=g.x;
            g.squad[14].y=g.y+220;
            g.age=28;
            Assert.True(g.Choose(expected==Setback.Dispossessed ? MatchAction.Carry : MatchAction.Pass));
        }
        else
        {
            Assert.True(g.Choose(MatchAction.Shoot,0));
            if(expected==Setback.Wide) g.targetX=4600;
        }
        var control=Restore(g);
        FullMatch frame=null;
        g.SetbackShown+=(sample,kind,opponent)=>{
            Assert.AreEqual(expected,kind);
            Assert.IsNull(frame);
            frame=sample;
            Assert.AreNotSame(g.squad,sample.squad);
            if(expected!=Setback.Wide) Assert.GreaterOrEqual(opponent,11);
        };
        for(int i=0;i<160 && frame==null;i++) { g.Step(); control.Step(); }
        Assert.IsNotNull(frame);
        if(expected==Setback.Wide) Assert.Greater(frame.y,52110);
        Assert.AreEqual(JsonUtility.ToJson(control),JsonUtility.ToJson(g));
    }

    [Test]
    public void ExcessPowerMissesOnEitherSideEvenAfterRestore()
    {
        foreach(var scenario in new[]{Situation.Finish,Situation.FreeKick,Situation.Penalty,Situation.Shootout})
        foreach(int side in new[]{-850,0,850})
        foreach(ShotMethod method in System.Enum.GetValues(typeof(ShotMethod)))
        {
            var game=FullMatch.Start(872101,scenario);
            Assert.True(game.Choose(MatchAction.Shoot,side,900,101,method));
            Assert.True(game.overhit);
            Assert.Greater(System.Math.Abs(game.targetX),3550);
            game=Restore(game);
            for(int i=0;i<240 && game.shot && !game.finished && !game.pending;i++) game.Step();
            Assert.Zero(game.scored);
            Assert.Zero(game.penGoals[0]);
        }
        Assert.False(IsolatedShot(872101,12,100).overhit);
    }

    [Test]
    public void TimeoutRetainsClockAcrossSaveAndConsumesOneDecision()
    {
        var game=FullMatch.Start(872101,Situation.Finish);
        game.decisionElapsed=2.75;
        game=Restore(game);
        Assert.AreEqual(2.75,game.decisionElapsed);
        Assert.True(game.Timeout());
        Assert.AreEqual(MatchAction.Cushion,game.lastMove);
        Assert.Zero(game.decisionElapsed);
        Assert.False(game.Timeout());
    }

    [Test]
    public void OpponentPressureShortensOneSharedWindow()
    {
        var game=FullMatch.Start(872101,Situation.Finish);
        for(int i=11;i<22;i++) game.squad[i].y=0;
        game.squad[1]=game.squad[FullMatch.User];
        Assert.AreEqual(4,game.PressureSeconds);
        Assert.AreEqual(11,game.DecisionSeconds);
        game.squad[11]=game.squad[FullMatch.User];
        Assert.AreEqual(1.6,game.PressureSeconds);
        Assert.AreEqual(5,game.DecisionSeconds);
        game.squad[11].x+=5500;
        Assert.AreEqual(2.8,game.PressureSeconds);
        Assert.AreEqual(8,game.DecisionSeconds);
        game.cards[11]=2;
        Assert.AreEqual(4,game.PressureSeconds);
        Assert.AreEqual(11,game.DecisionSeconds);
        game.shotSelected=true;
        game=Restore(game);
        Assert.False(game.Choose(MatchAction.Pass));
        Assert.True(game.Timeout());
        Assert.True(game.overhit);
    }

    [TestCase(250)]
    [TestCase(650)]
    [TestCase(1000)]
    public void BallRollsBetweenFootfallsAndResumes(int pull)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.y=g.squad[FullMatch.User].y=0;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        Assert.True(g.Choose(MatchAction.Carry,0,pull));
        for(int i=0;i<12;i++) g.Step();
        Assert.True(g.RollingCarry);
        var copy=Restore(g);
        int hits=0;
        for(int i=12;i<39;i++)
        {
            var point=g.TouchPoint;
            var foot=g.rollFootV1;
            int speed=g.rollVyV1;
            g.Step(); copy.Step();
            if(g.DribbleContact)
            {
                Assert.AreNotEqual(foot,g.rollFootV1);
                hits++;
            }
            else
            {
                Assert.AreEqual(point.Y+speed,g.TouchPoint.Y);
                Assert.LessOrEqual(g.rollVyV1,speed);
            }
        }
        Assert.Greater(hits,0);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(0,1000)]
    [TestCase(260,965)]
    [TestCase(-260,965)]
    [TestCase(450,890)]
    [TestCase(707,707)]
    [TestCase(-707,707)]
    [TestCase(0,450)]
    public void UnopposedRunnerKeepsBallOnOrdinaryStrideChanges(int lateral,int forward)
    {
        foreach(int skill in new[]{35,65,90})
        foreach(int entry in new[]{0,105,130})
        foreach(int turn in new[]{9,16,23})
        {
            var g=FullMatch.Start(872101,Situation.Escape);
            g.y=g.squad[FullMatch.User].y=0;
            for(int i=11;i<22;i++) g.squad[i].y=30000;
            g.squad[FullMatch.User].vy=entry;
            g.dribbling=skill;
            g.sprinting=true;
            Assert.True(g.Choose(MatchAction.Carry,0,1000));
            for(int i=0;i<39;i++)
            {
                if(i==turn) { g.steerX=lateral; g.steerY=forward; }
                g.Step();
                var a=g.squad[FullMatch.User];
                Assert.AreEqual(FullMatch.User,g.owner,
                    $"skill {skill} entry {entry} turn {turn} tick {i+1} offset {g.rollXV1-a.x},{g.rollYV1-a.y}");
            }
        }
    }

    [Test]
    public void SprintingPastTheBallLeavesALiveRace()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.y=g.squad[FullMatch.User].y=0;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        g.squad[FullMatch.User].vy=130;
        g.sprinting=true;
        g.dribbling=65;
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        for(int i=0;i<9;i++) g.Step();
        g.steerX=960; g.steerY=280;
        for(int i=0;i<30 && !g.loose;i++) g.Step();
        Assert.True(g.loose && g.touchRace);
        Assert.AreEqual(-1,g.owner);
        Assert.AreEqual(g.rollXV1,g.originX);
        Assert.AreEqual(g.rollYV1,g.originY);
    }

    [Test]
    public void TouchWeightChangesReachAndStrideSurvivesResume()
    {
        FullMatch Sample(MatchAction move,int amount)
        {
            var g=FullMatch.Start(872101,Situation.Escape);
            Assert.True(g.Choose(move,0,amount));
            for(int i=0;i<6;i++) g.Step();
            return g;
        }
        var close=Sample(MatchAction.Carry,250);
        var longTouch=Sample(MatchAction.Carry,1000);
        Assert.True(longTouch.ControllingTouch);
        Assert.Greater(longTouch.TouchPoint.Y-longTouch.y,close.TouchPoint.Y-close.y);
        Assert.Greater(longTouch.stridePhase[FullMatch.User],0);
        var saved=Restore(longTouch);
        for(int i=0;i<19;i++) { saved.Step(); longTouch.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(longTouch),JsonUtility.ToJson(saved));
        var shortPush=Sample(MatchAction.Push,200);
        var longPush=Sample(MatchAction.Push,1000);
        Assert.Greater(longPush.targetY,shortPush.targetY);
    }

    [TestCase(1,false)]
    [TestCase(-1,true)]
    public void ShieldProtectsOnlyTheSideAwayFromTheMarker(int facing,bool retained)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.age=29;
        g.squad[14].x=g.x+850; g.squad[14].y=g.y;
        g.squad[FullMatch.User].faceX=facing*100;
        g.squad[FullMatch.User].faceY=0;
        Assert.True(g.Choose(MatchAction.Shield));
        g.steerX=facing*1000;
        g.Step();
        Assert.AreEqual(retained,g.owner==FullMatch.User);
    }

    static FullMatch Restore(FullMatch game) => JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));

    [Test]
    public void FinishingChangesBothPlacementAndKeeperOutcomes()
    {
        (int goals,int saves,int misses) Sweep(int rating)
        {
            int goals=0,saves=0,misses=0;
            for(int seed=872101;seed<872301;seed++)
            {
                var g=FullMatch.Start(seed,Situation.Penalty);
                g.finishing=rating;
                int random=g.random,preview=g.PlacementSpread(800,900,75,ShotMethod.Normal);
                Assert.AreEqual(random,g.random);
                Assert.True(g.Choose(MatchAction.Shoot,800,900,75));
                Assert.AreEqual(preview,g.shotSpread);
                Assert.AreEqual(3200,g.requestedX);
                for(int i=0;i<100 && g.shot;i++) g.Step();
                goals+=g.goals[0];
                saves+=g.catches+g.parries;
                if(g.keeperOutcome==KeeperOutcome.Wide) misses++;
            }
            return (goals,saves,misses);
        }
        var low=Sweep(35); var high=Sweep(90);
        Assert.Less(high.goals,200,"Even an elite finisher can miss");
        Assert.Greater(high.goals,low.goals);
        Assert.Greater(low.misses,high.misses);
        Assert.Greater(low.saves,high.saves);
    }

    [TestCase(-900,Boot.Left)]
    [TestCase(900,Boot.Right)]
    [TestCase(0,Boot.Left)]
    public void CarrySetsTheFootForBothReleases(int side,Boot foot)
    {
        var g=FullMatch.Start(872101,Situation.Finish);
        g.squad[FullMatch.User].foot="L";
        for(int i=11;i<22;i++) g.recovery[i]=200;
        Assert.True(g.Choose(MatchAction.Carry,side,500));
        for(int i=0;i<45 && !g.pending;i++) g.Step();
        Assert.True(g.pending);
        var pass=Restore(g);
        Assert.True(g.Choose(MatchAction.Shoot,-side,700,75,ShotMethod.Finesse));
        Assert.True(pass.Choose(MatchAction.Pass));
        Assert.AreEqual(foot,g.strikeFoot);
        Assert.AreEqual(foot,pass.strikeFoot);
        Assert.AreEqual(foot==Boot.Left ? -1 : 1,System.Math.Sign(g.bend));
    }

    [Test]
    public void PassSkillsAndScanChangeTheCommittedBall()
    {
        var g=FullMatch.Start(872101,Situation.ThroughBall);
        var stats=new int[24]; System.Array.Fill(stats,55);
        g.SetProfile(FullMatch.User+1,stats);
        int basic=g.DeliveryError(MatchAction.Pass,12000,false);
        foreach(var pair in new[]{(1,MatchAction.Pass),(2,MatchAction.Through),(3,MatchAction.Loft)})
        {
            stats[pair.Item1]=95; g.SetProfile(FullMatch.User+1,stats);
            Assert.Less(g.DeliveryError(pair.Item2,12000,false),basic);
            stats[pair.Item1]=55;
        }
        g.SetProfile(FullMatch.User+1,stats);
        var scanned=Restore(g);
        var memory=new ScanMemory();
        for(int i=0;i<22;i++) if(i!=8 && i!=FullMatch.User) scanned.cards[i]=2;
        memory.ObserveSquad(scanned,8,true);
        Assert.True(scanned.PassFromScan(8,memory,75));
        Assert.True(g.Deliver(8,MatchAction.Pass,75));
        Assert.True(scanned.scannedPass);
        Assert.Less(scanned.deliverySpread,g.deliverySpread);
        Assert.AreNotEqual(g.targetX,scanned.targetX);
    }

    [Test]
    public void DefendingAndReadingSkillsAffectDifferentDecisions()
    {
        FullMatch Profile(int rating)
        {
            var g=FullMatch.Start(872101,Situation.Press);
            var stats=new int[24]; System.Array.Fill(stats,rating);
            g.SetProfile(FullMatch.User+1,stats);
            g.tired[FullMatch.User]=6000000;
            g.Call();
            return Restore(g);
        }
        var rookie=Profile(35); var veteran=Profile(85);
        Assert.Greater(veteran.TackleReach,rookie.TackleReach);
        Assert.Greater(veteran.ContainReach,rookie.ContainReach);
        Assert.Greater(veteran.ScanTicks,rookie.ScanTicks);
        Assert.Greater(veteran.callUntil,rookie.callUntil);
        Assert.Greater(veteran.SprintSpeed,rookie.SprintSpeed);
        Assert.Greater(veteran.TechniqueSkill,rookie.TechniqueSkill);
    }

    [Test]
    public void HeadingAndWeakFootAreIndependentOfFinishing()
    {
        var g=FullMatch.Start(872101,Situation.Aerial);
        for(int i=0;i<180 && !g.pending;i++) g.Step();
        Assert.True(g.inAir);
        var stats=new int[24]; System.Array.Fill(stats,60);
        g.SetProfile(FullMatch.User+1,stats);
        g.ballFoot=Boot.Right; g.squad[FullMatch.User].foot="L";
        var strong=Restore(g);
        strong.weakFoot=95; strong.heading=95;
        Assert.Less(strong.PlacementSpread(800,900,80,ShotMethod.Normal),
            g.PlacementSpread(800,900,80,ShotMethod.Normal));
        Assert.True(g.Choose(MatchAction.Head,600,600));
        Assert.True(strong.Choose(MatchAction.Head,600,600));
        Assert.Less(System.Math.Abs(strong.targetX-2400),System.Math.Abs(g.targetX-2400));
    }

    static FullMatch IsolatedShot(int seed,int metres,int effort)
    {
        var game=FullMatch.Start(seed,Situation.Finish);
        for(int i=0;i<22;i++) if(i!=FullMatch.User && i!=11) game.cards[i]=2;
        game.x=game.squad[FullMatch.User].x=0;
        game.y=game.squad[FullMatch.User].y=52111-metres*1000;
        Assert.True(game.Choose(MatchAction.Shoot,850,1000,effort,ShotMethod.Power));
        return game;
    }

    [Test]
    public void DistanceAndOverchargeIncreaseDispersionWithoutForbiddingLongGoals()
    {
        int Goals(int metres)
        {
            int goals=0;
            for(int seed=872101;seed<872301;seed++)
            {
                var game=IsolatedShot(seed,metres,100);
                for(int t=0;t<300 && game.shot;t++) game.Step();
                goals+=game.goals[0];
            }
            return goals;
        }
        int close=Goals(12),medium=Goals(25),far=Goals(40);
        Assert.Greater(close,medium);
        Assert.Greater(medium,far);
        Assert.Greater(far,0);
        Assert.Less(far,20);
        Assert.Less(IsolatedShot(872101,25,75).shotSpread,IsolatedShot(872101,25,100).shotSpread);
    }

    [Test]
    public void ShooterPlantsThenMovesTowardsTheRebound()
    {
        var game=IsolatedShot(872101,28,80);
        int start=game.squad[FullMatch.User].y;
        for(int i=0;i<16;i++) game.Step();
        Assert.AreEqual(start,game.squad[FullMatch.User].y);
        for(int i=0;i<22;i++) game.Step();
        Assert.Greater(game.squad[FullMatch.User].y,start);
    }

    [Test]
    public void LongStrikeIsRepeatableAndWeakShotsDropShort()
    {
        var game=IsolatedShot(872101,34,100);
        Assert.AreEqual(3400,game.requestedX);
        Assert.AreNotEqual(game.requestedX,game.targetX);
        for(int i=0;i<17;i++) game.Step();
        var copy=Restore(game);
        for(int i=0;i<110;i++) { game.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(game),JsonUtility.ToJson(copy));
        var soft=IsolatedShot(872101,45,20);
        Assert.True(soft.underhit);
        Assert.Less(soft.targetY,52000);
    }

    [Test]
    public void ShotTechniquesKeepTheRequestedSideAndChangeTheFlight()
    {
        foreach(ShotMethod style in System.Enum.GetValues(typeof(ShotMethod)))
        {
            var game=FullMatch.Start(872101,Situation.Penalty);
            // Isolate the technique curve with a clean stationary strike.
            game.finishing=100;
            Assert.True(game.Choose(MatchAction.Shoot,850,1000,91,style));
            Assert.AreEqual(3400,game.targetX*game.Direction(0));
            Assert.AreEqual(style==ShotMethod.LowDriven ? 400 : 2290,game.rise);
            Assert.AreEqual(91,game.shotPower);
            var saved=Restore(game);
            for(int i=0;i<10;i++) { saved.Step(); game.Step(); }
            Assert.AreEqual(JsonUtility.ToJson(game),JsonUtility.ToJson(saved));
        }
    }

    [Test]
    public void PoweredDeliveryCommitsOnlyOnceAndPreservesRestartRules()
    {
        var soft=FullMatch.Start(872101,Situation.ThroughBall);
        var firm=Restore(soft);
        Assert.True(soft.Deliver(8,MatchAction.Through,32));
        Assert.True(firm.Deliver(8,MatchAction.Through,95));
        Assert.Greater(soft.duration,firm.duration);
        Assert.False(firm.Deliver(8,MatchAction.Through,95));
        Assert.False(FullMatch.Start(872101,Situation.Penalty).Deliver(8,MatchAction.Low,90));
    }

    [Test]
    public void SaveBeforeAndAfterStrikeResolvesOnlyOnce()
    {
        var game=FullMatch.Start(872101,Situation.Penalty);
        var before=JsonUtility.ToJson(game);
        for(int i=0;i<600;i++) game.Step();
        Assert.AreEqual(before,JsonUtility.ToJson(game));
        game=Restore(game);
        Assert.False(game.Choose(MatchAction.Pass));
        Assert.True(game.Choose(MatchAction.Shoot,-850,1000,75,ShotMethod.Power));
        Assert.False(game.Choose(MatchAction.Shoot));
        for(int i=0;i<12;i++) game.Step();
        var copy=Restore(game);
        for(int i=0;i<120;i++) { game.Step(); copy.Step(); }
        Assert.AreEqual(1,copy.goals[0]);
        Assert.AreEqual(1,copy.shots[0]);
        Assert.AreEqual(JsonUtility.ToJson(game),JsonUtility.ToJson(copy));
    }

    [Test]
    public void LifecycleEndsSwitchAndNoDuplicateResult()
    {
        var game=FullMatch.Start(872101);
        game.delegated=true;
        for(int i=0;i<190000 && !game.interval;i++) game.Step();
        Assert.True(game.interval);
        Assert.Greater(game.periodTick,FullMatch.Half);
        int end=game.tick;
        game.Step();
        Assert.AreEqual(end,game.tick);
        game.NextHalf();
        Assert.AreEqual(-1,game.Direction(0));
        Assert.AreEqual(1,game.team);
        for(int i=0;i<190000 && !game.finished;i++) game.Step();
        Assert.True(game.finished);
        Assert.AreEqual(22,game.squad.Length);
        for(int side=0;side<2;side++)
        {
            Assert.AreEqual(5,game.subs[side]);
            Assert.LessOrEqual(game.windows[side],3);
            Assert.Greater(game.shots[side],0);
            Assert.Greater(game.passes[side],0);
        }
        string result=JsonUtility.ToJson(game);
        game.Step();
        Assert.AreEqual(result,JsonUtility.ToJson(game));
    }

    [TestCase(0,1)]
    [TestCase(1,-1)]
    public void OffsideLevelAndBallLine(int team,int sign)
    {
        var game=FullMatch.Start(9);
        int start=team*11,other=11-start;
        for(int i=0;i<11;i++) game.squad[other+i].y=sign*30000;
        game.squad[other].y=sign*50000;
        int user=start+6;
        game.squad[user].y=sign*30000;
        Assert.Zero(game.OffsideMask(team)&(1<<user));
        game.squad[user].y+=sign;
        Assert.AreNotEqual(0,game.OffsideMask(team)&(1<<user));
        game.y=sign*32000;
        Assert.Zero(game.OffsideMask(team)&(1<<user));
    }

    [TestCase(Situation.Corner)]
    [TestCase(Situation.Throw)]
    public void ExemptDeliveryAndOnlyOneRelease(Situation situation)
    {
        var game=FullMatch.Start(9,situation);
        Assert.True(game.Choose(MatchAction.Pass));
        Assert.AreEqual(0,game.offside);
        Assert.IsFalse(game.Choose(MatchAction.Through));
        Assert.AreEqual(1,game.passes[0]);
        Assert.AreEqual(Restart.None,game.restart);
    }

    [Test]
    public void AllTrainingStartsReachNoSeven()
    {
        foreach(Situation s in System.Enum.GetValues(typeof(Situation)))
        {
            if(s==Situation.League) continue;
            var game=FullMatch.Start(872101,s);
            for(int i=0;i<1080 && !game.pending;i++) game.Step();
            Assert.True(game.pending,s.ToString());
            Assert.True(game.defending || game.owner==FullMatch.User,s.ToString());
            Assert.AreEqual(s==Situation.Aerial,game.inAir,s.ToString());
        }
    }

    [Test]
    public void ShootoutAlternatesUntilDecidedWithoutChangingRegulationScore()
    {
        var game=FullMatch.Start(872101,Situation.Shootout);
        game.delegated=true;
        for(int i=0;i<30000 && !game.finished;i++)
        {
            game.Step();
            Assert.That(game.penKicks[0]-game.penKicks[1],Is.InRange(0,1));
        }
        Assert.True(game.finished);
        Assert.AreNotEqual(game.penGoals[0],game.penGoals[1]);
        Assert.Zero(game.goals[0]+game.goals[1]);
    }

    static FullMatch CloseShot(int seed,int half,int delay,int reflex)
    {
        var g=FullMatch.Start(seed,Situation.Finish);
        g.scenario=Situation.League;
        g.period=half; g.tick=delay;
        int d=g.Direction(0);
        for(int i=12;i<22;i++) { g.squad[i].x=30000; g.recovery[i]=360; }
        g.squad[11].y=49700*d;
        g.squad[FullMatch.User].x=g.x=0;
        g.squad[FullMatch.User].y=g.y=42111*d;
        g.finishing=90;
        var profile=new int[24];
        System.Array.Fill(profile,65);
        profile[21]=reflex;
        g.SetProfile(12,profile);
        Assert.True(g.Choose(MatchAction.Shoot,800,900,100));
        return g;
    }

    [TestCase(1)]
    [TestCase(2)]
    public void KeeperReactsToObservedFlightOnEveryPlanningPhase(int half)
    {
        for(int phase=0;phase<6;phase++)
        {
            var g=CloseShot(872101,half,phase,65);
            for(int i=0;i<PassDrill.Reaction;i++)
            {
                g.Step();
                Assert.Zero(g.squad[11].x);
            }
            var hidden=Restore(g);
            hidden.targetX=-g.targetX;
            hidden.shotPower=1; hidden.shotSide=-800;
            g.Step(); hidden.Step();
            Assert.Positive(g.squad[11].x*g.Direction(0));
            Assert.AreEqual(g.squad[11],hidden.squad[11],"Same observed path until this step");
            var saved=Restore(g);
            for(int i=0;i<30;i++) { g.Step(); saved.Step(); }
            Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(saved));
        }
    }

    [Test]
    public void ChangingObservedFlightSurvivesReloadWithoutReadingShotStyle()
    {
        var g=CloseShot(872101,1,0,65);
        g.bend=-1700;
        for(int i=0;i<15;i++) g.Step();
        Assert.Positive(g.observedTurnV1);
        var copy=Restore(g);
        copy.method=ShotMethod.Finesse;
        for(int i=0;i<6;i++)
        {
            g.Step(); copy.Step();
            Assert.AreEqual(g.squad[11],copy.squad[11]);
            Assert.AreEqual(g.keeperOutcome,copy.keeperOutcome);
        }
    }

    [Test]
    public void ReflexesMatterButCloseCornersCanStillBeatTheKeeper()
    {
        int Saves(int reflex)
        {
            int saved=0,goals=0;
            for(int i=0;i<100;i++)
            {
                var g=CloseShot(872101+i,1,i%6,reflex);
                for(int j=0;j<90 && g.shot;j++) g.Step();
                Assert.False(g.shot);
                goals+=g.goals[0];
                saved+=g.catches+g.parries;
            }
            Assert.Positive(goals);
            return saved;
        }
        int ordinary=Saves(65);
        Assert.Greater(ordinary,Saves(35));
        Assert.Greater(Saves(90),ordinary);
    }

    [Test]
    public void PassRangeBlendsSkillsAndIgnoresRecoveringPressure()
    {
        var g=FullMatch.Start(872101,Situation.Distribution);
        g.shortPass=95; g.longPass=35;
        for(int i=11;i<22;i++) g.recovery[i]=100;
        int error=g.DeliveryError(MatchAction.Pass,18000,false);
        Assert.That(error,Is.InRange(600,660));
        Assert.LessOrEqual(System.Math.Abs(error-g.DeliveryError(MatchAction.Pass,18001,false)),20);
        int shot=g.PlacementSpread(800,900,75,ShotMethod.Normal);
        g.squad[14].x=g.x;
        g.squad[14].y=g.y+700;
        Assert.AreEqual(error,g.DeliveryError(MatchAction.Pass,18000,false));
        Assert.AreEqual(shot,g.PlacementSpread(800,900,75,ShotMethod.Normal));
        g.recovery[14]=0;
        Assert.Greater(g.DeliveryError(MatchAction.Pass,18000,false),error);
        Assert.Greater(g.PlacementSpread(800,900,75,ShotMethod.Normal),shot);
    }

    [TestCase(MatchAction.Low)]
    [TestCase(MatchAction.Loft)]
    [TestCase(MatchAction.Driven)]
    [TestCase(MatchAction.Early)]
    [TestCase(MatchAction.Cutback)]
    public void CrossTradeoffsPreserveReceiverAndRequestedPoint(MatchAction action)
    {
        var g=FullMatch.Start(872101,Situation.Cross);
        var stats=new int[24];
        System.Array.Fill(stats,65);
        g.SetProfile(7,stats);
        var driven=Restore(g);
        var sprint=Restore(g);
        var skilled=Restore(g);
        sprint.squad[6].vx=140;
        skilled.crossing=90;
        Assert.True(g.Deliver(8,action,75));
        Assert.True(driven.Deliver(8,action,100));
        Assert.True(sprint.Deliver(8,action,75));
        Assert.True(skilled.Deliver(8,action,75));
        foreach(var comparison in new[]{driven,sprint,skilled})
        {
            Assert.AreEqual(8,comparison.receiver);
            Assert.AreEqual(g.requestedPassX,comparison.requestedPassX);
            Assert.AreEqual(g.requestedPassY,comparison.requestedPassY);
            Assert.AreEqual(g.random,comparison.random);
        }
        Assert.Less(driven.duration,g.duration);
        Assert.Greater(driven.deliverySpread,g.deliverySpread);
        Assert.Greater(sprint.deliverySpread,g.deliverySpread);
        Assert.Less(skilled.deliverySpread,g.deliverySpread);
    }

    [Test]
    public void KeeperWaitsForVisibleFlightBeforeCommitting()
    {
        var left=FullMatch.Start(872101,Situation.Penalty);
        var right=Restore(left);
        Assert.True(left.Choose(MatchAction.Shoot,-850,1000,75,ShotMethod.Power));
        Assert.True(right.Choose(MatchAction.Shoot,850,1000,75,ShotMethod.Power));
        for(int i=0;i<12;i++)
        {
            left.Step(); right.Step();
            Assert.AreEqual(left.squad[11],right.squad[11]);
        }
        for(int i=0;i<8;i++) { left.Step(); right.Step(); }
        Assert.Less(left.squad[11].x,right.squad[11].x);
    }

    [TestCase(0,KeeperOutcome.Caught)]
    [TestCase(850,KeeperOutcome.Beaten)]
    [TestCase(1000,KeeperOutcome.Wide)]
    public void CentralCatchCornerAndMiss(int aim,KeeperOutcome expected)
    {
        var game=FullMatch.Start(872101,Situation.Penalty);
        Assert.True(game.Choose(MatchAction.Shoot,aim));
        // Player aim stops inside the posts. Inject an off-target flight like an AI miss.
        if(aim==1000) game.targetX=4600;
        for(int i=0;i<90 && game.shot;i++) game.Step();
        Assert.AreEqual(expected,game.keeperOutcome);
        Assert.AreEqual(expected==KeeperOutcome.Caught ? 1 : 0,game.catches);
        if(expected==KeeperOutcome.Caught) Assert.AreEqual(11,game.owner);
        Assert.AreEqual(expected==KeeperOutcome.Beaten ? 1 : 0,game.goals[0]);
        Assert.False(game.loose);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void LiveParrySurvivesReloadAndCanBeWonByEitherSide(bool attack)
    {
        var game=FullMatch.Start(872101,Situation.Rebound);
        if(!attack) { game.squad[6].x=6100; game.squad[14].x=8600; }
        for(int i=0;i<40 && !game.loose;i++) game.Step();
        Assert.True(game.loose);
        Assert.False(game.finished);
        Assert.AreEqual(-1,game.owner);
        Assert.AreEqual(1,game.parries);
        Assert.Greater(game.recovery[11],game.tick);
        var copy=Restore(game);
        for(int i=0;i<120 && !game.pending && !game.finished;i++) { game.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(game),JsonUtility.ToJson(copy));
        Assert.AreEqual(attack ? FullMatch.User : 14,game.owner);
        Assert.AreEqual(attack,game.secondChance);
        Assert.AreEqual(attack,game.pending);
        Assert.AreEqual(!attack,game.finished);
        if(!attack) return;
        Assert.True(game.Choose(MatchAction.Shoot,850,1000));
        Assert.False(game.Choose(MatchAction.Shoot));
        Assert.AreEqual(2,game.shots[0]);
        for(int i=0;i<90 && !game.finished;i++) game.Step();
        Assert.AreEqual(1,game.goals[0]);
    }

    [Test]
    public void EarlyPokeCostsRecoveryAndCannotRepeat()
    {
        var g=FullMatch.Start(872101,Situation.Press);
        Assert.False(g.Choose(MatchAction.Pass));
        Assert.True(g.Choose(MatchAction.Tackle));
        for(int i=0;i<8;i++) g.Step();
        Assert.AreEqual(1,g.missedPokes);
        Assert.Greater(g.recovery[6],g.tick);
        Assert.False(g.Choose(MatchAction.Tackle));
        int y=g.squad[6].y;
        for(int i=0;i<35;i++) g.Step();
        Assert.AreEqual(y,g.squad[6].y);
        Assert.Zero(g.tackles);
        Assert.False(g.pending);
    }

    [TestCase(1)]
    [TestCase(-1)]
    public void JockeyDelaysThenPokeIsLiveAndResumable(int flank)
    {
        var g=FullMatch.Start(872101,Situation.Press);
        g.squad[6].x*=flank; g.squad[18].x*=flank; g.x*=flank;
        Assert.True(g.Choose(MatchAction.Contain));
        for(int i=0;i<30;i++) g.Step();
        Assert.True(g.pending && g.defending);
        Assert.AreEqual(18,g.owner);
        Assert.Zero(g.tackles);
        Assert.AreEqual(1,g.delays);
        Assert.True(g.Choose(MatchAction.Tackle));
        for(int i=0;i<8 && !g.loose;i++) g.Step();
        Assert.True(g.loose && g.poked);
        Assert.AreEqual(-1,g.owner);
        Assert.AreEqual(1,g.tackles);
        var copy=Restore(g);
        for(int i=0;i<120;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
        Assert.True(g.pending && !g.defending);
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.False(g.secondChance);
        Assert.Zero(g.losses+g.completed);
        Assert.True(g.DefensiveView);
        Assert.True(g.Choose(MatchAction.Pass));
        Assert.False(g.DefensiveView);
    }

    static FullMatch CommittedSlide(int half)
    {
        var g=FullMatch.ChopDrill(872101);
        g.period=half;
        int d=g.Direction(0);
        if(half==2)
        {
            for(int i=0;i<22;i++)
            {
                g.squad[i].x*=-1; g.squad[i].y*=-1;
                g.squad[i].vy*=-1; g.squad[i].faceY*=-1;
            }
            g.x*=-1; g.y*=-1;
        }
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        for(int i=0;i<12;i++) g.Step();
        Assert.True(g.Sliding);
        return g;
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,-1)]
    [TestCase(2,1)]
    public void ChopSurvivesReleaseAndReload(int half,int side)
    {
        var g=CommittedSlide(half);
        int d=g.Direction(0);
        // Isolate the committed tackler from cover arriving in the exit lane.
        for(int i=12;i<22;i++)
            if(i!=g.slideV1.slot) g.squad[i].x=-30000*d;
        int dx=g.slideV1.dx,dy=g.slideV1.dy;
        g.steerX=side*d*1000;
        g.steerY=side==0 ? -d*1000 : 0;
        g.Step();
        Assert.AreEqual(side==0,g.slideV1.backChop);
        g.steerX=g.steerY=0;
        var copy=Restore(g);
        bool sawExit=false;
        for(int i=0;i<45 && !g.pending;i++)
        {
            g.Step();
            copy.Step();
            if(g.CuttingAcross && g.tick==g.slideV1.chop+8)
            {
                var runner=g.squad[FullMatch.User];
                Assert.Greater((side==0 ? g.y-g.TouchPoint.Y : side*(g.TouchPoint.X-g.x))*d,400);
                Assert.Greater((side==0 ? -runner.vy : side*runner.vx)*d,0);
                sawExit=true;
            }
        }
        Assert.True(sawExit);
        Assert.Greater(side==0 ? -g.carryY : side*g.carryX,900);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
        Assert.AreEqual(dx,g.slideV1.dx);
        Assert.AreEqual(dy,g.slideV1.dy);
        Assert.AreEqual(SlideResult.Chopped,g.slideV1.result,$"owner {g.owner}, gap {g.GapTo(g.slideV1.slot)}, finish {g.slideV1.finish}");
        Assert.AreEqual(FullMatch.User,g.owner);
    }

    [TestCase(1,-1)]
    [TestCase(1,1)]
    [TestCase(2,-1)]
    [TestCase(2,1)]
    public void ChopBeatsACommittedSlideAndReloadKeepsTheExit(int half,int side)
    {
        var g=CommittedSlide(half);
        int d=g.Direction(0);
        int path=g.slideV1.dx;
        g.steerX=side*d*1000;
        g.Step();
        var copy=Restore(g);
        for(int i=0;i<45 && !g.pending;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
        Assert.AreEqual(path,g.slideV1.dx);
        Assert.AreEqual(SlideResult.Chopped,g.slideV1.result);
        Assert.AreEqual(FullMatch.User,g.owner);
        Assert.Greater((g.x-8000*d)*side*d,1000);
    }

    [TestCase(-1)]
    [TestCase(1)]
    [TestCase(0)]
    public void LateChopEscapesWithinOneStrideOfTheTackle(int side)
    {
        var g=CommittedSlide(1);
        for(int i=0;i<11;i++) g.Step();
        g.steerX=side*1000;
        g.steerY=side==0 ? -1000 : 0;
        g.Step();
        Assert.Greater(g.slideV1.chop,g.tick);
        for(int i=0;i<12 && g.tick<g.slideV1.chop-1;i++) g.Step();
        Assert.AreEqual(g.slideV1.chop-1,g.tick);
        var defender=g.squad[g.slideV1.slot];
        Assert.Less(g.TouchPoint.SquaredDistance(new Point(defender.x,defender.y)),1200*1200);
        Assert.LessOrEqual(g.TouchPoint.SquaredDistance(g.Ball),650*650);
        for(int i=0;i<30 && g.Sliding;i++)
        {
            var previous=g.TouchPoint;
            g.Step();
            int age=g.tick-g.slideV1.chop;
            if(age<=16)
                Assert.LessOrEqual(previous.SquaredDistance(g.TouchPoint),320*320,"Ball jumped on the cut");
            if(age>=8 && age<=16)
                Assert.Less(g.TouchPoint.SquaredDistance(g.Ball),600*600,"Exit touch too long");
        }
        Assert.AreEqual(SlideResult.Chopped,g.slideV1.result);
        Assert.AreEqual(FullMatch.User,g.owner);
    }

    // ME-55 tick 27. Restore the exposed touch from the previous drill
    // so a shorter approach alone cannot hide a wrong possession result.
    [TestCase(-1,-204,1252)]
    [TestCase(0,-130,1271)]
    [TestCase(1,-52,1267)]
    public void DefenderReachesExposedBallBeforeQueuedChop(int side,int dx,int dy)
    {
        var g=FullMatch.ChopDrill(872101);
        g.squad[14].y=36200;
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        for(int i=0;i<23;i++) g.Step();
        g.steerX=side*1000;
        g.steerY=side==0 ? -1000 : 0;
        for(int i=0;i<4;i++) g.Step();
        Assert.AreEqual(g.tick+1,g.slideV1.chop);
        g.touchXV2=g.x+dx;
        g.touchYV2=g.y+dy;
        g=Restore(g);
        g.Step();
        Assert.AreEqual(SlideResult.Ball,g.slideV1.result);
        Assert.True(g.loose && g.poked);
        Assert.AreEqual(14,g.lastKicker);
        Assert.AreEqual(-1,g.owner);
        Assert.AreEqual(1,g.losses);
    }

    [Test]
    public void SlideTimingRespondsToBothProfiles()
    {
        int Wins(int control,int read,int tackle)
        {
            int wins=0;
            for(int input=6;input<36;input++)
            {
                var g=FullMatch.ChopDrill(872101);
                g.dribbling=g.agility=g.balance=control;
                g.SetDuelProfile(15,tackle,read,65);
                Assert.True(g.Choose(MatchAction.Carry,0,1000));
                for(int i=0;i<65 && !g.pending;i++)
                {
                    if(i==input) g.steerX=1000;
                    g.Step();
                }
                if(g.slideV1.result==SlideResult.Chopped && g.owner==FullMatch.User) wins++;
            }
            return wins;
        }
        int normal=Wins(65,65,65);
        Assert.Greater(normal,Wins(25,65,65));
        Assert.Greater(Wins(95,65,65),normal);
        Assert.Greater(Wins(65,25,65),Wins(65,95,65));
        Assert.Greater(Wins(65,65,25),Wins(65,65,95));
    }

    [Test]
    public void AQuickerDefenderGetsUpSoonerAfterMissing()
    {
        int Cost(int agility)
        {
            var g=FullMatch.Start(872101,Situation.Press);
            g.agility=agility;
            Assert.True(g.Choose(MatchAction.Slide,1000,0));
            for(int i=0;i<40 && g.Sliding;i++) g.Step();
            Assert.AreEqual(SlideResult.Miss,g.slideV1.result);
            return g.recovery[FullMatch.User]-g.tick;
        }
        Assert.Greater(Cost(25),Cost(95));
    }

    [TestCase(0)]
    [TestCase(24)]
    [TestCase(27)]
    public void StraightOrLateRunLeavesBallLive(int input)
    {
        var g=FullMatch.ChopDrill(872101);
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        for(int i=0;i<50 && !g.loose;i++)
        {
            if(input!=0 && i==input) g.steerX=1000;
            g.Step();
        }
        Assert.AreEqual(SlideResult.Ball,g.slideV1.result);
        Assert.True(g.poked && g.loose);
        Assert.AreEqual(-1,g.owner);
        Assert.AreEqual(1,g.losses);
    }

    [Test]
    public void UnequippedCutStillAllowsOrdinarySteering()
    {
        var g=FullMatch.ChopDrill(872101);
        g.careerLoadout=true; g.equippedMoves=0;
        Assert.True(g.Choose(MatchAction.Carry,0,1000));
        for(int i=0;i<24;i++) { if(i==10) g.steerX=-1000; g.Step(); }
        Assert.Zero(g.slideV1.chop);
        Assert.Less(g.squad[6].vx,0);
    }

    [TestCase(0)]
    [TestCase(1000)]
    public void SlideCommitsToTheInitialLine(int side)
    {
        var g=FullMatch.Start(872101,Situation.Press);
        Assert.True(g.Choose(MatchAction.Slide,side,0));
        int path=g.slideV1.dx;
        g.steerX=-1000;
        for(int i=0;i<40 && g.Sliding;i++) g.Step();
        Assert.AreEqual(path,g.slideV1.dx);
        Assert.AreEqual(side==0 ? SlideResult.Ball : SlideResult.Miss,g.slideV1.result);
        Assert.AreEqual(side==0 ? 1 : 0,g.tackles);
        Assert.AreEqual(side==0 ? 0 : 1,g.missedPokes);
        Assert.Greater(g.recovery[6],g.tick);
    }

    [TestCase(11000,Restart.FreeKick)]
    [TestCase(-37000,Restart.Penalty)]
    public void SlidingThroughTheRunnerFromBehindIsReckless(int y,Restart restart)
    {
        var g=FullMatch.Start(872101,Situation.Press);
        g.y=g.squad[18].y=y;
        g.squad[6].x=g.x; g.squad[6].y=y+900;
        Assert.True(g.Choose(MatchAction.Slide));
        for(int i=0;i<35 && g.restart==Restart.None;i++) g.Step();
        Assert.AreEqual(restart,g.restart);
        Assert.AreEqual(1,g.cards[6]);
        Assert.Zero(g.tackles);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void ShieldOrRearContactPreventsCleanPoke(bool shield)
    {
        var g=FullMatch.Start(872101,Situation.Press);
        g.shield=shield;
        g.squad[6].y=g.y+(shield ? -750 : 850);
        Assert.True(g.Choose(MatchAction.Tackle));
        g.Step();
        Assert.AreEqual(shield ? Restart.None : Restart.FreeKick,g.restart);
        Assert.Greater(g.recovery[6],g.tick);
        Assert.Zero(g.tackles);
        Assert.AreEqual(18,g.owner);
    }

    [TestCase(MatchAction.Screen,true)]
    [TestCase(MatchAction.Recover,false)]
    public void ReturnPassDependsOnPosition(MatchAction move,bool cutOut)
    {
        var g=FullMatch.Start(872101,Situation.ScreenPass);
        Assert.True(g.Choose(move));
        for(int i=0;i<40;i++) g.Step();
        Assert.AreEqual(cutOut,g.owner==FullMatch.User);
        Assert.AreEqual(cutOut ? 1 : 0,g.screens);
        Assert.Zero(g.tackles);
    }

    [TestCase(-1)]
    [TestCase(1)]
    public void ShoulderContactKeepsForwardTravelAndSeparatesBodies(int side)
    {
        var g=Chase(70,70);
        g.tick=g.age=1;
        ref var a=ref g.squad[FullMatch.User];
        ref var b=ref g.squad[14];
        b.x=a.x+side*530; b.y=a.y;
        a.vy=b.vy=76; a.vx=side*40; b.vx=-side*40;
        g.Step();
        Assert.AreEqual(540,side*(b.x-a.x));
        Assert.AreEqual(0,a.vx-b.vx);
        Assert.AreEqual(76,a.vy);
        Assert.AreEqual(76,b.vy);
        var copy=Restore(g);
        for(int i=0;i<15;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(-1)]
    [TestCase(1)]
    public void ShoulderDependsOnBothShirtsAndBalance(int side)
    {
        int Shift(int strength,int balance,int marker)
        {
            var g=Chase(70,70);
            g.tick=g.age=1;
            g.strength=strength; g.balance=balance;
            g.strengthV1=new int[0];
            g.SetStrength(g.squad[14].id,marker);
            g=Restore(g);
            ref var a=ref g.squad[FullMatch.User];
            ref var b=ref g.squad[14];
            b.x=a.x+side*530; b.y=a.y;
            a.vy=b.vy=76; a.vx=side*40; b.vx=-side*40;
            g.Step();
            Assert.AreEqual(540,side*(b.x-a.x));
            Assert.AreEqual(a.vx,b.vx);
            return side*a.vx;
        }
        int even=Shift(65,65,65);
        Assert.Greater(Shift(90,65,65),even);
        Assert.Greater(Shift(65,90,65),even);
        Assert.Less(Shift(65,65,90),even);
    }

    [Test]
    public void OnlyProtectedShoulderGetsShieldLeverage()
    {
        int Shift(int facing,bool shield)
        {
            var g=FullMatch.Start(872101,Situation.Escape);
            g.tick=g.age=1;
            ref var a=ref g.squad[FullMatch.User];
            ref var b=ref g.squad[14];
            b.x=a.x+530; b.y=a.y;
            a.faceX=facing*100; a.faceY=0;
            a.vx=a.vy=b.vy=0; b.vx=-60;
            Assert.True(g.Choose(shield ? MatchAction.Shield : MatchAction.Cushion));
            g.Step();
            return a.vx;
        }
        Assert.Greater(Shift(-1,true),Shift(-1,false));
        Assert.AreEqual(Shift(1,true),Shift(1,false));
    }

    [Test]
    public void DefenderIdentityFollowsFootballerAcrossFixturesAndSubstitutions()
    {
        var a=FullMatch.Start(872101);
        var b=FullMatch.Start(910201);
        a.footballers=new string[32]; b.footballers=new string[32];
        a.footballers[a.squad[14].id-1]="academy-17";
        b.squad[15].id=29;
        b.footballers[28]="academy-17";
        Assert.AreNotEqual(DefenderStyle.None,a.StyleAt(14));
        Assert.AreEqual(a.StyleAt(14),Restore(b).StyleAt(15));
        Assert.AreEqual(DefenderStyle.None,a.StyleAt(11));
        Assert.AreEqual(DefenderStyle.None,FullMatch.ChopDrill(872101).StyleAt(14));
    }

    [Test]
    public void SameTouchInvitesDifferentDefenderCommitments()
    {
        FullMatch Play(DefenderStyle style,int pull)
        {
            var g=FullMatch.DefenderDrill(910201,style);
            Assert.True(g.Choose(MatchAction.Carry,0,pull));
            for(int i=0;i<5;i++) g.Step();
            Assert.AreEqual(SlideResult.None,g.slideV1.result);
            var copy=Restore(g);
            for(int i=5;i<30;i++) { g.Step(); copy.Step(); }
            Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
            return g;
        }
        var screen=Play(DefenderStyle.Screen,450);
        var reader=Play(DefenderStyle.Read,450);
        Assert.AreEqual(SlideResult.None,screen.slideV1.result);
        Assert.AreEqual(SlideResult.None,reader.slideV1.result);
        Assert.Less(screen.squad[14].x,reader.squad[14].x);
        Assert.Greater(screen.squad[14].y,reader.squad[14].y);
        Assert.AreEqual(SlideResult.Committed,Play(DefenderStyle.Press,450).slideV1.result);
        Assert.AreEqual(SlideResult.Committed,Play(DefenderStyle.Read,1000).slideV1.result);
    }

    static FullMatch WideTrap(int d,bool runner)
    {
        var g=FullMatch.Start(910201,Situation.Escape);
        g.scenario=Situation.League; g.period=d==1 ? 1 : 2;
        for(int i=0;i<22;i++) { g.squad[i].x=-18000*d; g.squad[i].y=0; }
        g.x=g.squad[6].x=22800*d; g.y=g.squad[6].y=18000*d;
        g.squad[14].x=23000*d; g.squad[14].y=20500*d;
        g.squad[15].x=18000*d; g.squad[15].y=21000*d;
        if(runner) { g.squad[9].x=15000*d; g.squad[9].y=22000*d; }
        Assert.True(g.Choose(MatchAction.Shield));
        for(int i=0;i<6;i++) g.Step();
        return g;
    }

    [TestCase(1)]
    [TestCase(-1)]
    public void CoverTrapsOnlyWithNoRunnerAndTakesOverWhenBeaten(int d)
    {
        Assert.False(WideTrap(d,true).doublingV1);
        var g=WideTrap(d,false);
        Assert.True(g.doublingV1);
        Assert.AreEqual(g.squad[14].id,g.presserV1);
        Assert.AreEqual(g.squad[15].id,g.coverV1);
        g.squad[14].y=g.y-3000*d;
        g.squad[15].x=g.x-2200*d;
        g.squad[15].y=g.y+1800*d;
        var copy=Restore(g);
        for(int i=0;i<6;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(g.squad[15].id,g.presserV1);
        Assert.AreEqual(1,g.handoffsV1);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void CounterReleaseNeedsAnOpenLane(bool blocked)
    {
        var g=FullMatch.Start(910201);
        g.team=1; g.owner=14; g.hold=0; g.restart=Restart.None;
        g.breakActorV1=g.squad[14].id;
        g.age=30; g.tick=5;
        for(int i=0;i<22;i++) { g.squad[i].x=23000; g.squad[i].y=12000; }
        g.x=g.squad[14].x=0; g.y=g.squad[14].y=12000;
        g.squad[19].x=0; g.squad[19].y=4000;
        if(blocked) { g.squad[3].x=0; g.squad[3].y=8000; }
        g.Step();
        Assert.AreEqual(blocked ? 0 : 1,g.breaksV1);
        if(!blocked) Assert.AreEqual(19,g.receiver);
    }

    [Test]
    public void RoleReportOmitsMissingEvidenceAndDoesNotDoubleCountAnAssist()
    {
        var g=FullMatch.Start(910201);
        var empty=g.AssessRole();
        Assert.AreEqual(-1,empty.Movement);
        Assert.AreEqual(0,empty.Episodes);
        g.userPasses=g.completed=g.createdShotsV1=g.assistsV1=1;
        var assist=g.AssessRole();
        Assert.True(assist.Limited);
        Assert.AreEqual(1,assist.Episodes);
        Assert.AreEqual(-1,assist.Distribution);
        Assert.AreEqual(-1,assist.Creation);
        Assert.AreEqual(67,assist.Finishing);
        g.movementV1.offers=1; g.movementV1.process=85;
        g.missedPokes=1;
        var winger=Restore(g).AssessRole();
        Assert.False(winger.Limited);
        Assert.AreEqual(67,winger.Movement);
        Assert.AreEqual(33,winger.Defence);
        Assert.Greater(winger.Rating,g.AssessRole(true).Rating);
    }

    [Test]
    public void PracticeTrapAndReceptionUseLiveDecisionsAndRestartCleanly()
    {
        var g=FullMatch.TrapDrill(872101);
        Assert.True(g.Choose(MatchAction.Shield));
        for(int i=0;i<12;i++) g.Step();
        Assert.Positive(g.doublesV1);
        Assert.True(g.RetryDrill(1).trapDrillV1);
        g=FullMatch.ReceptionDrill(872101);
        for(int i=0;i<40 && !g.CanPrepareTouch;i++) g.Step();
        Assert.True(g.QueuePass(8,70));
        for(int i=0;i<100 && g.decisions==0;i++) g.Step();
        Assert.AreEqual(8,g.receiver);
        Assert.AreEqual(1,g.decisions);
        var retry=g.RetryDrill(1);
        Assert.AreEqual(872101,retry.seed);
        Assert.True(retry.receptionDrillV1);
        Assert.False(retry.TouchPrepared);
    }

    [Test]
    public void AgileMarkerBrakesEarlierWhenBeaten()
    {
        int Recovery(int turn)
        {
            var g=FullMatch.DefenderDrill(910201,DefenderStyle.Read);
            ref var a=ref g.squad[14];
            a.x=g.x; a.y=g.y-1500; a.vy=-95;
            g.SetDuelProfile(a.id,70,70,turn);
            Assert.True(g.Choose(MatchAction.Carry,0,1000));
            for(int i=0;i<12;i++) g.Step();
            return a.vy;
        }
        Assert.Greater(Recovery(90),Recovery(30));
    }

    [Test]
    public void AgilityHelpsRedirectAnExistingStride()
    {
        int Burst(int agility,bool cut)
        {
            var g=Chase(70,70);
            g.agility=agility;
            g.squad[14].x+=10000;
            g.squad[FullMatch.User].vy=70;
            g.steerX=cut ? 1000 : 0; g.steerY=cut ? 0 : 1000;
            for(int i=0;i<7;i++) g.Step();
            var a=g.squad[FullMatch.User];
            return cut ? a.vx : a.vy;
        }
        Assert.Greater(Burst(90,true),Burst(35,true));
        Assert.AreEqual(Burst(90,false),Burst(35,false));
    }

    [Test]
    public void HarderPassCostsMoreOfTheFirstStride()
    {
        FullMatch Receive(int skill,int ticks,MatchAction action)
        {
            var g=OpenDelivery();
            g.duration=ticks; g.firstTouch=skill;
            Assert.True(g.PrepareTouch(action,0,1000));
            for(int i=0;i<=ticks && g.owner<0;i++) g.Step();
            Assert.AreEqual(FullMatch.User,g.owner);
            Assert.Positive(g.settleV1);
            Assert.Zero(g.arrivalSpeedV1);
            return Restore(g);
        }
        var weak=Receive(30,30,MatchAction.Carry);
        var strong=Receive(90,30,MatchAction.Carry);
        Assert.Greater(weak.settleV1,Receive(30,60,MatchAction.Carry).settleV1);
        Assert.Greater(weak.TouchPoint.SquaredDistance(weak.Ball),strong.TouchPoint.SquaredDistance(strong.Ball));
        var trap=Receive(30,30,MatchAction.Cushion);
        Assert.LessOrEqual(trap.TouchPoint.SquaredDistance(trap.Ball),400L*400);
        for(int i=0;i<10;i++) { weak.Step(); strong.Step(); }
        Assert.Greater(strong.squad[FullMatch.User].vy,weak.squad[FullMatch.User].vy);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void FullReverseFlickMovesBallThenRunnerAndKeepsNewLane(int half)
    {
        var g=Chase(70,70);
        g.period=half;
        int d=g.Direction(0);
        g.y=g.squad[6].y=0;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        g.squad[6].vy=130*d;
        g.squad[6].faceY=d;
        g.steerY=-1000*d;
        g.Step();
        Assert.Less((g.TouchPoint.Y-g.y)*d,-300);
        Assert.Greater(g.plantUntilV1,g.tick);
        g.steerY=0;
        var copy=Restore(g);
        for(int i=0;i<16;i++) { g.Step(); copy.Step(); }
        Assert.Less(g.squad[6].vy*d,0);
        Assert.Less(g.y*d,0);
        Assert.Less(g.squad[6].faceY*d,0);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void DirectedPassCanLeadIntoSpaceAndVaryWeight(int half)
    {
        FullMatch Pass(int weight)
        {
            var g=FullMatch.Start(872101,Situation.Escape);
            g.period=half;
            g.x=g.y=g.squad[6].x=g.squad[6].y=0;
            g.squad[8].x=0; g.squad[8].y=10000;
            Assert.True(g.AimsAtFeet(8,0,1000));
            Assert.False(g.AimsAtFeet(8,-1000,0));
            Assert.True(g.DeliverPad(8,weight,-1000*g.Direction(0),0));
            Assert.Zero(g.requestedPassY);
            Assert.Less(g.requestedPassX*g.Direction(0),0);
            return g;
        }
        var soft=Pass(30);
        var driven=Pass(95);
        Assert.Greater(System.Math.Abs(driven.requestedPassX),System.Math.Abs(soft.requestedPassX));
        Assert.Greater(System.Math.Abs(driven.requestedPassX)/driven.duration,
            System.Math.Abs(soft.requestedPassX)/soft.duration);
    }

    [Test]
    public void ReversalPlantsBeforeTheHipsTurnThroughHalfACircle()
    {
        var g=Chase(70,70);
        g.tick=g.age=1;
        ref var a=ref g.squad[FullMatch.User];
        a.faceX=0; a.faceY=100; a.vy=-80;
        g.steerY=-1000;
        g.squad[14].x+=10000;
        g.Step();
        Assert.Positive(a.faceY);
        Assert.AreNotEqual(0,a.faceX);
        for(int i=0;i<28;i++) g.Step();
        Assert.Negative(a.faceY);
        Assert.Less(g.TouchPoint.Y,g.y);
    }

    [TestCase(1,0)]
    [TestCase(2,0)]
    [TestCase(1,1)]
    [TestCase(2,-1)]
    public void MovingCutBringsBallThroughReachAndRestoresMidTurn(int half,int side)
    {
        var g=Chase(70,70,650);
        g.period=half;
        int d=g.Direction(0);
        g.y=g.squad[6].y=0;
        g.squad[6].faceX=0; g.squad[6].faceY=d; g.squad[6].vy=104*d;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        for(int i=0;i<9;i++) g.Step();
        var prior=g.TouchPoint;
        g.steerX=side*1000*d; g.steerY=side==0 ? -1000*d : 0;
        FullMatch copy=null;
        for(int i=0;i<13;i++)
        {
            g.Step();
            if(i==0) Assert.AreEqual(0,g.PullAge);
            Assert.Less(g.TouchPoint.SquaredDistance(prior),450L*450,"Ball jumped on tick "+i);
            if(i==4)
            {
                Assert.Less(g.TouchPoint.SquaredDistance(g.Ball),400L*400);
                copy=Restore(g);
            }
            else if(copy!=null)
            {
                copy.Step();
                Assert.AreEqual(g.TouchPoint,copy.TouchPoint);
            }
            prior=g.TouchPoint;
        }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [TestCase(DribbleMove.Stepover,-900)]
    [TestCase(DribbleMove.Stepover,900)]
    [TestCase(DribbleMove.Cut,-900)]
    [TestCase(DribbleMove.Cut,900)]
    public void SkillUsesOppositeFootToExit(DribbleMove move,int side)
    {
        var g=Technique(move,80,side);
        var exit=side<0 ? Boot.Left : Boot.Right;
        Assert.AreNotEqual(exit,g.ContactFoot);
        for(int i=0;i<30 && g.ShowingFeint;i++) g.Step();
        Assert.AreEqual(exit,g.ContactFoot);
    }

    [TestCase(1, 1, 600, CarryTurn.BodyFeint)]
    [TestCase(2, -1, 849, CarryTurn.BodyFeint)]
    [TestCase(1, -1, 850, CarryTurn.RonaldoChop)]
    [TestCase(2, 1, 1000, CarryTurn.RonaldoChop)]
    [TestCase(1, 0, 599, CarryTurn.Pullback)]
    [TestCase(2, 0, 600, CarryTurn.Cruyff)]
    [TestCase(1, 0, 849, CarryTurn.Cruyff)]
    [TestCase(2, 0, 850, CarryTurn.ReverseChop)]
    [TestCase(1, 0, 1000, CarryTurn.ReverseChop)]
    public void MovingTurnLocksTechniqueAcrossReleaseAndReload(int half,int side,int pull,CarryTurn expected)
    {
        var g=Chase(70,70,650);
        g.period=half;
        int d=g.Direction(0);
        g.y=g.squad[6].y=0;
        g.squad[6].faceX=0; g.squad[6].faceY=d; g.squad[6].vy=104*d;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        for(int i=0;i<9;i++) g.Step();
        g.steerX=side*pull*d;
        g.steerY=side==0 ? -pull*d : 0;
        var start=g.TouchPoint;
        Assert.AreEqual(new Point(g.touchXV2,g.touchYV2),start,"Stick changed the ball before simulation");
        g.Step();
        Assert.AreEqual(expected,g.ActiveTurn);
        if(side!=0) Assert.AreEqual(side,g.turnSideV3);
        g.steerX=g.steerY=0;
        var copy=Restore(g);
        for(int i=0;i<12;i++)
        {
            Assert.AreEqual(expected,g.ActiveTurn);
            Assert.AreEqual(g.TouchPoint,copy.TouchPoint);
            Assert.Less(g.TouchPoint.SquaredDistance(start),450L*450,"Ball discontinuity "+i);
            start=g.TouchPoint;
            g.Step(); copy.Step();
        }
        Assert.AreEqual(CarryTurn.None,g.ActiveTurn);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
        var runner=g.squad[6];
        Assert.Positive(d*(side==0 ? -runner.vy : side*runner.vx));
    }

    [TestCase(0,CarryTurn.Pullback)]
    [TestCase(1,CarryTurn.BodyFeint)]
    public void CareerTurnsRespectUnequippedCut(int side,CarryTurn expected)
    {
        var g=Chase(70,70,650);
        g.careerLoadout=true;
        g.equippedMoves=TechniqueBook.Bit(Touchline.Domain.Technique.Feint);
        g.squad[6].vy=104;
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        for(int i=0;i<9;i++) g.Step();
        g.steerX=side*1000; g.steerY=side==0 ? -1000 : 0;
        g.Step();
        Assert.AreEqual(expected,g.ActiveTurn);
    }

    static FullMatch Chase(int attacker,int defender,int pull=1000)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.SetRunner(7,attacker,attacker);
        g.SetRunner(15,defender,defender);
        g.squad[14].x=g.x; g.squad[14].y=g.y-1700;
        Assert.True(g.Choose(MatchAction.Carry,0,pull));
        return g;
    }

    [TestCase(85,55)]
    [TestCase(70,70)]
    [TestCase(55,85)]
    public void ChaseUsesBothRunners(int attacker,int defender)
    {
        var g=Chase(attacker,defender);
        for(int i=0;i<40;i++) g.Step();
        int gap=g.squad[6].y-g.squad[14].y;
        Debug.Log($"Chase {attacker}/{defender} gap {gap} mm");
        if(attacker>defender) Assert.Greater(gap,1700);
        else if(attacker==defender) Assert.That(gap,Is.InRange(1400,1700));
        else Assert.Less(gap,1400);
    }

    [Test]
    public void FullPullKeepsMomentumAndCloseControlIsSlower()
    {
        var full=Chase(80,60);
        var close=Chase(80,60,300);
        for(int i=0;i<18;i++) { full.Step(); close.Step(); }
        var restored=Restore(full);
        for(int i=0;i<22;i++) { full.Step(); restored.Step(); close.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(full),JsonUtility.ToJson(restored));
        Assert.Greater(full.y,close.y);
        int speed=full.squad[6].vy;
        Assert.True(full.Choose(MatchAction.Push,0,1000));
        full.Step();
        Assert.GreaterOrEqual(full.squad[6].vy,speed);
        Assert.AreEqual(-1,full.owner);
    }

    [TestCase(85,55)]
    [TestCase(70,70)]
    [TestCase(55,85)]
    public void SpeedSeparatesRunnersAfterTheFirstSteps(int attacker,int defender)
    {
        var g=Chase(70,70);
        g.SetRunner(7,70,attacker);
        g.SetRunner(15,70,defender);
        g.squad[6].y=g.y=-15000;
        g.squad[14].y=g.y-4500;
        for(int i=0;i<120;i++)
        {
            if(g.pending) Assert.True(g.Choose(MatchAction.Carry,0,1000));
            g.Step();
        }
        Assert.AreEqual(FullMatch.User,g.owner);
        int gap=g.squad[6].y-g.squad[14].y;
        Debug.Log($"Two seconds {attacker}/{defender} gap {gap} mm, strides {g.squad[6].vy}/{g.squad[14].vy}");
        if(attacker>defender) Assert.Greater(gap,4500);
        else if(attacker==defender) Assert.That(gap,Is.InRange(3500,4499));
        else Assert.Less(gap,3500);
    }

    [TestCase(1,0,850)]
    [TestCase(2,0,850)]
    [TestCase(1,180,240)]
    [TestCase(2,-600,800)]
    public void LiveAndQueuedCarriesTravelTogether(int period,int side,int forward)
    {
        var queued=FullMatch.Start(872101,Situation.Escape);
        queued.period=period;
        int d=queued.Direction(0);
        queued.squad[6].x=queued.x=0;
        queued.squad[6].y=queued.y=-15000*d;
        queued.squad[14].x=0;
        queued.squad[14].y=queued.y-4500*d;
        for(int i=11;i<22;i++) if(i!=14) queued.cards[i]=2;
        var live=Restore(queued);
        live.steerX=side*d; live.steerY=forward*d;
        for(int i=0;i<120;i++)
        {
            if(queued.pending)
            {
                Assert.True(queued.Choose(MatchAction.Carry,side,forward));
                Assert.True(live.Choose(MatchAction.Carry,side,forward));
            }
            queued.Step(); live.Step();
            Assert.AreEqual(queued.Ball,live.Ball,$"Tick {i+1}");
            Assert.AreEqual(queued.TouchPoint,live.TouchPoint);
            Assert.AreEqual(queued.owner,live.owner);
            if(queued.owner!=FullMatch.User) break;
        }
    }

    [Test]
    public void PaceAdvantageSurvivesTheCarryAndBetterControlPreservesSpeed()
    {
        int Gap(int pace,int dribbling)
        {
            var g=Chase(70,70);
            g.SetRunner(7,70,pace);
            g.dribbling=dribbling;
            g.squad[6].y=g.y=-15000;
            g.squad[14].y=g.y-4500;
            for(int i=0;i<120;i++)
            {
                if(g.pending) Assert.True(g.Choose(MatchAction.Carry,0,1000));
                g.Step();
            }
            Assert.AreEqual(FullMatch.User,g.owner);
            return g.y-g.squad[14].y;
        }
        Assert.Greater(Gap(85,65),4500);
        Assert.Less(Gap(70,65),4500);
        Assert.Greater(Gap(85,95),Gap(85,35));
    }

    [TestCase(1)]
    [TestCase(2)]
    public void WrongFootedMarkerPlantsBeforeRecovering(int half)
    {
        var g=Chase(70,70);
        g.period=half;
        int d=g.Direction(0);
        g.squad[6].y=g.y=-15000*d;
        g.squad[14].y=g.y-4500*d;
        g.squad[14].vy=-105*d;
        for(int i=0;i<12;i++) g.Step();
        Assert.LessOrEqual(g.squad[14].vy*d,-70,"A committed marker must first brake");
        var saved=Restore(g);
        for(int i=0;i<60;i++)
        {
            if(g.pending)
            {
                Assert.True(g.Choose(MatchAction.Carry,0,1000));
                Assert.True(saved.Choose(MatchAction.Carry,0,1000));
            }
            g.Step(); saved.Step();
        }
        Assert.Positive(g.squad[14].vy*d);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(saved));
    }

    [Test]
    public void SprintRunsOutAndHoldingCannotRestartIt()
    {
        var g=Chase(70,60);
        g.stamina=35;
        g.y=g.squad[6].y=-35000;
        for(int i=11;i<22;i++) g.recovery[i]=2000;
        g.carryUntil=2000;
        g.steerY=1000;
        g.sprinting=true;
        int fresh=g.BurstTicks;
        for(int i=0;i<fresh+40;i++) g.Step();
        Assert.False(g.CanSprint);
        Assert.Zero(g.BurstTicks);
        Assert.LessOrEqual(g.squad[6].vy,g.SprintSpeed*82/100+1);
        int used=g.sprintTicks;
        Assert.Positive(used);
        var replay=Restore(g);
        for(int i=0;i<190;i++) { g.Step(); replay.Step(); }
        Assert.AreEqual(used,g.sprintTicks);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(replay));
        g.sprinting=false;
        g.steerY=300;
        for(int i=0;i<200;i++) g.Step();
        Assert.True(g.CanSprint);
        Assert.Less(g.BurstTicks,fresh);
        // Turn back into the pitch after the full-length run.
        g.sprinting=true;
        g.steerY=-1000;
        for(int i=0;i<24;i++) g.Step();
        Assert.Less(g.squad[6].vy,0);
        Assert.Greater(g.sprintTicks,used);
    }

    [Test]
    public void LateLegsDependOnMinutesRatingAndPriorWork()
    {
        var g=FullMatch.Start(872101,Situation.League);
        g.stamina=35;
        int fresh=g.BurstTicks;
        Assert.True(g.CanSprint);
        g.interval=true;
        g.sprintDebtV1=300;
        g.catchingBreathV1=true;
        g.NextHalf();
        Assert.Zero(g.sprintDebtV1);
        Assert.True(g.CanSprint);
        Assert.Less(g.BurstTicks,fresh);
        g.periodTick=40*60*FullMatch.Hz;
        Assert.True(g.Spent);
        Assert.False(g.CanSprint);
        g.stamina=90;
        Assert.True(g.CanSprint);
        int available=g.BurstTicks;
        g.sprintTicks=120*FullMatch.Hz;
        Assert.Less(g.BurstTicks,available);
        Assert.True(g.CanSprint);
        g.stamina=60;
        Assert.False(g.CanSprint);
    }

    [Test]
    public void SprintLoadCountsActualTicksAndTurningTakesTime()
    {
        var g=Chase(80,60);
        g.sprinting=true; g.steerY=1000;
        for(int i=0;i<24;i++) g.Step();
        Assert.AreEqual(24,g.sprintTicks);
        g.steerY=-1000;
        for(int i=0;i<6;i++) g.Step();
        Assert.Positive(g.squad[6].vy);
    }

    [TestCase(-850,6)]
    [TestCase(850,14)]
    public void ExitLaneDeterminesRace(int lane,int first)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        Assert.True(g.Choose(MatchAction.Push,lane));
        Assert.AreEqual(-1,g.owner);
        var copy=Restore(g);
        for(int i=0;i<90 && g.owner<0;i++) { g.Step(); copy.Step(); }
        Assert.AreEqual(first,g.owner);
        Assert.Zero(g.completed);
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(copy));
    }

    [Test]
    public void TargetAndWeightAreIndependent()
    {
        var a=FullMatch.Start(872101,Situation.Distribution);
        var b=Restore(a);
        Assert.False(a.Deliver(6,false,1));
        Assert.True(a.Deliver(7,true,1));
        Assert.True(b.Deliver(7,true,3));
        Assert.AreEqual(7,a.receiver);
        Assert.AreEqual(a.targetY,b.targetY);
        Assert.Greater(a.duration,b.duration);
        Assert.False(b.Deliver(8,false,2));
    }

    [Test]
    public void AdvantageCallbackAtOriginalSpotAndSecondYellow()
    {
        var g=Restore(FullMatch.Start(872101,Situation.PlayOn));
        Assert.True(g.Advantage);
        Assert.Zero(g.cards[14]);
        g.cards[14]=1;
        g.Choose(MatchAction.Push,850);
        g.squad[15].x=g.x+500; g.squad[15].y=g.y+400;
        for(int i=0;i<10 && g.Advantage;i++) g.Step();
        Assert.AreEqual(1,g.callbacks);
        Assert.AreEqual(Restart.FreeKick,g.restart);
        Assert.AreEqual(6100,g.x);
        Assert.AreEqual(30700,g.y);
        Assert.AreEqual(2,g.cards[14]);
    }

    [Test]
    public void GoalStandsAndBookingWaitsForWhistle()
    {
        var g=FullMatch.Start(872101,Situation.PlayOn);
        g.Choose(MatchAction.Shoot,-850,800);
        g.Step();
        Assert.False(g.Advantage);
        Assert.Zero(g.cards[14]);
        for(int i=0;i<100;i++) g.Step();
        Assert.AreEqual(1,g.goals[0]);
        Assert.AreEqual(1,g.cards[14]);
        Assert.Zero(g.callbacks);
    }

    [Test]
    public void ExcessiveContactInAreaDismissesAndAwardsPenalty()
    {
        var g=FullMatch.Start(872101,Situation.OneOnOne);
        g.Offence(14,ContactGrade.Excessive,true);
        Assert.AreEqual(2,g.cards[14]);
        Assert.AreEqual(Restart.Penalty,g.restart);
        Assert.AreEqual(41000,g.y);
        g.restart=Restart.Indirect;
        Assert.False(g.Choose(MatchAction.Shoot));
        Assert.False(g.Choose(MatchAction.Head));
    }

    [Test]
    public void ReplacementCannotEarnCreditForNoSeven()
    {
        var g=FullMatch.Start(872101);
        g.interval=g.requestChange=true;
        g.NextHalf();
        Assert.False(g.Manual);
        Assert.AreEqual(45,g.offMinute);
        int replacement=g.squad[FullMatch.User].id;
        Assert.Greater(replacement,22);
        for(int i=0;i<190000 && !g.finished;i++)
        {
            if(i==2400 || i==70000) g=Restore(g);
            g.Step();
        }
        Assert.True(g.finished);
        Assert.AreEqual(replacement,g.squad[FullMatch.User].id);
        Assert.Zero(g.userPasses+g.tackles+g.losses+g.scored+g.decisions);
        Assert.AreEqual(5,g.subs[0]);
    }

    [TestCase(Situation.FreeKick,9150)]
    [TestCase(Situation.Throw,2000)]
    [TestCase(Situation.Corner,9150)]
    public void RestartSpace(Situation situation,int distance)
    {
        var g=FullMatch.Start(872101,situation);
        for(int i=11;i<22;i++) Assert.GreaterOrEqual(g.GapTo(i),distance);
    }

    [TestCase(1600,1500,1,MarkerRead.Shift)]
    [TestCase(-1600,1500,-1,MarkerRead.Shift)]
    [TestCase(1600,1500,-1,MarkerRead.Hold)]
    [TestCase(0,1500,1,MarkerRead.Step)]
    [TestCase(0,4800,1,MarkerRead.None)]
    public void FeintReactionUsesVisibleLeanAfterDelay(int dx,int dy,int lane,MarkerRead expected)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.squad[14].x=g.x+dx; g.squad[14].y=g.y+dy;
        Assert.True(g.Choose(MatchAction.Feint,lane*900,600));
        var other=Restore(g);
        other.exitLane=-lane; other.carryX=-g.carryX; other.steerX=-lane*1000;
        for(int i=0;i<5;i++)
        {
            g.Step(); other.Step();
            Assert.AreEqual(MarkerRead.None,g.feintRead);
        }
        g.Step(); other.Step();
        Assert.AreEqual(expected,g.feintRead);
        Assert.AreEqual(g.feintRead,other.feintRead);
        Assert.AreEqual(g.readX,other.readX);
        Assert.AreEqual(g.readY,other.readY);
        Assert.AreEqual(g.x,other.x);
        var saved=Restore(g);
        for(int i=0;i<34;i++) { g.Step(); saved.Step(); }
        Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(saved));
        Assert.False(g.MarkerCommitted);
    }

    [Test]
    public void NeutralFeintSellsInsideAndDoesNotSendTheCoverPlayer()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        Assert.True(g.Choose(MatchAction.Feint));
        Assert.AreEqual(-1,g.shownLean);
        for(int i=0;i<6;i++) g.Step();
        Assert.AreEqual(MarkerRead.Shift,g.feintRead);
        g.squad[15].x=g.x; g.squad[15].y=g.y+850;
        g.squad[15].vx=g.squad[15].vy=0;
        for(int i=0;i<6;i++) g.Step();
        Assert.AreEqual(14,g.feintMarker);
        Assert.Less(g.squad[14].vx,0);
        Assert.AreEqual(0,g.squad[15].vx);
    }

    [Test]
    public void MovingCoverKeepsMomentumWhenTheFirstDefenderBites()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        Assert.True(g.Choose(MatchAction.Feint,900,600));
        for(int i=0;i<6;i++) g.Step();
        Assert.AreEqual(MarkerRead.Shift,g.feintRead);
        g.squad[15].x=g.x-450; g.squad[15].y=g.y+850;
        g.squad[15].vx=90; g.squad[15].vy=0;
        for(int i=0;i<6;i++) g.Step();
        Assert.AreEqual(14,g.feintMarker);
        Assert.Less(g.squad[14].vx,0);
        Assert.Greater(g.squad[15].vx,0);
    }

    [Test]
    public void EarlyStepCanDispossessBeforeTheExit()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.age=23;
        g.squad[14].x=g.x; g.squad[14].y=g.y+1500;
        Assert.True(g.Choose(MatchAction.Feint,900,600));
        for(int i=0;i<10 && g.owner==FullMatch.User;i++) g.Step();
        Assert.AreEqual(MarkerRead.Step,g.feintRead);
        Assert.AreEqual(14,g.owner);
        Assert.Less(g.tick,12);
    }

    static FullMatch Technique(DribbleMove move,int skill,int side=0)
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.squad[14].x+=10000;
        g.dribbling=g.agility=g.balance=skill;
        Assert.True(g.ChooseDribble(move,side,1000));
        return g;
    }

    [TestCase(DribbleMove.Cut)]
    [TestCase(DribbleMove.Stepover)]
    [TestCase(DribbleMove.StopGo)]
    public void TechniqueSkillAffectsSetupAndControlWithoutChangingTheSeed(DribbleMove move)
    {
        var learner=Technique(move,42);
        var expert=Technique(move,94);
        Assert.Less(expert.feintUntil,learner.feintUntil);
        foreach(var g in new[]{learner,expert})
        {
            int x=g.x,y=g.y;
            for(int i=0;i<g.feintUntil-1;i++) g.Step();
            Assert.AreEqual(x,g.x); Assert.AreEqual(y,g.y);
            var saved=Restore(g);
            for(int i=0;i<7;i++) { g.Step(); saved.Step(); }
            Assert.AreEqual(JsonUtility.ToJson(g),JsonUtility.ToJson(saved));
        }
        Assert.Less(expert.TouchPoint.SquaredDistance(expert.Ball),learner.TouchPoint.SquaredDistance(learner.Ball));
        Assert.AreEqual(expert.random,learner.random);
    }

    [Test]
    public void CutsMirrorAndStopGoBurstsForward()
    {
        var left=Technique(DribbleMove.Cut,80,-900);
        var right=Technique(DribbleMove.Cut,80,900);
        var burst=Technique(DribbleMove.StopGo,80);
        int start=left.x;
        foreach(var g in new[]{left,right,burst})
            for(int i=0;i<g.feintUntil+12;i++) g.Step();
        Assert.Less(left.x,start);
        Assert.AreEqual(start-left.x,right.x-start);
        Assert.AreEqual(start,burst.x);
        Assert.Greater(burst.y,right.y);
        Assert.Zero(burst.shownLean);
    }

    [Test]
    public void SpecialistInputsCannotBypassPracticeOrCommitTwice()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        g.scenario=Situation.League;
        Assert.False(g.ChooseDribble(DribbleMove.Stepover,0,1000));
        g.scenario=Situation.Escape;
        g.inAir=true;
        Assert.False(g.ChooseDribble(DribbleMove.Cut,0,1000));
        g.inAir=false;
        Assert.True(g.ChooseDribble(DribbleMove.StopGo,0,1000));
        Assert.False(g.ChooseDribble(DribbleMove.Stepover,0,1000));
        Assert.AreEqual(1,g.decisions);
    }

    [Test]
    public void FeintShowsLeanBeforeMoving()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        int x=g.x;
        g.Choose(MatchAction.Feint,-850,800);
        for(int i=0;i<10;i++) g.Step();
        Assert.AreEqual(1,g.shownLean);
        Assert.AreEqual(x,g.x);
        for(int i=0;i<30;i++) g.Step();
        Assert.Less(g.x,x);
        Assert.True(g.pending);
    }
}
