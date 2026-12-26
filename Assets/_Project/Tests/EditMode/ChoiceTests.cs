using NUnit.Framework;
using Touchline.Domain;

public class ChoiceTests
{
    [Test]
    public void CalibrationAndIntent()
    {
        var pass = BreakAction.Pass;
        var carry = BreakAction.Carry;
        Assert.AreEqual(8500,new Option(pass,90,90,85,70).Score);
        Assert.AreEqual(4525,new Option(carry,45,50,40,45).Score);
        Assert.AreEqual(3225,new Option(pass,25,30,40,40).Score);
        Assert.AreEqual(7775,new Option(BreakAction.Shot,95,30,100,85).Score);
        foreach (var style in new[]{Preference.Creator,Preference.Patient,Preference.Secure})
        {
            var lead = new Option(pass,75,70,75,65,style);
            var hold = new Option(carry,70,80,65,70,style);
            Assert.AreEqual(7175,lead.Score);
            Assert.AreEqual(7150,hold.Score);
            Assert.AreEqual(style.Tempo < 0 ? carry : pass,Option.Pick(new[]{lead,hold}).Action);
            Assert.AreEqual(hold.Action,Option.Pick(new[]{hold},lead).Action);
        }
        var challenger = new Option(pass,60,60,60,60,Preference.Creator,called:true);
        var incumbent = new Option(carry,68,68,68,68,Preference.Creator);
        Assert.AreEqual(pass,Option.Pick(new[]{incumbent,challenger}).Action);
        incumbent = new Option(carry,68,68,68,69,Preference.Creator);
        Assert.AreEqual(carry,Option.Pick(new[]{challenger,incumbent}).Action);
    }

    [Test]
    public void NoHiddenCorrectionOrReversedBonus()
    {
        var seen = new Sighting();
        Assert.IsFalse(seen.Ready(60,99,8));
        var runner = new BreakActor { id=7, x=10000, vy=80 };
        seen.See(runner,0);
        var pattern = new Rehearsal { From=8,To=7,Direction=1,Chemistry=100,Reps=3 };
        Assert.IsTrue(seen.Ready(3,99,8,pattern));
        pattern.From=7; pattern.To=8;
        Assert.IsFalse(seen.Ready(3,99,8,pattern));
        Assert.IsTrue(seen.Ready(6,99,8));
        Assert.IsFalse(seen.Ready(6,1,8));
        runner.vy=0;
        var predicted = seen.Estimate(12).Value;
        Assert.AreEqual(960,predicted.y);
        var pass = new Meeting(default,predicted,4,null);
        Assert.IsNull(pass.Margin);
        Assert.Greater(pass.Target.Y,960);
        Assert.Less(new Meeting(default,predicted,4,new BreakActor { x=5000,y=2400 }).Margin.Value,0);
        Assert.AreEqual(2400,seen.Estimate(89).Value.y);
        Assert.IsNull(seen.Estimate(90));
    }
}
