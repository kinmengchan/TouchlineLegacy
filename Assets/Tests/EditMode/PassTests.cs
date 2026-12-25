using NUnit.Framework;
using Touchline.Domain;

public class PassTests
{
    [TestCase(20000, "66F8F3C97FFBAB2A")]
    [TestCase(26000, "94A8026E1CE81083")]
    public void MatchesHeadlessWingerReplay(int lbX, string expected)
    {
        var rw = new Point(23000, 29000);
        var pass = new PassDrill(71, new Point(8000, 23000), rw, rw,
            new Marker(0, new Point(7000, 39000)),
            new Marker(1, new Point(11000, 28000)),
            new Marker(2, new Point(0, 49000)),
            new Marker(3, new Point(lbX, 32000)),
            new Marker(4, new Point(-7000, 38000)));
        Assert.That(pass.MarginSeconds(), Is.EqualTo(-0.170).Within(0.001));
        for (int i = 0; i < 600; i++) pass.Step();
        Assert.That(pass.Outcome, Is.EqualTo(Result.Intercepted));
        Assert.That(pass.Interceptor, Is.EqualTo(3));
        Assert.That(pass.Hash.ToString("X16"), Is.EqualTo(expected));
    }

    [Test]
    public void MotionDuringReactionChangesLaneMargin()
    {
        var aim = new Point(15000, 0);
        double Margin(int speed) => new PassDrill(71, default, aim, aim,
            new Marker(1, new Point(10000, 3000), new Point(0, speed))).MarginSeconds();
        Assert.That(Margin(-100), Is.LessThan(Margin(0)));
        Assert.That(Margin(100), Is.GreaterThan(Margin(0)));
    }

    [Test]
    public void EarlierContactWinsThenLowerId()
    {
        var aim = new Point(15000, 0);
        var pass = new PassDrill(71, default, aim, aim,
            new Marker(1, aim), new Marker(4, new Point(6000, 0)), new Marker(2, new Point(6000, 0)));
        for (int i = 0; i < 60; i++) pass.Step();
        Assert.That(pass.Interceptor, Is.EqualTo(2));
    }
}
