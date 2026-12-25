using System.Collections;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine.TestTools;

public class ReplayTests
{
    [UnityTest]
    public IEnumerator FrameBoundariesPreserveFlight()
    {
        var aim = new Point(15000, 0);
        var continuous = new PassDrill(71, default, aim, aim);
        var grouped = new PassDrill(71, default, aim, aim);
        for (int i = 0; i < 60; i++) continuous.Step();
        for (int frame = 0; frame < 10; frame++)
        {
            for (int i = 0; i < 6; i++) grouped.Step();
            yield return null;
        }
        Assert.That(grouped.Outcome, Is.EqualTo(Result.Received));
        Assert.That(grouped.Hash, Is.EqualTo(continuous.Hash));
    }
}
