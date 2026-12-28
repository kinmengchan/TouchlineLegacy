using System;
using System.Collections.Generic;
using NUnit.Framework;
using Touchline.Domain;
using Touchline.Presentation;
using UnityEngine;

public class FootballerLookTests
{
    [Test]
    public void SummerMoveKeepsTheFootballersFace()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var country=Array.Find(pack.nations,n=>n.code=="ENG");
        var league=new LeaguePyramid(country,2026,0);
        var clubs=Array.ConvertAll(league.table,t=>t.name);
        var old=new WorldSquads("ENG",clubs,2026,2027,pack.worldPlayers);
        var next=new WorldSquads("ENG",clubs,2027,2027,pack.worldPlayers);
        int transfers=0;
        foreach(var club in clubs)
        for(int shirt=1;shirt<=16;shirt++)
        {
            var p=next.Player(club,shirt);
            if(p.origin==club) continue;
            var before=old.Player(p.origin,LeagueHistory.Shirt(p.origin,p.intake));
            Assert.AreEqual(before.id,p.id);
            string code=FootballerLook.CareerLook(p.id);
            Assert.True(FootballerLook.Valid(code));
            Assert.AreEqual(FootballerLook.CareerLook(before.id),code);
            transfers++;
        }
        Assert.Greater(transfers,0);
    }

    [Test]
    public void StarterAndReserveIdentitiesSurviveMatchSeedsAndSaveReload()
    {
        var looks=new HashSet<string>();
        for(int id=1;id<=32;id++)
        {
            var code=FootballerLook.ForPlayer(id);
            Assert.IsTrue(FootballerLook.Valid(code));
            if(id!=7) Assert.IsTrue(looks.Add(code),"Duplicate fixture preset "+id);
        }
        var nine=FootballerLook.ForPlayer(9);
        foreach(int seed in new[]{71,872101,1234})
        {
            var game=FullMatch.Start(seed);
            var copy=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
            Assert.AreEqual(nine,FootballerLook.ForPlayer(copy.squad[8].id));
            copy.squad[8].id=23;
            Assert.AreNotEqual(nine,FootballerLook.ForPlayer(copy.squad[8].id));
            Assert.AreEqual(nine,FootballerLook.ForPlayer(game.squad[8].id));
        }
    }

    [Test]
    public void NewSigningGetsOwnLookAndReturningPlayerKeepsTheirs()
    {
        var first=Guid.NewGuid();
        var second=Guid.NewGuid();
        var book=new ClubFaces();
        book.Register(9,first,"111111111");
        book=JsonUtility.FromJson<ClubFaces>(JsonUtility.ToJson(book));
        book.Register(9,first,"222222222");
        Assert.AreEqual("111111111",book.Resolve(9,null));
        book.Register(9,second,"222222222");
        Assert.AreEqual("222222222",book.Resolve(9,null));
        book=JsonUtility.FromJson<ClubFaces>(JsonUtility.ToJson(book));
        book.Register(18,first,"000000000");
        Assert.AreEqual("111111111",book.Resolve(18,null));
        Assert.AreEqual("222222222",book.Resolve(9,null));
    }

    [Test]
    public void FeaturesCycleIndependently()
    {
        Assert.IsFalse(FootballerLook.Valid("999999999"));
        for(int part=0;part<9;part++)
        {
            string code=FootballerLook.Original;
            int count=0;
            do
            {
                code=FootballerLook.Next(code,part);
                Assert.IsTrue(FootballerLook.Valid(code));
                for(int j=0;j<9;j++) if(j!=part) Assert.AreEqual('0',code[j]);
                Assert.Less(++count,8);
            } while(code!=FootballerLook.Original);
            Assert.GreaterOrEqual(count,3);
        }
    }
}
