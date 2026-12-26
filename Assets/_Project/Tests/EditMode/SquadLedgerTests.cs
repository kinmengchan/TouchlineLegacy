using System;
using System.Linq;
using NUnit.Framework;
using Touchline.Domain;
using UnityEngine;

public class SquadLedgerTests
{
    SquadSheet sheet;
    SquadLedger ledger;
    PlayerRecord[] roster;
    string[] looks;

    [SetUp]
    public void Build()
    {
        sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        ledger=new SquadLedger();
        roster=sheet.players.Select(p=>ledger.Resolve(p.id,p)).ToArray();
        looks=roster.Select(p=>"000000000").ToArray();
    }

    [Test]
    public void AllRecordsAreUniqueAndMatchCityContacts()
    {
        Assert.AreEqual(32,roster.Select(p=>p.id).Distinct().Count());
        var city=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
        foreach(var player in roster)
        {
            Assert.AreEqual(24,player.ratings.Length);
            Assert.True(player.ratings.All(r=>r>=1 && r<=99));
            if(string.IsNullOrEmpty(player.cityId)) continue;
            var person=city.people.Single(p=>p.id==player.cityId);
            Assert.AreEqual(person.name,player.name);
            Assert.AreEqual(person.age,player.startingAge);
        }
    }

    [Test]
    public void AppearanceSnapshotsAndSubstitutesSurviveReload()
    {
        var game=FullMatch.Start(71);
        Assert.False(ledger.Complete(game,"test",sheet,roster,looks));
        game.finished=true;
        game.subs[0]=1;
        Assert.True(ledger.Complete(game,"test",sheet,roster,looks));
        looks[6]="111111111";
        var copy=JsonUtility.FromJson<SquadLedger>(JsonUtility.ToJson(ledger));
        Assert.False(copy.Complete(game,"test",sheet,roster,looks));
        Assert.AreEqual("000000000",copy.history.Single().looks[6]);
        Assert.True(copy.history.Single().Played(roster[22].id));
        Assert.False(copy.history.Single().Played(roster[23].id));
        var drill=FullMatch.Start(71,Situation.Penalty);
        drill.finished=true;
        Assert.False(copy.Complete(drill,"retry",sheet,roster,looks));
        Assert.AreEqual(1,copy.round);
    }

    [Test]
    public void SeasonBoundaryAgesOnceAndPreservesTheOriginalRecord()
    {
        var game=FullMatch.Start(872101);
        game.finished=true;
        var veteran=roster[4];
        var pace=veteran.ratings[9]+veteran.ratings[10];
        var age=veteran.Age(1);
        for(int i=0;i<14;i++) ledger.Complete(game,i.ToString(),sheet,roster,looks);
        Assert.AreEqual(2,ledger.season);
        Assert.AreEqual(age+1,veteran.Age(ledger.season));
        Assert.AreEqual(age,ledger.history[0].ages[4]);
        Assert.AreEqual(26,roster[6].Age(2));
        Assert.AreEqual(pace-1,veteran.ratings[9]+veteran.ratings[10]);
        Assert.AreSame(veteran,ledger.Resolve(veteran.id,roster[8]));
        veteran.ratings[9]=veteran.ratings[10]=45;
        veteran.CloseSeason(2,32,45);
        Assert.AreEqual(45,veteran.ratings[10]);
    }
}
