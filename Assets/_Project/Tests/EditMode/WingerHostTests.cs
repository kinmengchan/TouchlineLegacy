using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using Touchline.Presentation;

public class WingerHostTests
{
    // Captured from the unchanged tests/Headless runner before host integration.
    [TestCase(false, Result.Intercepted, "66F8F3C97FFBAB2A")]
    [TestCase(false, Result.Received,    "6167D2F5CF1DB128")]
    [TestCase(false, Result.Missed,      "BACC6C818211A2FB")]
    [TestCase(true,  Result.Intercepted, "94A8026E1CE81083")]
    [TestCase(true,  Result.Received,    "0E35C34CD108BCD8")]
    [TestCase(true,  Result.Missed,      "C67D8E6E3B9D8C2B")]
    public void PairedMobileReplayMatchesHeadless(bool outside, Result result, string expected)
    {
        var hash = WingerSmoke.ReplayPair(File.ReadAllText("data/winger.json"), outside, result);
        Assert.That(hash.ToString("X16"), Is.EqualTo(expected));
    }
}
