using NUnit.Framework;
using Touchline.Domain;

public class ClockTests
{
    static int Advance(DecisionClock clock,double seconds)
    {
        int count=0;
        while(clock.Next(ref seconds)) count++;
        return count;
    }

    [Test]
    public void GuidedWaitsForInputAndNeverReopensSameContact()
    {
        var clock=new DecisionClock { Mode=ReceiveTiming.Guided };
        clock.Start(1);
        Assert.AreEqual(30,Advance(clock,1));
        clock.Approach(true);
        Assert.IsTrue(clock.Choosing);
        Assert.AreEqual(0,Advance(clock,600));
        Assert.False(clock.TimedOut);
        clock.End();
        Assert.False(clock.Start(1));
        Assert.AreEqual(60,Advance(clock,1));
        clock.Start(2);
        Assert.False(clock.Choosing);
    }

    [Test]
    public void SlowOnlyUntilDeadlineOrContact()
    {
        var clock=new DecisionClock();
        Assert.True(clock.Start(1));
        Assert.AreEqual(18,Advance(clock,2));
        Assert.AreEqual(18,Advance(clock,2));
        Assert.True(clock.TimedOut);
        Assert.False(clock.Start(1));
        Assert.AreEqual(60,Advance(clock,1));
        clock.Start(2);
        Assert.AreEqual(66,Advance(clock,4.5));
        clock.Start(3);
        Assert.AreEqual(18,Advance(clock,2));
        clock.End();
        Assert.AreEqual(60,Advance(clock,1));
        Assert.False(clock.TimedOut);
    }

    [TestCase(30)]
    [TestCase(60)]
    [TestCase(120)]
    public void FixedStepsAndPractice(int fps)
    {
        var clock=new DecisionClock { Untimed=true };
        clock.Start(1);
        Assert.AreEqual(0,Advance(clock,600));
        clock.Untimed=false;
        int ticks=0;
        for(int frame=0;frame<4*fps;frame++) ticks+=Advance(clock,1d/fps);
        Assert.AreEqual(36,ticks);
        Assert.False(clock.Active);
    }
}
