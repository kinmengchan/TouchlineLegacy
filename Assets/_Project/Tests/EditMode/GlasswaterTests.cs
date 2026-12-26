using System;
using System.IO;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class GlasswaterTests
{
    static GlasswaterFixture Read() =>
        JsonUtility.FromJson<GlasswaterFixture>(File.ReadAllText("data/glasswater.v1.json"));

    [TestCase("close", 872101, -1)]
    [TestCase("follow", 872102, 1)]
    [TestCase("delay", 872103, 0)]
    public void PairedStartsAndRetry(string variant, int seed, int lateral)
    {
        var fixture = Read();
        var right = fixture.Load(variant).State;
        var drill = fixture.Load(variant, true);
        var left = drill.State;
        Assert.AreEqual(seed, right.Seed);
        Assert.AreEqual(5232 * 60, right.ClockTicks);
        Assert.AreEqual(8, right.BallOwner);
        Assert.AreEqual(1, right.HomeGoals);
        Assert.AreEqual(1, right.AwayGoals);
        Assert.AreEqual(lateral, Math.Sign(right.Defender.vx));
        Assert.Greater(right.Winger.x, right.Carrier.x);
        Assert.Less(right.Winger.y, right.Ball.Y);
        Assert.IsFalse(right.InOffsidePositionAtRelease(7));
        Assert.IsFalse(left.InOffsidePositionAtRelease(7));
        Assert.AreEqual(-right.Ball.X, left.Ball.X);
        Assert.AreEqual(right.Seed, left.Seed);
        CheckMirror(right.Carrier, left.Carrier);
        CheckMirror(right.Winger, left.Winger);
        CheckMirror(right.Defender, left.Defender);
        CheckMirror(right.Keeper, left.Keeper);
        drill.State.Mirror();
        Assert.AreEqual(right, drill.State);
        drill.State.Mirror();
        Assert.AreEqual(left, drill.State);
        drill.State.ClockTicks += 600;
        drill.State.BallOwner = 4;
        drill.State.Ball = default;
        drill.State.Winger.y += 9000;
        drill.State.HomeGoals++;
        drill.Reset();
        Assert.AreEqual(left, drill.State);
    }

    static void CheckMirror(BreakActor a, BreakActor b)
    {
        Assert.AreEqual(-a.x, b.x);
        Assert.AreEqual(-a.vx, b.vx);
        Assert.AreEqual(-a.faceX, b.faceX);
        Assert.AreNotEqual(a.foot, b.foot);
        Assert.AreEqual(a.y, b.y);
        Assert.AreEqual(a.vy, b.vy);
        Assert.AreEqual(a.faceY, b.faceY);
        Assert.AreEqual(a.id, b.id);
        Assert.AreEqual(a.team, b.team);
    }

    [TestCase(34500, 30000, 34500, 49000, false)]
    [TestCase(34501, 30000, 34500, 49000, true)]
    [TestCase(35000, 35000, 34500, 49000, false)]
    [TestCase(35000, 35001, 34500, 49000, false)]
    [TestCase(35000, 31000, 38000, 33000, true)]
    [TestCase(0, -1000, -200, 42000, false)]
    public void ReleaseUsesLiveGeometry(int receiver, int ball, int defender, int keeper, bool expected)
    {
        var state = Read().Load("delay").State;
        state.Winger.y = receiver;
        state.Ball = new Point(0, ball);
        state.Defender.y = defender;
        state.Keeper.y = keeper;
        Assert.AreEqual(expected, state.InOffsidePositionAtRelease(7));
        state.Mirror();
        Assert.AreEqual(expected, state.InOffsidePositionAtRelease(7));
    }

    [Test]
    public void RejectsInvalidFixtures()
    {
        var fixture = Read();
        Assert.Throws<ArgumentOutOfRangeException>(() => fixture.Load("unknown"));
        fixture.version++;
        Assert.Throws<ArgumentException>(() => fixture.Load("follow"));
        fixture = Read();
        fixture.winger.y = fixture.ballY;
        Assert.Throws<ArgumentException>(() => fixture.Load("close"));
        fixture = Read();
        fixture.variants[1] = fixture.variants[0];
        Assert.Throws<ArgumentException>(() => fixture.Load("delay"));
    }
}
