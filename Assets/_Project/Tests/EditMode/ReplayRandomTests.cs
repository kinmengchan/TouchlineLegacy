using NUnit.Framework;
using Touchline.Domain;

public class ReplayRandomTests
{
    [Test]
    public void SequenceIsVersionedAndResumable()
    {
        var stream = new ReplayRandom(1);
        Assert.That(stream.Next(), Is.EqualTo(270369u));
        Assert.That(stream.Next(), Is.EqualTo(67634689u));
        var resumed = new ReplayRandom(stream.State);
        Assert.That(resumed.Next(), Is.EqualTo(stream.Next()));
        Assert.That(new ReplayRandom(0).Next(), Is.Not.Zero);
    }
}
