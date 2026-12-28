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
    public void GlasswaterWeatherAndChanceMeetingsReplayWithoutReplacingPlans()
    {
        var data=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(w.Shortlist(System.Array.Find(data.nations,n=>n.code=="MAS")));
        Assert.True(w.Sign(data.nations,"MAS",w.offers[0]));
        var skies=new HashSet<CityWeather>();
        int sightings=0;
        for(int slot=0;slot<84;slot++)
        {
            w.slot=slot;
            var before=JsonUtility.ToJson(w);
            var guide=new GlasswaterGuide(w,data,pack);
            skies.Add(guide.weather);
            var copy=JsonUtility.FromJson<AcademyWeek>(before);
            var replay=new GlasswaterGuide(copy,data,pack);
            Assert.AreEqual(guide.weather,replay.weather);
            Assert.AreEqual(guide.encounter?.speaker,replay.encounter?.speaker);
            Assert.AreEqual(before,JsonUtility.ToJson(w));
            if(guide.encounter==null) continue;
            sightings++;
            var scene=guide.encounter;
            Assert.False(w.Matchday);
            Assert.AreEqual(1,w.Period);
            Assert.Null(guide.local);
            Assert.False(guide.visits.Exists(s=>GlasswaterGuide.Locate(s.location)==scene.area));
            if(guide.outing!=null) Assert.AreNotEqual(GlasswaterGuide.Locate(guide.outing.place),scene.area);
            var after=copy.Preview(scene.session);
            Assert.True(scene.Join(copy,data,pack));
            Assert.AreEqual(slot+1,copy.slot);
            Assert.AreEqual(after.energy,copy.energy);
            Assert.AreEqual(after.fatigue,copy.fatigue);
            Assert.AreEqual(w.credits,copy.credits);
            Assert.AreEqual(w.city.revision,copy.city.revision);
            Assert.False(scene.Join(copy,data,pack));
            w.returnSlot=slot+1;
            Assert.False(scene.Join(w,data,pack));
            w.returnSlot=0;
        }
        Assert.AreEqual(4,skies.Count);
        Assert.Greater(sightings,0);
        w.slot=1;
        w.offerSeed=872103;
        Assert.AreEqual(CityWeather.Showers,new GlasswaterGuide(w,data,pack).weather);
        var friend=System.Array.Find(pack.people,p=>p.id=="sofia");
        w.city.stories=new[]{new CityStory {person=friend.id,decisions=new[]{Meet},lastNight=1}};
        Assert.IsNull(new GlasswaterGuide(w,data,pack).encounter?.person);
        w.slot=22;
        bool met=false;
        for(int i=0;i<32;i++)
        {
            w.offerSeed++;
            var guide=new GlasswaterGuide(w,data,pack);
            if(guide.encounter?.person!=friend) continue;
            Assert.AreSame(friend,guide.At(District.Cafe));
            met=true;
            break;
        }
        Assert.True(met);
    }

    [Test]
    public void NeighboursRememberBothRoutesAcrossReloadsAndRespectCalendar()
    {
        var data=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(w.Shortlist(System.Array.Find(data.nations,n=>n.code=="MAS")));
        Assert.True(w.Sign(data.nations,"MAS",w.offers[0]));
        w.neighbours=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(1,w.neighbours.version);
        var hosts=new HashSet<string>();
        for(int i=1;i<420 && hosts.Count<3;i+=3)
        {
            w.slot=i;
            var scene=new GlasswaterGuide(w,data,pack).encounter;
            if(scene==null || !scene.HasStory || !hosts.Add(scene.speaker)) continue;
            int first=-1;
            foreach(bool other in new[]{false,true})
            {
                var copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
                var preview=copy.Preview(other ? scene.AlternativeSession : scene.session);
                Assert.True(scene.Join(copy,data,pack,other));
                Assert.AreEqual(preview.energy,copy.energy);
                Assert.False(scene.Join(copy,data,pack,!other));
                copy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(copy));
                Assert.True(copy.Upgrade());
                copy.energy=100; copy.fatigue=0;
                bool returned=false;
                for(int j=i+3;j<i+84;j+=3)
                {
                    copy.slot=j;
                    var follow=new GlasswaterGuide(copy,data,pack).encounter;
                    if(follow==null || follow.speaker!=scene.speaker) continue;
                    Assert.True(follow.Returning);
                    Assert.GreaterOrEqual((j-i)/3,pack.rules.quietDays);
                    Assert.AreEqual(other ? 2 : 1,follow.PreviousPath);
                    Assert.AreNotEqual(first,follow.session);
                    first=follow.session;
                    copy.returnSlot=j+1;
                    Assert.False(follow.Join(copy,data,pack));
                    copy.returnSlot=0;
                    Assert.True(follow.Join(copy,data,pack,other));
                    Assert.False(follow.Join(copy,data,pack));
                    Assert.True(copy.neighbours.Valid(copy.slot));
                    for(int later=j+3;later<j+45;later+=3)
                    {
                        copy.slot=later;
                        Assert.False(new GlasswaterGuide(copy,data,pack).encounter?.Returning==true);
                    }
                    returned=true;
                    break;
                }
                Assert.True(returned,scene.speaker);
            }
        }
        CollectionAssert.AreEquivalent(new[]{"Bea","Sol","Kit"},hosts);
        w.neighbours.version=2;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void LocalWindowsRememberBookingsAndExpireAcrossReloads()
    {
        var data=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(w.Shortlist(System.Array.Find(data.nations,n=>n.code=="MAS")));
        Assert.True(w.Sign(data.nations,"MAS",w.offers[0]));
        w.locals=default;
        Assert.True(w.Upgrade());
        Assert.AreEqual(1,w.locals.version);
        Assert.AreEqual(0,w.locals.bea);
        for(int day=0;day<7;day++)
        {
            var e=LocalEvent.OnDay(day);
            w.slot=day*3+e.period;
            var guide=new GlasswaterGuide(w,data,pack);
            Assert.AreSame(e,guide.local,day.ToString());
            Assert.True(guide.Highlight(e.area));
            var before=JsonUtility.ToJson(w);
            Assert.AreEqual(w.slot+1,w.Preview(e.session).locals.Last(e.area));
            Assert.AreEqual(before,JsonUtility.ToJson(w));
            int slot=w.slot;
            bool attend=day%2==0;
            Assert.True(w.Book(slot,attend ? e.session : w.Period==0 ? 1 : 0));
            Assert.False(w.Book(slot,e.session));
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            Assert.True(w.Upgrade());
            Assert.AreEqual(attend ? slot+1 : -slot-1,w.locals.Last(e.area));
            Assert.AreNotSame(e,w.LocalNow);
        }
        w.slot=23;
        Assert.AreEqual(-18,w.locals.bea);
        Assert.AreEqual(20,w.locals.sol);
        Assert.AreEqual(-10,w.locals.len);
        w.returnSlot=24;
        Assert.Null(w.LocalNow);
        w.locals.version=2;
        Assert.False(w.Upgrade());
    }

    [Test]
    public void EveryVenueHasADistrictAndBrowsingIsReadOnly()
    {
        var data=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var areas=new HashSet<District>();
        foreach(var p in pack.people) areas.Add(GlasswaterGuide.Locate(p.place));
        foreach(var story in data.events) areas.Add(GlasswaterGuide.Locate(story.location));
        foreach(var e in data.lifeEvents) areas.Add(GlasswaterGuide.Locate(e.place));
        Assert.AreEqual(7,areas.Count);
        var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(w.Shortlist(System.Array.Find(data.nations,n=>n.code=="MAS")));
        Assert.True(w.Sign(data.nations,"MAS",w.offers[0]));
        for(int slot=0;slot<21;slot++)
        {
            w.slot=slot;
            var before=JsonUtility.ToJson(w);
            var guide=new GlasswaterGuide(w,data,pack);
            Assert.AreEqual(before,JsonUtility.ToJson(w));
            if(w.Matchday)
            {
                Assert.AreEqual(District.Stadium,guide.focus);
                Assert.Null(guide.outing);
                Assert.IsEmpty(guide.visits);
                Assert.Null(guide.club);
            }
            if(w.Period==2)
                Assert.AreEqual(new CityEvening(pack,w.city,w).person?.id,guide.evening.person?.id);
            foreach(var e in guide.visits) Assert.True(w.Eligible(e));
        }
    }

    [Test]
    public void CityMapCannotRerollDeclinedMeetingsOrOfferTrainingDuringAFixture()
    {
        var data=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var w=new AcademyWeek {slot=17,played=1,lastScored=1,ratings=new int[24]};
        var guide=new GlasswaterGuide(w,data,pack);
        Assert.NotNull(guide.evening.person);
        Assert.AreEqual(GlasswaterGuide.Locate(guide.evening.person.place),guide.focus);
        Assert.IsEmpty(guide.visits);
        Assert.True(guide.evening.Decline());
        var again=new GlasswaterGuide(w,data,pack);
        Assert.Null(again.evening.person);
        Assert.IsEmpty(again.visits);
        Assert.AreEqual(17,w.slot);
        w.slot=16;
        Assert.False(w.Book(16,1));
        Assert.AreEqual(District.Stadium,new GlasswaterGuide(w,data,pack).focus);
    }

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

    [Test]
    public void GoalCreatesOneOfferAndDeclineKeepsEveningFree()
    {
        var w=new AcademyWeek {slot=17,played=1,lastScored=1,lastResult=1};
        var offer=new CityEvening(pack,w.city,w);
        Assert.AreEqual("mei",offer.person.id);
        Assert.False(w.Attend(pack,17,"amara",0,Cooperate));
        Assert.False(w.Attend(pack,17,"mei",0,Date));
        Assert.True(offer.Decline());
        Assert.False(offer.Decline());
        Assert.False(w.Attend(pack,17,"mei",0,Cooperate));
        Assert.AreEqual(17,w.slot);
        Assert.AreEqual(150,w.credits);
        w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        Assert.IsNull(new CityEvening(pack,w.city,w).person);
        Assert.True(w.Book(17,0));
    }

    [Test]
    public void TeenFriendCanDateLaterButCannotBypassCalendar()
    {
        pack.people=System.Array.FindAll(pack.people,x=>x.id=="mei");
        var w=new AcademyWeek {slot=17,played=1,lastScored=1};
        void Attend(int day,Connection action)
        {
            w.slot=day*3+2;
            int revision=w.city.revision;
            Assert.True(w.Attend(pack,w.slot,"mei",revision,action),day.ToString());
            Assert.False(w.Attend(pack,day*3+2,"mei",revision,action));
            w=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
        }
        Attend(5,Cooperate);
        w.slot=6*3+2;
        Assert.IsNull(new CityEvening(pack,w.city,w).person);
        Attend(13,Friends);
        Attend(20,Cooperate);
        Attend(34,Friends);
        w.slot=90*3+2;
        Assert.False(w.Attend(pack,w.slot,"mei",w.city.revision,Date));
        Assert.True(w.city.Single);
        w.slot=202*3+2;
        Assert.False(w.Attend(pack,w.slot,"mei",w.city.revision,Date));
        Attend(202,Cooperate);
        Attend(223,Date);
        Assert.False(w.city.Single);
        Attend(230,Cooperate);
        w.slot=237*3+2;
        Assert.False(w.Attend(pack,w.slot,"mei",w.city.revision,Couple));
        Attend(251,Couple);
        Attend(265,Meet);
        w.slot=286*3+2;
        Assert.False(w.Attend(pack,w.slot,"mei",w.city.revision,Marry));
        Attend(307,Marry);
        Assert.True(w.city.Find("mei").Married);
        Attend(335,Meet);
        Assert.True(w.city.Find("mei").Married);
    }

    [Test]
    public void AllResidentsCanAppearWithoutSelectingAPerson()
    {
        var seen=new HashSet<string>();
        for(int week=0;week<80;week++)
        for(int day=0;day<7;day++)
        {
            var w=new AcademyWeek {slot=week*21+day*3+2,played=week+1,chemistry=2,trained=true,
                cupNight=week%4==0 ? week*7+3 : 0,lastTrip=week%2==0,lastResult=week%3-1,lastScored=week%5==1 ? 1 : 0,
                repeated=1<<2,recovered=true,attention=1};
            w.national=new NationalCareer {country="MAS",caps=1};
            var e=new CityEvening(pack,w.city,w);
            if(e.person==null) continue;
            Assert.AreEqual(e.person.id,new CityEvening(pack,w.city,w).person.id);
            Assert.IsFalse(e.Allows(Date));
            Assert.IsNotEmpty(e.person.reunion);
            Assert.IsNotEmpty(e.person.tradition);
            seen.Add(e.person.id);
        }
        foreach(var p in pack.people) Assert.True(seen.Contains(p.id),p.id);
    }

    [Test]
    public void DecliningADatePreservesFriendshipAndDoesNotRepeatTheQuestion()
    {
        foreach(var p in pack.people)
        {
            if(!p.romance) continue;
            Assert.IsNotEmpty(p.invitation);
            Assert.IsNotEmpty(p.dilemma);
            Assert.IsNotEmpty(p.memory);
            var one=new CityPack {people=new[]{p},rules=pack.rules};
            var session=new CitySession {previewDay=35+p.freeDay};
            foreach(var choice in new[]{Cooperate,Friends,Meet,Friends})
                Assert.True(session.Commit(p,25,session.revision,choice));
            var catchup=new CityEvening(one,session);
            Assert.AreEqual(CityBeat.Reunion,catchup.beat);
            Assert.True(catchup.Answer(p.id,session.revision,Cooperate));
            session.previewDay+=20;
            var invitation=new CityEvening(one,session);
            Assert.AreEqual(CityBeat.Invite,invitation.beat);
            Assert.True(invitation.Answer(p.id,session.revision,Friends));
            Assert.True(session.Single);
            session.previewDay+=34;
            Assert.IsNull(new CityEvening(one,session).person);
            session.previewDay+=77;
            var later=new CityEvening(one,session);
            Assert.AreEqual(CityBeat.Reunion,later.beat);
            Assert.False(later.Allows(Date));
            Assert.AreEqual("Friend",session.Find(p.id).Relationship(pack.rules));
        }
    }
}
