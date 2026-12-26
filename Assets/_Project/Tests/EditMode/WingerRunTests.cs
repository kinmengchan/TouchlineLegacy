using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using Touchline.Gameplay;
using UnityEngine;
using static Touchline.Gameplay.RunControl;
using static Touchline.Gameplay.RunPhase;

public class WingerRunTests
{
    static WingerRun Start(bool mirror = false)
    {
        var fixture = JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        var profile = JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        return new WingerRun(fixture.Load("close",mirror).State,profile);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AssistHandlesReleaseAndAllowsNewDrag(bool overrideRun)
    {
        var fixture=JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var run=new WingerRun(fixture.Load("close").State,p,true) { ReceiveAssist=true };
        run.Input(1,Steer,Down,0,1000);
        for(int i=0;i<90 && !run.Guiding;i++) run.Step();
        Assert.True(run.Guiding);
        run.Input(1,Steer,Up);
        Assert.True(run.Guiding);
        if(overrideRun)
        {
            run.Input(2,Steer,Down,0,-1000);
            Assert.False(run.Guiding);
        }
        Steps(run,p.play.duration);
        Assert.AreEqual(overrideRun ? PlayResult.Missed : PlayResult.Received,run.Play.Result);
    }

    [Test]
    public void AssistDoesNotBypassInterception()
    {
        var fixture=JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));
        var p=JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var run=new WingerRun(fixture.Load("delay").State,p,true) { ReceiveAssist=true };
        run.Input(1,Steer,Down,0,1000);
        run.Input(2,Sprint,Down);
        Steps(run,p.play.duration);
        Assert.AreEqual(PlayResult.Intercepted,run.Play.Result);
    }

    static void Steps(WingerRun run,int count)
    {
        for (int i=0; i<count; i++) run.Step();
    }

    [Test]
    public void ThreeFingersHaveIndependentOwnership()
    {
        var run = Start();
        var original = run.State;
        Assert.IsTrue(run.Input(11,Steer,Down,0,1000));
        Assert.IsFalse(run.Input(11,Sprint,Down));
        Assert.IsTrue(run.Input(12,Sprint,Down));
        Assert.IsTrue(run.Input(13,Call,Down));
        Assert.IsFalse(run.Input(14,Call,Down));
        Assert.IsFalse(run.Input(14,Steer,Up));
        Steps(run,60);
        Assert.Greater(run.State.Winger.vy,original.Winger.vy);
        Assert.AreEqual(1,run.Calls);
        Assert.AreEqual(original.Carrier,run.State.Carrier);
        Assert.AreEqual(original.BallOwner,run.State.BallOwner);
        Assert.AreEqual(original.Ball,run.State.Ball);
        run.Input(13,Call,Up);
        run.Input(12,Sprint,Up);
        Assert.IsTrue(run.Held(Steer));
        int peak = run.State.Winger.vy;
        Steps(run,30);
        Assert.Less(run.State.Winger.vy,peak);
        Assert.Greater(run.State.Winger.vy,0);
        run.Input(11,Steer,Up);
        run.Step();
        Assert.Greater(run.State.Winger.vy,0);
        Steps(run,40);
        Assert.AreEqual(0,run.State.Winger.vy);
        Assert.AreEqual(0,run.State.Winger.vx);
        Assert.AreEqual(6,run.History.Count);
        Assert.AreEqual(original.ClockTicks+60,run.History[3].Tick);
        Assert.AreEqual(13,run.History[3].Pointer);
        for (int i=0;i<run.History.Count;i++) Assert.AreEqual(i,run.History[i].Sequence);
    }

    [Test]
    public void CancellationAndPauseRequireFreshDown()
    {
        var run = Start();
        run.Input(1,Steer,Down,1000,0);
        run.Input(2,Sprint,Down);
        Steps(run,25);
        run.Input(2,Sprint,Cancel);
        Assert.IsFalse(run.Held(Sprint));
        run.Input(3,Call,Down);
        run.SetPaused(true);
        var frozen = run.State;
        Steps(run,60);
        Assert.AreEqual(frozen,run.State);
        Assert.IsFalse(run.Input(2,Sprint,Down));
        run.SetPaused(false);
        Assert.IsFalse(run.Input(1,Steer,Move,-1000,0));
        Assert.IsFalse(run.Held(Steer) || run.Held(Sprint) || run.Held(Call));
        Steps(run,50);
        Assert.AreEqual(0,run.State.Winger.vx);
        Assert.AreEqual(0,run.State.Winger.vy);
        Assert.IsTrue(run.Input(1,Steer,Down,1000,0));
    }

    [TestCase(1000,0,34000,0)]
    [TestCase(-1000,0,-34000,0)]
    [TestCase(0,1000,0,52000)]
    [TestCase(0,-1000,0,0)]
    public void BoundaryStopsOutwardVelocity(int x,int y,int endX,int endY)
    {
        var run = Start();
        run.Input(4,Steer,Down,x,y);
        Steps(run,900);
        if (x != 0) Assert.AreEqual(endX,run.State.Winger.x);
        else Assert.AreEqual(endY,run.State.Winger.y);
        Assert.AreEqual(0,run.State.Winger.vx);
        Assert.AreEqual(0,run.State.Winger.vy);
    }

    [Test]
    public void MirroredDragsProduceMirroredLanes()
    {
        var right = Start();
        var left = Start(true);
        right.Input(0,Steer,Down,-1000,1000);
        left.Input(0,Steer,Down,1000,1000);
        Steps(right,120);
        Steps(left,120);
        var mirrored = left.State;
        mirrored.Mirror();
        Assert.AreEqual(right.State,mirrored);
        Assert.LessOrEqual(mirrored.Winger.vx*mirrored.Winger.vx+
            mirrored.Winger.vy*mirrored.Winger.vy,86*86);
    }
}
