using NUnit.Framework;
using Touchline.Domain;

public class ScanTests
{
    [Test]
    public void ShoulderPassUsesObservedRunAndExpiresAtNinetyTicks()
    {
        var game=FullMatch.Start(872101,Situation.Escape);
        var scan=new ScanMemory();
        for(int i=0;i<22;i++) if(i!=6 && i!=7) game.cards[i]=2;
        game.squad[7].x=1000; game.squad[7].y=35000; game.squad[7].vx=50;
        scan.ObserveSquad(game,7,true);
        Assert.True(scan.Visible);
        game.squad[7].x=-4000;
        game.squad[7].vx=-100;
        game.tick=90;
        scan.ObserveSquad(game,7,false);
        Assert.False(game.PassFromScan(7,scan,75));
        game.tick=89;
        Assert.True(game.PassFromScan(7,scan,75));
        Assert.AreEqual(1600,game.targetX);
        Assert.AreEqual(35000,game.targetY);
    }

    [Test]
    public void OccludedAndReplacedRunnersCannotBeAutoSelected()
    {
        var game=FullMatch.Start(872101,Situation.Escape);
        var scan=new ScanMemory();
        game.squad[7].x=game.x-6000; game.squad[7].y=game.y;
        game.squad[14].x=game.x-3000; game.squad[14].y=game.y;
        scan.ObserveSquad(game,7,true);
        Assert.False(scan.Visible);
        Assert.False(game.PassFromScan(7,scan,75));
        game.cards[14]=2;
        scan.ObserveSquad(game,7,true);
        Assert.True(scan.Visible);
        game.squad[7].id=23;
        Assert.False(game.PassFromScan(7,scan,75));
    }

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
