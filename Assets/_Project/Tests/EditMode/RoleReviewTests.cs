using NUnit.Framework;
using Touchline.Domain;

public class RoleReviewTests
{
    [Test]
    public void UnplayedOfferKeepsProcessGrade()
    {
        var grade=new Grade(Contribution.Offer,100,100,100,100,0);
        Assert.AreEqual(85,grade.Process);
        Assert.AreEqual(0,grade.Impact);
        var received=new Grade(Contribution.Offer,100,100,100,100,100);
        Assert.AreEqual(grade.Process,received.Process);
        Assert.AreEqual(15,received.Impact);
        var review=new RoleReview();
        for (int i=0;i<120;i++) review.Record(1,BreakPhase.Attack,1,WingerDuty.HoldWidth,grade);
        Assert.AreEqual(1,review.Count);
        review.Record(1,BreakPhase.Loss,1,WingerDuty.Recover,grade);
        Assert.AreEqual(2,review.Count);
    }

    [TestCase(false,false)]
    [TestCase(true,false)]
    [TestCase(true,true)]
    public void MovementAloneDoesNotCreateCredit(bool followed,bool shot)
    {
        var review=new RoleReview();
        var s=new BreakState();
        s.Winger.x=15000;
        s.Defender.vy=30;
        for (int i=0;i<60;i++)
        {
            s.Winger.y+=80;
            if (i==10) s.Defender.vx=80;
            s.Defender.x+=s.Defender.vx;
            review.Observe(s,followed,true);
        }
        review.Assess(s,new OfferLog(),new Option(shot?BreakAction.Shot:BreakAction.Carry,90,50,90,70),
            PlayResult.Saved,650);
        Assert.AreEqual(followed && shot ? 1 : 0,review.Count);
        if (review.Best.HasValue) Assert.AreEqual(Contribution.Decoy,review.Best.Value.Kind);
    }
}
