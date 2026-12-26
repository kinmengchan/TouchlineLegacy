using NUnit.Framework;
using Touchline.Domain;

public class OfferTests
{
    [Test]
    public void EvidenceClassifiesWithoutUsingOutcomeForDecision()
    {
        var actor = new BreakActor { id=7,x=6000,y=30000 };
        var lane = new Meeting(new Point(0,30000),actor,6,new BreakActor { y=49000 });
        var o = new Offer { End=12, Perceived=lane };
        Assert.AreEqual(OfferReason.Unseen,o.Reason);
        o.FirstSight=0;
        o.Recognised=9;
        o.Strike=15;
        Assert.AreEqual(OfferReason.Late,o.Reason);
        o.End=20;
        Assert.AreEqual(OfferReason.Covered,o.Reason);
        o.Pass=new Option(BreakAction.Pass,60,60,60,60);
        o.Alternative=new Option(BreakAction.Shot,80,80,80,80);
        Assert.AreEqual(OfferReason.Better,o.Reason);
        o.Alternative=new Option(BreakAction.Carry,68,68,68,68);
        Assert.AreEqual(OfferReason.Comparable,o.Reason);
        o.Alternative=new Option(BreakAction.Carry,51,51,51,51);
        Assert.AreEqual(OfferReason.Defect,o.Reason);
        o.Chosen=o.Pass.Value;
        o.Outcome=PlayResult.Intercepted;
        Assert.AreEqual(OfferReason.Delivery,o.Reason);
        o.Offside=true;
        Assert.AreEqual(OfferReason.Covered,o.Reason);
    }

    [Test]
    public void BriefUnseenLaneSurvivesClosure()
    {
        var log=new OfferLog();
        var s = new BreakState { Winger=new BreakActor { id=7,x=6000,y=30000 },
            Ball=new Point(0,30000), Defender=new BreakActor { y=41000 },Keeper=new BreakActor { y=50000 } };
        void Sample(int tick) => log.Sample(tick,s,6,default,false,default,System.Array.Empty<Option>(),default);
        Sample(0);
        s.Defender.x=5000; s.Defender.y=30000;
        Sample(1);
        Assert.IsTrue(log.Latest.Closed);
        Assert.AreEqual(0,log.Latest.End);
        Assert.AreEqual(OfferReason.Unseen,log.Latest.Reason);
        s.Defender.y=41000;
        Sample(2);
        Assert.AreEqual(2,log.Latest.Id);
    }
}
