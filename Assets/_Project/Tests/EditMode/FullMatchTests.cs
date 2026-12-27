using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class FullMatchTests
{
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
        Assert.AreEqual(4,game.DecisionSeconds);
        game.squad[11]=game.squad[FullMatch.User];
        Assert.AreEqual(1.6,game.DecisionSeconds);
        game.squad[11].x+=5500;
        Assert.AreEqual(2.8,game.DecisionSeconds);
        game.cards[11]=2;
        Assert.AreEqual(4,game.DecisionSeconds);
        game.shotSelected=true;
        game=Restore(game);
        Assert.False(game.Choose(MatchAction.Pass));
        Assert.True(game.Timeout());
        Assert.True(game.overhit);
    }

    static FullMatch Restore(FullMatch game) => JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));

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
