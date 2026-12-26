using NUnit.Framework;
using Touchline.Domain;
using Touchline.Gameplay;
using UnityEngine;
using System.IO;

public class WingerDutyTests
{
    [Test]
    public void ObservedCoverAndPhaseDetermineMirroredTargets()
    {
        var p = JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var s = JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json")).Load("close").State;
        var run = new WingerRun(s,p);
        run.Input(0,RunControl.Steer,RunPhase.Down);
        for (int tick=0;tick<60;tick++) run.Step();
        Assert.AreEqual(60,run.PositionedTicks);
        var wide = p.role.Read(s,BreakPhase.Attack,false,false);
        Assert.AreEqual(24240,wide.Target.X);
        Assert.IsTrue(wide.InPosition);
        s.Winger.x = 8800;
        Assert.IsFalse(p.role.Read(s,BreakPhase.Attack,false,false).InPosition);
        var overlap = p.role.Read(s,BreakPhase.Attack,true,false);
        Assert.AreEqual(WingerDuty.InsideSupport,overlap.Duty);
        Assert.IsTrue(overlap.InPosition);
        s.Mirror();
        Assert.AreEqual(-overlap.Target.X,p.role.Read(s,BreakPhase.Attack,true,false).Target.X);
        s.Winger.x = s.Ball.X;
        Assert.AreEqual(WingerDuty.Recover,p.role.Read(s,BreakPhase.Loss,false,false).Duty);
        Assert.AreEqual(WingerDuty.Press,p.role.Read(s,BreakPhase.Loss,false,true).Duty);
        Assert.AreEqual(WingerDuty.OfferFeet,p.role.Read(s,BreakPhase.Regain,false,true).Duty);
    }
}
