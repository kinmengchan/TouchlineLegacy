using NUnit.Framework;
using Touchline.Domain;
using Touchline.Gameplay;
using UnityEngine;
using System.IO;

public class SupportTests
{
    [Test]
    public void ClaimsAreStableAndSwitchAtObservableUpdate()
    {
        var s = JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json")).Load("close").State;
        var p = JsonUtility.FromJson<SteeringProfile>(File.ReadAllText("data/steering.v1.json"));
        var plan = new SupportPlan();
        var a = s.Carrier;
        SupportClaim Human(int x,int y) => new SupportClaim(s.Winger,SupportAction.Hold,new Point(x,y),3,86);
        SupportClaim Next(SupportClaim other) => plan.Review(s,a,other,p.role,p.runMmPerTick);
        var hold = Next(Human(s.Winger.x,s.Winger.y));
        Assert.AreEqual(SupportAction.Hold,hold.Action);
        var diagonal = SupportPlan.Propose(s,a,p.role,86,SupportAction.Penetrate);
        var check = SupportPlan.Propose(s,a,p.role,86,SupportAction.Short);
        Assert.Greater(diagonal.Target.Y,hold.Target.Y);
        Assert.Less(check.Target.Y,hold.Target.Y);
        var same = Human(a.x,a.y);
        s.ClockTicks+=5;
        Assert.AreEqual(hold,Next(same));
        s.ClockTicks++;
        var change = Next(same);
        Assert.GreaterOrEqual(System.Math.Abs(change.Target.Y-a.y),p.role.separation/2);
        for (int i=0;i<12;i++)
        {
            var from = new Point(a.x,a.y);
            SupportPlan.Move(ref a,change.Target,86);
            Assert.LessOrEqual(from.SquaredDistance(new Point(a.x,a.y)),86*86);
            s.ClockTicks++;
            Assert.AreEqual(change.Action,Next(same).Action);
        }
        var target = new Point(0,0);
        var slow = new SupportClaim(s.Winger,SupportAction.Wide,target,1,86);
        var quick = new SupportClaim(s.Carrier,SupportAction.Short,target,1,86);
        Assert.IsTrue(quick.Wins(slow));
        Assert.IsTrue(new SupportClaim(s.Winger,SupportAction.Wide,target,2,86).Wins(quick));
        a = s.Carrier;
        a.id = 7;
        Assert.IsTrue(new SupportClaim(a,SupportAction.Wide,target,1,86).Wins(quick));
    }
}
