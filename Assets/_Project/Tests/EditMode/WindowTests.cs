using NUnit.Framework;
using Touchline.Domain;

public class WindowTests
{
    [Test]
    public void OnlyReachableMeaningfulChangesRearm()
    {
        var window=new ContactWindow();
        bool Try(int y,ContactOptions options,int revision=0,int touch=1) =>
            window.TryOpen(1,touch,BreakPhase.Attack,revision,20,default,new Point(-8000,y),
                new Point(8000,y),250,132,3,650,options);
        Assert.False(Try(15000,ContactOptions.Return));
        Assert.False(Try(0,ContactOptions.Routine));
        Assert.True(Try(0,ContactOptions.Return));
        Assert.That(window.Tick,Is.InRange(20,92));
        Assert.False(Try(0,ContactOptions.Return));
        Assert.True(Try(0,ContactOptions.Contest,1));
        Assert.False(Try(0,ContactOptions.Contest,1));
        Assert.True(Try(0,ContactOptions.Finish,1,2));
        Assert.AreEqual(3,window.Count);
    }

    [Test]
    public void MomentumMattersForShortWindow()
    {
        bool Reach(int vx) => new ContactWindow().TryOpen(1,1,BreakPhase.Attack,0,0,
            new BreakActor { vx=vx },new Point(2500,0),new Point(1000,0),250,132,3,650,ContactOptions.Pressure);
        Assert.True(Reach(100));
        Assert.False(Reach(-100));
    }
}
