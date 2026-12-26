using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using Touchline.Gameplay;
using UnityEngine;

public class FirstContactTests
{
    static readonly Point North=new Point(0,1000);
    static FirstContact Create()
    {
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        return new FirstContact(p.play.receive);
    }

    [Test]
    public void OnlyAFreshGestureCanCommit()
    {
        var c=Create();
        Assert.False(c.Begin(1,FirstAction.Touch,North,null));
        c.Open(12);
        Assert.False(c.Release(1,100,0));
        Assert.True(c.Begin(4,FirstAction.Touch,North,null));
        Assert.False(c.Begin(3,FirstAction.Shoot,North,null));
        Assert.False(c.Release(3,0,0));
        c.Cancel();
        Assert.False(c.Release(4,0,0));
        Assert.True(c.Begin(5,FirstAction.Touch,North,null));
        Assert.True(c.Release(5,0,0));
        Assert.False(c.Begin(5,FirstAction.Touch,North,null));
        var teammate=new Point(100,300);
        Assert.True(c.Begin(5,FirstAction.Pass,North,teammate));
        Assert.True(c.Release(5,0,0));
        Assert.AreEqual(teammate,c.Target);
        Assert.False(c.Begin(5,FirstAction.Shoot,North,null));
        c.Interrupt();
        Assert.AreEqual(FirstAction.None,c.Action);
        Assert.False(c.Release(5,0,0));
    }

    [TestCase(-1000)]
    [TestCase(1000)]
    public void GlanceCannotRedirectCapturedView(int sign)
    {
        var c=Create();
        c.Open(1);
        var view=new Point(sign,0);
        c.Begin(1,FirstAction.Touch,view,null);
        var offset=c.Offset(0,750);
        view=North;
        c.Release(1,0,750);
        Assert.AreEqual(offset,c.Target);
        Assert.AreEqual(0,c.Target.Y);
        Assert.AreEqual(sign/1000,System.Math.Sign(c.Target.X));
        Assert.That(c.Weight,Is.InRange(1900,2200));
    }

    [Test]
    public void LateBootSelectionAndInterruptedContact()
    {
        var c=Create();
        c.Open(10);
        Assert.False(c.Select(Boot.Left,20,1));
        Assert.True(c.Select(Boot.Right,20,6));
        var s=new BreakState { ClockTicks=26, Winger=new BreakActor { faceY=1 }, Ball=new Point(-400,0) };
        Assert.False(c.Strike(s,default,default));
        Assert.False(c.Strike(s,default,default));
        Assert.IsFalse(c.Struck);
    }

