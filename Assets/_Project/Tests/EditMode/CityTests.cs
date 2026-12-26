using System.Collections.Generic;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;
using static Touchline.Domain.Connection;

public class CityTests
{
    CityPack pack;
    [SetUp]
    public void Load() => pack = JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);

    [Test]
    public void AllResidentsHaveDistinctArtAndFriendOrRivalOutcomes()
    {
        var ids = new HashSet<string>();
        var art = new HashSet<string>();
        Assert.AreEqual(18,pack.people.Length);
        foreach (var p in pack.people)
        {
            Assert.IsTrue(ids.Add(p.id));
            Assert.IsTrue(art.Add(p.atlas+p.tile));
            Assert.NotNull(Resources.Load<Texture2D>("Glasswater/"+p.atlas));
            foreach (var line in new[]{p.name,p.place,p.opening,p.first,p.second,p.one,p.two,p.outing,
                p.plan,p.promise,p.alternative,p.kept,p.changed})
                Assert.IsNotEmpty(line,p.id);
            foreach (bool challenge in new[]{false,true})
            {
                var game = new CitySession();
                Assert.IsTrue(game.Commit(p,25,0,Cooperate));
                Assert.IsFalse(game.Commit(p,25,0,Challenge));
                Assert.IsTrue(game.Commit(p,25,1,Challenge));
                Assert.AreEqual("Rival",game.Find(p.id).Relationship(pack.rules));
                Assert.IsTrue(game.Commit(p,25,2,Meet));
                Assert.AreEqual("Friendly rival",game.Find(p.id).Relationship(pack.rules));
                Assert.IsTrue(game.Commit(p,25,3,challenge ? Challenge : Resolve));
                Assert.AreEqual(challenge ? "Friendly rival" : "Friend",game.Find(p.id).Relationship(pack.rules));
                Assert.IsTrue(game.Find(p.id).Complete);
            }
        }
    }

    [Test]
    public void OptionalAdultRoutesPersistAndDoNotOverlap()
    {
        int count=0;
        foreach (var p in pack.people)
        {
            var session = new CitySession();
            Assert.IsTrue(session.Commit(p,25,0,Meet));
            Assert.IsFalse(session.Commit(p,17,1,Date));
            Assert.AreEqual(p.romance,session.Commit(p,25,1,Date));
            if (!p.romance) continue;
            count++;
            Assert.GreaterOrEqual(p.age,18);
            Assert.IsNotEmpty(p.future);
            Assert.IsNotEmpty(p.ending);
            var other = System.Array.Find(pack.people,q => q.id != p.id && q.romance);
            Assert.IsTrue(session.Commit(other,25,2,Meet));
            Assert.IsFalse(session.Commit(other,25,3,Date));
            Assert.IsTrue(session.Commit(p,25,3,Cooperate));
            var declined = JsonUtility.FromJson<CitySession>(JsonUtility.ToJson(session));
            Assert.IsTrue(declined.Commit(p,25,4,Part));
            Assert.IsTrue(declined.Single);
            Assert.IsTrue(session.Commit(p,25,4,Couple));
            Assert.AreEqual("Girlfriend",session.Find(p.id).Relationship(pack.rules));
            var waiting = JsonUtility.FromJson<CitySession>(JsonUtility.ToJson(session));
            Assert.IsTrue(waiting.Commit(p,25,5,Wait));
            Assert.IsFalse(waiting.Find(p.id).Married);
            Assert.IsTrue(session.Commit(p,25,5,Marry));
            var loaded = JsonUtility.FromJson<CitySession>(JsonUtility.ToJson(session));
            Assert.AreEqual("Wife",loaded.Find(p.id).Relationship(pack.rules));
            Assert.IsFalse(loaded.Commit(p,25,6,Marry));
        }
        Assert.AreEqual(10,count);
    }
}
