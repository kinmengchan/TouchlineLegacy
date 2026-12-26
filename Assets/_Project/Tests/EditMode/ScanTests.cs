using NUnit.Framework;
using Touchline.Domain;

public class ScanTests
{
    [Test]
    public void HiddenMotionCannotUpdateLastPosition()
    {
        var scan = new ScanMemory();
        var actor = new BreakActor { id=8, x=10000 };
        scan.Observe(10,default,actor,true,default,default);
        actor.x=11000;
        scan.Observe(11,default,actor,true,new BreakActor { id=4,x=4000 },default);
        Assert.IsFalse(scan.Visible);
        Assert.AreEqual(1,scan.Occlusions);
        Assert.AreEqual(10000,scan.Last.x);
        scan.Observe(60,default,actor,false,default,default);
        Assert.AreEqual(40,scan.Remaining(60));
        Assert.AreEqual(0,scan.Remaining(100));
        scan.Observe(101,default,actor,true,default,default);
        Assert.AreEqual(11000,scan.Last.x);
    }
}