    [Test]
    public void ShotTracksReleaseAndContactSeparately()
    {
        var c=Create();
        c.Open(10);
        Assert.True(c.Begin(3,FirstAction.Shoot,North,null));
        c.Cancel();
        Assert.AreEqual(ShotStage.Cancelled,c.Shot);
        Assert.True(c.Begin(4,FirstAction.Shoot,North,null));
        Assert.False(c.Release(3,0,0,13));
        Assert.True(c.Release(4,750,0,14));
        Assert.AreEqual(ShotStage.Queued,c.Shot);
        Assert.AreEqual(3000,c.AimX);
        Assert.True(c.Strike(new BreakState { ClockTicks=26 },default,default));
        Assert.AreEqual(ShotStage.Struck,c.Shot);
        Assert.AreEqual(14,c.ShotTick);
        Assert.AreEqual(26,c.ContactTick);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void FollowUpRequiresPossessionAndOnlyOneFreshAction(bool mirrored)
    {
        var fixture=JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var run=new WingerRun(fixture.Load("close",mirrored).State,p,true) { ReceiveAssist=true };
        run.Play.EnableReceiving();
        run.Play.GuidedFollowUp=true;
        run.Input(1,RunControl.Steer,RunPhase.Down,0,1000);
        var first=run.Play.Contact;
        for(int i=0;i<p.play.duration && !run.Play.AwaitingFollowUp;i++)
        {
            run.Step();
            if (first.Active && first.Action==FirstAction.None)
            {
                Assert.False(first.Begin(2,FirstAction.Shield,North,null));
                Assert.True(first.Begin(2,FirstAction.Touch,North,null));
                Assert.True(first.Release(2,0,0));
            }
        }
        Assert.True(run.Play.AwaitingFollowUp);
        var start=run.State;
        Assert.AreEqual(start.Winger.id,start.BallOwner);
        for(int i=0;i<600;i++) run.Step();
        Assert.AreEqual(start,run.State);
        var next=run.Play.Contact;
        Assert.False(next.Release(2,0,0));
        Assert.False(next.Begin(3,FirstAction.Touch,North,null));
        Assert.True(next.Begin(3,FirstAction.Dribble,North,null));
        Assert.True(next.Release(3,1000,0));
        Assert.False(next.Begin(4,FirstAction.Shoot,North,null));
        for(int i=0;i<p.play.duration && run.Play.Result==PlayResult.Live;i++) run.Step();
        Assert.AreEqual(PlayResult.Received,run.Play.Result);
        Assert.Greater(run.State.Winger.x,start.Winger.x);
        Assert.False(run.Play.AwaitingFollowUp);
    }

    [TestCase(800,PlayResult.Tackled)]
    [TestCase(3000,PlayResult.Live)]
    public void ShieldMovesBallAwayWithoutTackleImmunity(int gap,PlayResult expected)
    {
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var state=new BreakState {
            Winger=new BreakActor { id=7,y=30000 }, BallOwner=7,
            Defender=new BreakActor { id=4,x=gap,y=30000 }, Ball=new Point(400,30000)
        };
        var c=new FirstContact(p.play.receive,true);
        c.Open(1);
        Assert.True(c.Begin(1,FirstAction.Shield,North,null));
        Assert.True(c.Release(1,0,0));
        Assert.True(c.Strike(state,state.Ball,p.play));
        Assert.AreEqual(expected,c.Carry(ref state,p.play,p.acceleration));
        Assert.Less(state.Ball.X,400);
        Assert.AreEqual(expected==PlayResult.Tackled ? 4 : 7,state.BallOwner);
    }

    [TestCase(-850,1000)]
    [TestCase(850,1000)]
    [TestCase(-850,-1000)]
    [TestCase(850,-1000)]
    public void ClearCornerRequiresWholeBallAcrossLine(int x,int height)
    {
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var s=new BreakState { Ball=new Point(0,32000), Winger=new BreakActor { foot="R" } };
        var c=Create();
        c.Open(1);
        Assert.True(c.Begin(1,FirstAction.Shoot,North,null));
        Assert.True(c.Release(1,x,height,2,ShotMethod.Normal,75));
        Assert.True(c.Strike(s,default,p.play));
        var result=PlayResult.Live;
        for(int i=0;i<180 && result==PlayResult.Live;i++)
        {
            Assert.AreEqual(0,s.HomeGoals);
            result=c.Advance(ref s,p.play);
        }
        Assert.AreEqual(PlayResult.Goal,result);
        Assert.AreEqual(1,s.HomeGoals);
        Assert.Greater(s.Ball.Y,52110);
        Assert.AreEqual(x*4,s.Ball.X,30);
        Assert.AreEqual(height>0 ? 2290 : 150,s.BallHeight,30);
    }

    [Test]
    public void SpinChangesSideWithTechniqueAndFootWhilePowerChangesFlightTime()
    {
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        (int side,int ticks) Fly(ShotMethod method,int power,string foot="R")
        {
            var c=Create();
            var s=new BreakState { Ball=new Point(0,32000), Winger=new BreakActor { foot=foot } };
            c.Open(1);
            c.Begin(1,FirstAction.Shoot,North,null);
            c.Release(1,0,1000,2,method,power);
            c.Strike(s,default,p.play);
            int side=0;
            for(int i=0;i<180;i++)
            {
                var result=c.Advance(ref s,p.play);
                if (i==20) side=s.Ball.X;
                if (result==PlayResult.Live) continue;
                Assert.AreEqual(PlayResult.Goal,result);
                Assert.AreEqual(2290,c.AimHeight);
                return (side,c.FlightTicks);
            }
            Assert.Fail("Unresolved shot");
            return default;
        }
        var normal=Fly(ShotMethod.Normal,75);
        Assert.Zero(normal.side);
        Assert.Less(Fly(ShotMethod.Power,75).ticks,normal.ticks);
        Assert.Less(Fly(ShotMethod.Normal,100).ticks,Fly(ShotMethod.Normal,25).ticks);
        Assert.Greater(Fly(ShotMethod.Finesse,75).side,0);
        Assert.Less(Fly(ShotMethod.Trivela,75).side,0);
        Assert.Less(Fly(ShotMethod.Finesse,75,"L").side,0);
    }

    [Test]
    public void InterceptionDiscardsShot()
    {
        var fixture=JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var run=new WingerRun(fixture.Load("delay").State,p,true) { ReceiveAssist=true };
        run.Play.EnableReceiving();
        run.Input(1,RunControl.Steer,RunPhase.Down,0,1000);
        run.Input(2,RunControl.Sprint,RunPhase.Down);
        var c=run.Play.Contact;
        bool queued=false;
        for(int i=0;i<p.play.duration;i++)
        {
            run.Step();
            if (c.Active && !queued)
                queued=c.Begin(3,FirstAction.Shoot,North,null) && c.Release(3,0,0);
        }
        Assert.True(queued);
        Assert.AreEqual(ShotStage.Interrupted,c.Shot);
        Assert.AreEqual(PlayResult.Intercepted,run.Play.Result);
        Assert.AreEqual(FirstAction.None,c.Action);
        Assert.False(c.Struck);
    }
}
