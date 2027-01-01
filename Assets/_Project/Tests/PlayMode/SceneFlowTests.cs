using Touchline.Domain;
using Touchline.Presentation;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class SceneFlowTests
{
    [Test]
    public void CareerNumbersKeepActorIdsAndOpponentsStable()
    {
        Assert.AreEqual(7,JsonUtility.FromJson<MatchStyle>("{}").Number);
        for(int n=1;n<=99;n++)
        {
            var style=new MatchStyle { shirtNumber=n };
            Assert.AreEqual(n,style.ShirtFor(7));
            var ours=Enumerable.Range(1,11).Concat(Enumerable.Range(23,5));
            Assert.AreEqual(16,ours.Select(style.ShirtFor).Distinct().Count());
            foreach(int opponent in Enumerable.Range(12,11).Concat(Enumerable.Range(28,5)))
                Assert.AreEqual(FullMatch.ShirtNumber(opponent),style.ShirtFor(opponent));
        }
    }

    static IEnumerator WaitForScene(string name)
    {
        float deadline = Time.realtimeSinceStartup + 15;
        while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < deadline)
            yield return null;
        Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(name));
        yield return null;
    }

#if UNITY_EDITOR
    const string ActiveSlot="Touchline.Academy.ActiveSlot";
    int priorSlot;
    [SetUp]
    public void UsePrimaryCareer()
    {
        priorSlot=PlayerPrefs.GetInt(ActiveSlot,-1);
        PlayerPrefs.DeleteKey(ActiveSlot);
    }

    [TearDown]
    public void RestoreCareerSelection()
    {
        if(priorSlot<0) PlayerPrefs.DeleteKey(ActiveSlot);
        else PlayerPrefs.SetInt(ActiveSlot,priorSlot);
        PlayerPrefs.Save();
    }

    [System.Serializable]
    class MemorySave
    {
        public AcademyWeek week;
        public string recordedPlay,playLabel,fixture,lookV1,parentLookV1,recordedLookV1,parentFilmLookV1;
        public int recordedAge,parentFilmAge;
        public int playVersion,playGame;
    }

    [UnityTest]
    public IEnumerator ThreeIndependentCareersAndLastPlayed()
    {
        const string key="Touchline.Academy.Offers.v1";
        string[] keys={key,key+".slot2",key+".slot3"};
        var prior=keys.Select(k=>PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k) : null).ToArray();
        try
        {
            foreach(var k in keys) PlayerPrefs.DeleteKey(k);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                Assert.True(button.enabledInHierarchy,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            var stored=new string[3];
            for(int i=0;i<3;i++)
            {
                Tap("SaveSlots"); Tap("CareerSlot"+(i+1));
                Assert.IsNull(root.Q<Button>("StartAsia"));
                var number=root.Q<TextField>("ShirtNumber");
                Assert.AreEqual("7",number.value);
                if(i==1)
                {
                    number.value="99";
                    Tap("PreferredFoot"); Tap("CancelIdentity");
                    Assert.False(PlayerPrefs.HasKey(keys[i]));
                    Tap("Identity");
                    number=root.Q<TextField>("ShirtNumber");
                    Assert.AreEqual("7",number.value);
                    foreach(string bad in new[]{"","0","aa","-1"})
                    {
                        number.value=bad;
                        Assert.False(root.Q<Button>("SaveIdentity").enabledSelf);
                    }
                    number.value="29";
                    root.Q<TextField>("DisplayName").value="  João Lim  ";
                    root.Q<TextField>("ShirtName").value="<Lim>";
                    Tap("PreferredFoot"); Tap("Ambition"); Tap("KitTrim"); Tap("Physique"); Tap("Everyday");
                    Tap("SaveIdentity");
                }
                else
                {
                    if(i==2)
                    {
                        root.Q<TextField>("DisplayName").value="Ari";
                        number.value="10";
                        Tap("EditFace"); Tap("KaiLook"); Tap("SaveLook");
                        Assert.False(PlayerPrefs.HasKey(keys[i]));
                        Assert.AreEqual("10",number.value);
                        Assert.AreEqual("Ari",root.Q<TextField>("DisplayName").value);
                    }
                    Tap("SaveIdentity");
                    if(i==2) Assert.AreEqual(FootballerLook.Kai,JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(keys[i])).Look);
                }
                Tap("StartAsia"); Tap("StartMAS"); Tap("Offer"+i); Tap("SignClub");
                Tap("ExitAcademy");
                stored[i]=PlayerPrefs.GetString(keys[i]);
                Assert.True(JsonUtility.FromJson<MemorySave>(stored[i]).week.Signed);
                Assert.AreEqual(i+1,PlayerPrefs.GetInt(ActiveSlot));
            }
            Tap("SaveSlots"); Tap("CareerSlot2"); Tap("PlayerTab"); Tap("Identity");
            Assert.AreEqual("29",root.Q<TextField>("ShirtNumber").value);
            Assert.AreEqual("João Lim",root.Q<TextField>("DisplayName").value);
            Assert.AreEqual("LIM",root.Q<TextField>("ShirtName").value);
            Assert.False(root.Q<Button>("PreferredFoot").enabledSelf);
            Assert.AreEqual("Lean",root.Q<Button>("Physique").text);
            Assert.AreEqual("Coral tee",root.Q<Button>("Everyday").text);
            Assert.AreEqual("Pearl trim",root.Q<Button>("KitTrim").text);
            Assert.AreEqual("Captain my club",root.Q<Button>("Ambition").text);
            for(int i=0;i<3;i++)
                Assert.AreEqual(i==1 ? "R" : "L",JsonUtility.FromJson<MemorySave>(stored[i]).week.PreferredFoot);
            Tap("CancelIdentity"); Tap("ExitAcademy");
            Assert.AreEqual(2,PlayerPrefs.GetInt(ActiveSlot));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            Tap("Academy"); Tap("CityMap");
            string first=root.Q<Button>("VisitSelected").text;
            Tap("NextPlace"); Assert.AreNotEqual(first,root.Q<Button>("VisitSelected").text);
            Tap("PreviousPlace"); Assert.AreEqual(first,root.Q<Button>("VisitSelected").text);
            Tap("VisitSelected"); Assert.NotNull(root.Q("Interior"));
            Tap("Today"); Tap("NextPeriod"); Tap("Book"); Tap("ExitAcademy");
            Assert.AreEqual(stored[0],PlayerPrefs.GetString(keys[0]));
            Assert.AreEqual(stored[2],PlayerPrefs.GetString(keys[2]));
            Assert.AreEqual(1,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(keys[1])).week.slot);
            PlayerPrefs.SetString(keys[2],"{}");
            Tap("SaveSlots");
            Assert.False(root.Q<Button>("CareerSlot3").enabledSelf);
            Assert.AreEqual("{}",PlayerPrefs.GetString(keys[2]));
        }
        finally
        {
            for(int i=0;i<3;i++)
                if(prior[i]==null) PlayerPrefs.DeleteKey(keys[i]); else PlayerPrefs.SetString(keys[i],prior[i]);
        }
    }

    [UnityTest]
    public IEnumerator InboxPreviewsDoNotSpendTimeAndPledgesPersist()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=Enumerable.Repeat(60,24).ToArray()};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                Assert.True(button.enabledInHierarchy,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            Tap("Academy");
            string before=PlayerPrefs.GetString(key);
            Tap("OpenPhone"); Tap("QuickMoment");
            Assert.NotNull(root.Q<Button>("Pledge0"));
            Tap("WeekBack");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("OpenPhone"); Tap("PhoneAlert");
            Assert.NotNull(root.Q<Button>("PhoneMoment"));
            Tap("PhoneMoment"); Tap("Pledge0");
            Tap("ExitAcademy"); Tap("Academy"); Tap("OpenPhone"); Tap("PhoneMessages");
            Assert.Null(root.Q<Button>("PhoneMoment"));
            var saved=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.True(saved.HasPledge);
            Assert.AreEqual(week.slot,saved.slot);
            Tap("PhoneClose"); Tap("ExitAcademy");
            week.slot=2;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            Tap("Academy"); Tap("OpenPhone"); Tap("PhoneMessages");
            Assert.Null(root.Q<Button>("PhoneMoment"),"Ordinary turning points stay off the evening schedule");
            Tap("PhoneClose"); Tap("ExitAcademy");
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [Test]
    public void AllNamedSpeakersHaveAnimatedPortraits()
    {
        var cast=JsonUtility.FromJson<CityPack>(Resources.Load<TextAsset>("Glasswater/AfterHours").text);
        Assert.IsNotEmpty(cast.people);
        var relatives=new[]{"Infant","Little","Junior","Teen","Grown"}.SelectMany(x=>new[]{x,x+"Sibling"});
        foreach(var id in cast.people.Select(x=>x.id).Concat(relatives)
            .Concat(new[]{"bea","sol","kit","len","nell","jo","val","reporter"}))
        {
            var model=Resources.Load<GameObject>("Match/Story_"+id);
            Assert.NotNull(model,id);
            var rig=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            foreach(var joint in new[]{"GW_Head","GW_Spine","GW_ArmR"})
                Assert.True(rig.bones.Any(b=>b.name==joint),id+" "+joint);
            var mesh=rig.sharedMesh;
            foreach(var channel in new[]{"BlinkL","BlinkR","Raise","Knit","Open","Smile","Frown"})
                Assert.True(Enumerable.Range(0,mesh.blendShapeCount).Any(i=>
                    mesh.GetBlendShapeName(i).Split('.').Last()==channel),id+" "+channel);
        }
    }

    [TestCase("Street07")]
    [TestCase("Varsity07")]
    [TestCase("Drill07")]
    [TestCase("Sleeves07")]
    public void OutfitRetainsWingerRigAndFace(string garment)
    {
        SkinnedMeshRenderer Load(string id) =>
            Resources.Load<GameObject>("Match/"+id).GetComponentInChildren<SkinnedMeshRenderer>(true);
        var reference=Load("Glasswater07");
        var outfit=Load(garment);
        CollectionAssert.AreEquivalent(reference.bones.Select(b=>b.name),outfit.bones.Select(b=>b.name));
        var mesh=outfit.sharedMesh;
        Assert.AreNotEqual(reference.sharedMesh.vertexCount,mesh.vertexCount);
        for(int i=0;i<reference.sharedMesh.blendShapeCount;i++)
        {
            string channel=reference.sharedMesh.GetBlendShapeName(i).Split('.').Last();
            Assert.True(Enumerable.Range(0,mesh.blendShapeCount).Any(j=>
                mesh.GetBlendShapeName(j).Split('.').Last()==channel),channel);
        }
    }

    [UnityTest]
    public IEnumerator AppearanceIsLocalAndCosmetic()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=Enumerable.Repeat(60,24).ToArray()};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            week.levelsEarned=1; week.statPoints=1; week.ratings[10]=80;
            // The hub enables these on load. Compare two fixtures with identical club registrations.
            week.EnableWorld(pack.worldPlayers);
            week.EnableMarket(pack.market);
            week.EnableRotation(pack.rotation);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week,lookV1="000000000",parentLookV1="112211334",recordedLookV1="210112220",recordedAge=17}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                Assert.True(button.enabledInHierarchy,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            Tap("Academy");
            string before=PlayerPrefs.GetString(key);
            Tap("PlayerTab");
            var global=Touchline.Presentation.FootballerLook.ForPlayer(7);
            Tap("Appearance"); Tap("VeteranLook"); Tap("LookPart5"); Tap("PreviewAge"); Tap("CancelLook");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("Wardrobe"); Tap("Varsity");
            Assert.False(root.Q<Button>("SaveWardrobe").enabledSelf);
            Tap("CancelWardrobe");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("Identity"); Tap("Physique"); Tap("Everyday"); Tap("KitTrim"); Tap("SaveIdentity");
            Tap("Wardrobe"); Tap("Sage"); Tap("WearTraining"); Tap("PracticeKit");
            Tap("WearMatch"); Tap("LongKit"); Tap("SaveWardrobe");
            Tap("Appearance"); Tap("FamilyLook"); Tap("LookPart5"); Tap("UndoLook"); Tap("SaveLook");
            Tap("ExitAcademy"); Tap("Academy"); Tap("PlayerTab"); Tap("Wardrobe");
            Assert.True(root.Q<Button>("Sage").ClassListContains("worn"));
            Tap("WearTraining"); Assert.True(root.Q<Button>("PracticeKit").ClassListContains("worn"));
            Tap("WearMatch"); Assert.True(root.Q<Button>("LongKit").ClassListContains("worn"));
            Tap("CancelWardrobe"); Tap("Appearance");
            StringAssert.Contains("Brown",root.Q<Button>("LookPart7").text);
            var result=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual("112000034",result.lookV1);
            Assert.AreEqual("112211334",result.parentLookV1);
            Assert.AreEqual("210112220",result.recordedLookV1);
            Assert.AreEqual(17,result.recordedAge);
            Assert.AreEqual(global,Touchline.Presentation.FootballerLook.ForPlayer(7));
            Assert.AreEqual(week.slot,result.week.slot);
            CollectionAssert.AreEqual(week.ratings,result.week.ratings);
            string Play(AcademyWeek season)
            {
                season.slot=16;
                var match=season.Kickoff(true,pack.nations);
                for(int i=0;i<400000 && !match.finished;i++)
                {
                    if(match.interval) match.NextHalf();
                    if(match.pending) match.Timeout();
                    match.Step();
                }
                Assert.True(match.finished);
                return JsonUtility.ToJson(match);
            }
            Assert.AreEqual(Play(JsonUtility.FromJson<MemorySave>(before).week),Play(result.week));
            Tap("CancelLook"); Tap("ExitAcademy");
            week.credits=pack.lifestyle.prices[(int)LifestyleItem.Jacket];
            Assert.True(week.Shop(week.slot,week.lifeRevision,pack.lifestyle,LifestyleItem.Jacket));
            Assert.True(week.lifestyle.Wears(LifestyleItem.Jacket));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            Tap("Academy"); Tap("PlayerTab"); Tap("Wardrobe");
            Assert.True(root.Q<Button>("Varsity").ClassListContains("worn"));
            Tap("Coral"); Tap("SaveWardrobe");
            var changed=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.False(changed.lifestyle.Wears(LifestyleItem.Jacket));
            Assert.True(changed.lifestyle.Owns(LifestyleItem.Jacket));
            Assert.AreEqual(week.credits,changed.credits);
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator PlayerUpgradesOnlyAfterConfirmation()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=Enumerable.Repeat(60,24).ToArray()};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            week.levelsEarned=1; week.statPoints=1; week.ratings[10]=80;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                Assert.True(button.enabledInHierarchy,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            Tap("Academy");
            string before=PlayerPrefs.GetString(key);
            Tap("PlayerTab");
            StringAssert.Contains("Upgrade",root.Q<Button>("Growth").text);
            Tap("PlayerRecord"); Tap("ProfileBack");
            Tap("PlayerLife"); Assert.NotNull(root.Q("Family")); Tap("ProfileBack");
            Tap("Growth");
            Assert.False(root.Q<Button>("Stat10").enabledSelf);
            Tap("Group0"); Tap("Stat4"); Tap("CancelStat");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("Stat4"); Tap("ConfirmStat");
            Assert.False(root.Q<Button>("Stat4").enabledSelf);
            Tap("GrowthBack"); Tap("ExitAcademy"); Tap("Academy"); Tap("PlayerTab");
            StringAssert.Contains("View attributes",root.Q<Button>("Growth").text);
            var saved=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreEqual(61,saved.ratings[4]);
            Assert.AreEqual(0,saved.statPoints);
            Assert.AreEqual(week.slot,saved.slot);
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator PlanDayPreviewsWithoutWritingAndStopsAtKickoff()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(w.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(w.Sign(pack.nations,"MAS",w.offers[0]));
            w.slot=15;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new AcademySave {week=w}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            Tap("Academy");
            var before=PlayerPrefs.GetString(key);
            Tap("ShowWeek");
            Assert.AreEqual("Today",root.Q("WeekDetails").Q<Label>("FixtureCountdown").text);
            Tap("ShowWeek");
            Assert.AreEqual("Today",root.Q("TodayPlans").Q<Label>("FixtureCountdown").text);
            Assert.AreEqual("SAT  14:00",root.Q<Label>("NextKickoff").text);
            Assert.AreEqual(w.Team(w.Opponent),root.Q<Label>("FixtureRival").text);
            StringAssert.Contains(w.Away ? "Away" : "Home",root.Q<Label>("FixtureCompetition").text);
            Tap("PlanDay");
            StringAssert.Contains("14:00",root.Q<Button>("RunDay").text);
            StringAssert.Contains("Fatigue 0",root.Q<Label>("SessionDelta0").text);
            Tap("WeekBack");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("PlanDay"); Tap("RunDay");
            Assert.True(w.Book(15,w.Duty));
            var after=JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreEqual(16,after.slot);
            Assert.AreEqual("MATCHDAY",root.Q<Label>("FixtureCountdown").text);
            Assert.True(after.Matchday);
            Assert.AreEqual(w.energy,after.energy);
            Assert.AreEqual(w.fatigue,after.fatigue);
            Assert.IsNull(root.Q("PlanDay"));
            Assert.NotNull(root.Q("TodayOpen"));
            Tap("ExitAcademy");
            w.slot=3;
            w.homeLife=new FamilyLife {version=1,person="bea",beat=PersonalBeat.Friend,due=5,terms=pack.familyLife};
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new AcademySave {week=w}));
            Tap("Academy");
            before=PlayerPrefs.GetString(key);
            Tap("PlanDay"); Tap("RoutineFilter"); Tap("RoutineFilter"); Tap("WeekBack");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Tap("PlanDay"); Tap("RunDay");
            after=JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreEqual(5,after.slot,"Stop before a promised evening");
            Assert.True(after.homeLife.Pending);
            Assert.NotNull(root.Q("TodayPersonal"));
            Assert.True(w.Book(3,w.Duty));
            Assert.True(w.Book(4,w.CoachDrill(w.Team(0),w.Year)));
            Assert.AreEqual(w.energy,after.energy);
            Assert.AreEqual(w.fatigue,after.fatigue);
            CollectionAssert.AreEqual(w.practice,after.practice);
            Tap("ExitAcademy");
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator AdvanceMondayFromTodayWithoutSkippingPlans()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            void Tap(string id)
            {
                var button=root.Q<Button>(id);
                Assert.NotNull(button,id);
                Assert.True(button.enabledInHierarchy,id);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=button; button.SendEvent(e);
            }
            Tap("Academy");
            string before=PlayerPrefs.GetString(key);
            Tap("ShowWeek");
            Assert.AreEqual(DisplayStyle.Flex,root.Q("WeekDetails").style.display.value);
            Assert.AreEqual(DisplayStyle.None,root.Q("AdvanceBar").style.display.value);
            Tap("ShowWeek"); Tap("NextPeriod"); Tap("Rethink");
            Tap("ClubTab"); Assert.IsNull(root.Q("NextPeriod"));
            Tap("Today");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            Assert.AreEqual("08:00",root.Q<Label>("CareerClock").text);
            Assert.IsNull(root.Q("TimeChange"));
            Assert.AreEqual(7,root.Q("DayProgress").childCount);
            Tap("PlanDay");
            StringAssert.Contains("Fatigue 0",root.Q<Label>("SessionDelta0").text);
            Assert.NotNull(root.Q("SleepDelta"));
            Tap("WeekBack");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
            int expected=0;
            foreach(var next in new[]{"Afternoon","Evening","Tuesday morning"})
            {
                yield return null; yield return null;
                var action=root.Q<Button>("NextPeriod");
                StringAssert.Contains(next,action.text);
                Assert.Greater(action.worldBound.height,40);
                Assert.LessOrEqual(action.worldBound.yMax,root.worldBound.yMax);
                if(next=="Evening") { Tap("OtherPlans"); Tap("Plan2"); }
                else Tap("NextPeriod");
                StringAssert.Contains(next,root.Q<Button>("Book").text);
                Tap("Book");
                Assert.AreEqual(++expected,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.slot);
                Assert.AreEqual(new[]{"14:00","20:00","08:00"}[expected-1],root.Q<Label>("CareerClock").text);
                Assert.NotNull(root.Q("TimeChange"));
                Assert.AreEqual(expected,root.Q("DayProgress").Query(className:"elapsed").ToList().Count);
                Assert.AreEqual(1,root.Q("DayProgress").Query(className:"current").ToList().Count);
            }
            Tap("ExitAcademy"); Tap("Academy");
            StringAssert.Contains("Tuesday",root.Q<Label>("DayTitle").text);
            Assert.IsNull(root.Q("TimeChange"));
            Assert.NotNull(root.Q("NextKickoff"));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator TestimonialLeavesAndResumesThroughTheSameCareerSlot()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        void Tap(string id)
        {
            var button=Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<Button>(id);
            Assert.NotNull(button,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=button; button.SendEvent(e);
        }
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var w=new AcademyWeek {offerSeed=872101,ratings=Enumerable.Repeat(65,24).ToArray()};
            w.Shortlist(pack.nations.First(n=>n.code=="MAS"));
            Assert.True(w.Sign(pack.nations,"MAS",w.offers[0]));
            w.seasonsDone=17; w.pastGames=w.played=w.SeasonGames*17; w.slot=w.played*21+18;
            w.childYear=w.Year-10;
            Assert.True(w.BeginHandover(w.slot,pack.familyLife));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=w}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Tap("Academy"); Tap("PlayFarewell");
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            var saved=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.True(saved.week.testimonialLiveV1);
            var game=JsonUtility.FromJson<FullMatch>(saved.fixture);
            Assert.True(game.testimonialV1);
            Assert.GreaterOrEqual(game.Minute,87);
            Tap("ResumeFarewell");
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            var resumed=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(game.seed,JsonUtility.FromJson<FullMatch>(resumed.fixture).seed);
            Assert.AreEqual(w.childYear,resumed.week.childYear);
            Assert.AreEqual(w.played,resumed.week.played);
            Tap("ExitAcademy");
        }
        finally
        {
            AcademySave.Return=AcademySave.Launch=false;
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator RehearseLeagueDecisionWithoutChangingCareer() => RehearseLeagueContact(false);

    [UnityTest]
    public IEnumerator RehearseAerialDecisionWithoutChangingCareer() => RehearseLeagueContact(true);

    IEnumerator RehearseLeagueContact(bool aerial)
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        VisualElement Root() => Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var b=Root().Q<Button>(id);
            Assert.NotNull(b,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=b; b.SendEvent(e);
        }
        void Touch(float drag)
        {
            var pad=Root().Q("Carry");
            Assert.NotNull(pad);
            var input=new Event {type=EventType.MouseDown,button=0,mousePosition=pad.worldBound.center};
            using(var down=PointerDownEvent.GetPooled(input)) { down.target=pad; pad.SendEvent(down); }
            input.mousePosition+=Vector2.down*drag;
            input.type=EventType.MouseUp;
            using var up=PointerUpEvent.GetPooled(input);
            up.target=pad; pad.SendEvent(up);
        }
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            week.journal.AddRange(new[]{"court0","court1"});
            week.slot=1;
            Assert.True(week.Visit(1,pack.events.First(e=>e.id=="court2")));
            week.slot=16;
            var game=week.Kickoff(false);
            if(aerial)
            {
                // Start the career replay fixture at a byline possession. No. 9 is beyond
                // the line and No. 7 is available at the far post. Let the AI select the
                // cross and resolve the entire flight before recording the decision.
                game.restart=Restart.None; game.hold=0; game.team=0; game.owner=10;
                game.tick=game.periodTick=game.age=179;
                game.x=game.squad[10].x=-22000;
                game.y=game.squad[10].y=43000;
                game.squad[8].y=49000;
                game.squad[FullMatch.User].x=5500;
                game.squad[FullMatch.User].y=41500;
                for(int j=11;j<22;j++) game.squad[j].y=47000;
                game.Step();
                Assert.AreEqual(MatchAction.Loft,game.lastMove);
                Assert.AreEqual(FullMatch.User,game.receiver);
            }
            for(int i=0;i<400000 && !game.finished;i++)
            {
                if(game.interval) game.NextHalf();
                if(game.pending)
                {
                    if(!game.defending && game.owner==FullMatch.User && game.restart==Restart.None &&
                        game.inAir==aerial) break;
                    game.Timeout();
                }
                game.Step();
                if(aerial && i>=150) Assert.Fail("The cross did not produce a decision");
            }
            Assert.True(game.pending);
            Assert.AreEqual(aerial,game.inAir);
            if(aerial) Assert.Greater(game.height,950);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week,lookV1="112211334",fixture=JsonUtility.ToJson(game)}));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Tap("Academy"); Tap("CareerContinue");
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            var saved=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(game.tick,JsonUtility.FromJson<FullMatch>(saved.recordedPlay).tick);
            Assert.AreEqual("112211334",saved.recordedLookV1);
            Assert.AreEqual(week.Age,saved.recordedAge);
            Tap("ClubTab"); Tap("Journal"); Tap("MatchMemories");
            Assert.Null(Root().Q("StoryReplay"));
            Tap("ExitAcademy");
            game.finished=true;
            Assert.True(saved.week.Complete(game));
            saved.fixture="";
            PlayerPrefs.SetString(key,JsonUtility.ToJson(saved));
            Tap("Academy"); Tap("ClubTab"); Tap("Journal"); Tap("MatchMemories");
            string before=PlayerPrefs.GetString(key);
            Tap("StoryReplay");
            yield return WaitForScene("InteractiveMoment3D");
            var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            yield return null;
            if(aerial)
            {
                Assert.NotNull(Root().Q("Head"));
                Tap("Cushion");
            }
            else Touch(0);
            for(int i=0;i<480;i++) host.MatchTick();
            Tap("ReplayMemory"); Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Assert.AreEqual(before,PlayerPrefs.GetString(key));

            Tap("ExitAcademy");
            while(saved.week.Season<3)
            {
                saved.week.slot=saved.week.played*21+16;
                var match=saved.week.Kickoff(true);
                match.finished=true; match.goals[0]=2;
                Assert.True(saved.week.Complete(match));
            }
            saved.week.slot++;
            Assert.True(saved.week.BeginHandover(saved.week.slot));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(saved));
            foreach(string id in new[]{"Academy","AllSummers","Intake","StartAsia","StartMAS","Offer0","SignClub","IntakeTrial"})
                Tap(id);
            Assert.True(Root().Query<Label>().ToList().Any(l=>l.text.Contains(saved.week.callbacks[0].title)));
            string child=PlayerPrefs.GetString(key);
            Tap("ParentReplay");
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Assert.AreEqual(child,PlayerPrefs.GetString(key));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator PlayIntakeWithTouchAndResumeMovement()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        VisualElement Root() => Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var b=Root().Q<Button>(id);
            Assert.NotNull(b,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=b; b.SendEvent(e);
        }
        void Touch(float drag)
        {
            var pad=Root().Q("Carry");
            Assert.NotNull(pad);
            var input=new Event {type=EventType.MouseDown,button=0,mousePosition=pad.worldBound.center};
            using(var down=PointerDownEvent.GetPooled(input)) { down.target=pad; pad.SendEvent(down); }
            input.mousePosition+=Vector2.down*drag;
            input.type=EventType.MouseUp;
            using var up=PointerUpEvent.GetPooled(input);
            up.target=pad; pad.SendEvent(up);
        }
        try
        {
            PlayerPrefs.DeleteKey(key);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            foreach(var id in new[]{"Academy","SaveIdentity","Wardrobe","WearMatch","LongKit","SaveWardrobe",
                "StartAsia","StartMAS","Offer0","SignClub","IntakeTrial","StartIntake"}) Tap(id);
            yield return WaitForScene("InteractiveMoment3D");
            var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            for(int n=0;n<35;n++) host.MatchTick();
            yield return null;
            Assert.NotNull(GameObject.Find("Sleeves07(Clone)"),"The academy trial uses the matchday outfit");
            Touch(0);
            for(int n=0;n<60;n++) host.MatchTick();
            Tap("NextEpisode");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Tap("ResumeIntake");
            yield return WaitForScene("InteractiveMoment3D");
            host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            yield return null;
            Touch(45);
            for(int n=0;n<60;n++) host.MatchTick();
            Tap("NextEpisode"); Tap("Recover");
            for(int n=0;n<60;n++) host.MatchTick();
            Tap("NextEpisode");
            yield return WaitForScene("MainMenu");
            Assert.True(Root().Query<Label>().ToList().Any(l=>l.text.Contains("Squad trial earned") && l.text.Contains("3 of 3")));
            Assert.Null(Root().Q("ResumeIntake"));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator BookedTrainingResumesAndReturnsToTheAcademy()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        VisualElement Root() => Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var b=Root().Q<Button>(id);
            Assert.IsNotNull(b,id);
            Assert.True(b.enabledSelf,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=b; b.SendEvent(e);
        }
        try
        {
            PlayerPrefs.DeleteKey(key);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            foreach(var id in new[]{"Academy","SaveIdentity","StartAsia","StartMAS","Offer0","SignClub","Session1","Book","Session9","LiveTraining"})
                Tap(id);
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Tap("ContinueTrial");
            yield return WaitForScene("InteractiveMoment3D");
            var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            for(int attempt=0;attempt<3;attempt++)
            {
                yield return null;
                Assert.NotNull(GameObject.Find("Drill07(Clone)"),"The resumed drill uses the training pullover");
                var pad=Root().Q<Button>("Shield");
                Assert.IsNotNull(pad);
                var input=new Event {type=EventType.MouseDown,button=0,mousePosition=pad.worldBound.center};
                using(var down=PointerDownEvent.GetPooled(input)) { down.target=pad; pad.SendEvent(down); }
                for(int tick=0;tick<16;tick++) host.MatchTick();
                input.type=EventType.MouseUp;
                using(var up=PointerUpEvent.GetPooled(input)) { up.target=pad; pad.SendEvent(up); }
                for(int tick=0;tick<4;tick++) host.MatchTick();
                Tap("NextAttempt");
            }
            yield return WaitForScene("MainMenu");
            Assert.IsNull(Root().Q("ContinueTrial"));
            Tap("Techniques");
            Assert.True(Root().Query<Label>().ToList().Any(l=>l.text.Contains("3/3") && l.text.Contains("Shield and pivot")));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }
    [Test]
    public void AttendanceGrowsAndLocalRivalriesSurviveTheReturnLeg()
    {
        var week=new AcademyWeek();
        var game=FullMatch.Start(872101);
        game.squad[0].team="Seraya Heights Wanderers";
        game.squad[11].team="Seraya Bridge United";
        var quiet=CrowdProfile.For(week,game);
        Assert.False(quiet.derby);
        week.goals=34;
        var famous=CrowdProfile.For(week,game);
        Assert.Greater(famous.attendance,quiet.attendance);
        Assert.Greater(famous.Volume,quiet.Volume);
        game.squad[11].team="Seraya Gate Sporting";
        var derby=CrowdProfile.For(week,game);
        Assert.True(derby.derby);
        Assert.AreEqual(derby.capacity,derby.attendance);
        Assert.Greater(derby.Volume,famous.Volume);
        Assert.True(LeaguePyramid.Derby(game.squad[11].team,game.squad[0].team));
        Assert.False(LeaguePyramid.Derby("Other Gate Sporting",game.squad[0].team));
        Assert.True(LeaguePyramid.Derby("Glasswater Assembly","Kilnbridge Works"));
        Assert.True(LeaguePyramid.Derby("Vesper Foundry","Orchard Row"));
        game.knockout=true;
        Assert.Zero(CrowdProfile.For(week,game).attendance);
        Assert.Zero(CrowdProfile.For(week,FullMatch.Start(71,Situation.Finish)).attendance);
        foreach(string name in new[]{"Terrace","Roar","Jeer"})
        {
            var clip=Resources.Load<AudioClip>("Audio/"+name);
            Assert.NotNull(clip,name);
            Assert.Greater(clip.length,2f,name);
        }
    }

    [TestCase(1)]
    [TestCase(2)]
    public void ReplayUsesTheRecordedFlightAndLeavesTheLiveScoreAlone(int half)
    {
        var g=FullMatch.Start(872101);
        g.period=half; g.owner=-1; g.shot=true; g.lastKicker=6;
        var film=new GoalReplay();
        for(int i=0;i<190;i++)
        {
            g.tick=g.flight=i;
            g.x=i*30; g.height=i*12; g.squad[11].x=-i*8; g.stridePhase[2]=3*i;
            film.BeforeStep(g);
        }
        g.tick=g.flight=190; g.x=5700; g.y=52111*g.Direction(0);
        g.celebrate=true; g.shot=false; g.goals[0]=1;
        string before=JsonUtility.ToJson(g);
        film.Confirm(g);
        var first=film.Frame();
        Assert.AreEqual(11,first.tick);
        Assert.AreEqual(330,first.x);
        Assert.AreEqual(-88,first.squad[11].x);
        Assert.AreEqual(33,first.stridePhase[2]);
        Assert.True(first.shot && !first.celebrate);
        film.Advance(1.56f);
        Assert.Greater(film.Frame().tick,11);
        Assert.Less(film.Frame().tick,190);
        film.Advance(1.1f);
        Assert.AreEqual(g.y,film.Frame().y);
        film.Advance(.28f);
        Assert.AreEqual(g.y,film.Frame().y);
        film.Advance(.1f);
        Assert.False(film.Playing);
        Assert.AreEqual(before,JsonUtility.ToJson(g));
    }

    [Test]
    public void ReplayStartsAtThePlantAndKeepsShortShotsReadable()
    {
        var g=FullMatch.Start(872101);
        g.owner=-1; g.shot=true; g.lastKicker=FullMatch.User; g.lastMove=MatchAction.Shoot;
        var film=new GoalReplay();
        for(int i=0;i<18;i++) { g.tick=g.flight=i; film.BeforeStep(g); }
        g.tick=g.flight=18; g.celebrate=true; g.shot=false;
        film.Confirm(g);
        Assert.AreEqual(24,film.LeadTicks,.01f);
        film.Advance(.3f);
        Assert.Zero(film.Frame().flight);
        film.Advance(.8f);
        Assert.Zero(film.LeadTicks);
        Assert.That(film.Frame().flight,Is.InRange(1,17));
        film.Advance(.8f);
        Assert.AreEqual(18,film.Frame().flight);
        film.Clear();
        Assert.False(film.Playing);
    }

    [Test]
    public void ReboundOrInterruptedShotCannotBeReplayed()
    {
        var g=FullMatch.Start(872101);
        var film=new GoalReplay();
        g.shot=true;
        for(int i=0;i<20;i++) { g.tick=i; film.BeforeStep(g); }
        g.loose=true; g.shot=false; g.tick++;
        film.BeforeStep(g);
        g.celebrate=true; g.tick++;
        film.Confirm(g);
        Assert.False(film.Playing);
        g.x=-3730; g.y=-52111; g.height=1200;
        Assert.True(EyeView.NearMiss(g,Setback.Wide));
        g.x=4500;
        Assert.False(EyeView.NearMiss(g,Setback.Wide));
        g.x=500; g.height=2450;
        Assert.True(EyeView.NearMiss(g,Setback.Over));
        Assert.False(EyeView.NearMiss(g,Setback.Save));
    }

    [Test]
    public void PitchSoundsLoadAndFollowTheEffectsSwitch()
    {
        foreach(string name in new[]{"BootPass","BootDrive","Glove","Challenge","FirstTouch","TouchInside","TouchOutside","Whistle","FinalWhistle","Pulse","Groan","Surge"})
        {
            var clip=Resources.Load<AudioClip>("Audio/"+name);
            Assert.NotNull(clip,name);
            Assert.Greater(clip.samples,4000,name);
            Assert.AreEqual(1,clip.channels);
        }
        const string key="Touchline.Sound.Effects";
        bool present=PlayerPrefs.HasKey(key);
        int old=PlayerPrefs.GetInt(key,1);
        var host=new GameObject("Match audio probe");
        try
        {
            var root=new VisualElement();
            var sound=new MatchAudio(host,root,false);
            PlayerPrefs.SetInt(key,0);
            sound.Play(PitchSound.Glove,.1f);
            Assert.AreEqual(1,host.GetComponents<AudioSource>().Length);
            PlayerPrefs.SetInt(key,1);
            sound.Play(PitchSound.Glove,.1f);
            Assert.AreEqual(2,host.GetComponents<AudioSource>().Length);
            sound.Detach(root);
        }
        finally
        {
            if(present) PlayerPrefs.SetInt(key,old); else PlayerPrefs.DeleteKey(key);
            Object.Destroy(host);
        }
    }

    [Test]
    public void MenuPressAndPitchContactAreSeparate()
    {
        var pad=new VisualElement { name="MatchPad" };
        var button=new Button {name="Academy"};
        var label=new Label();
        button.Add(label);
        Assert.AreEqual("Open",MatchAudio.ButtonSound(label));
        button.name="Settings";
        Assert.AreEqual("Tap",MatchAudio.ButtonSound(button));
        pad.Add(button);
        button.name="Pass";
        Assert.IsNull(MatchAudio.ButtonSound(label));
        button.name="Signal";
        Assert.AreEqual("Call",MatchAudio.ButtonSound(button));
    }

    [Test]
    public void DribbleTapIsAudibleOnceAndSilentOnResume()
    {
        var g=FullMatch.Start(872101,Situation.Escape);
        for(int i=11;i<22;i++) g.squad[i].y=30000;
        g.y=g.squad[FullMatch.User].y=0;
        var audio=new MatchSoundscape(g);
        Assert.True(g.Choose(MatchAction.Carry,0,650));
        for(int i=0;i<39 && !g.DribbleContact;i++) g.Step();
        Assert.True(g.DribbleContact);
        Assert.AreEqual(PitchSound.FirstTouch,audio.Observe(g,false));
        Assert.AreEqual(PitchSound.None,audio.Observe(g,false));
        Assert.AreEqual(PitchSound.None,new MatchSoundscape(g).Observe(g,false));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AudioSeparatesWideShotsFromSavesAndDoesNotReplay(bool away)
    {
        var g=FullMatch.Start(872101,awayFixture:away);
        g.team=0; g.owner=6; g.restart=Restart.None; g.y=22000;
        var sound=new MatchSoundscape(g);
        g.y=37000; g.x=0;
        sound.Observe(g,false);
        Assert.AreEqual(away ? CrowdCue.AwayAttack : CrowdCue.HomeAttack,sound.Stand);
        g.owner=-1; g.shot=true; g.lastKicker=6; g.duration=24;
        Assert.AreEqual(PitchSound.BootDrive,sound.Observe(g,false));
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
        g.owner=11; g.team=1; g.shot=false; g.restart=Restart.GoalKick;
        g.keeperOutcome=KeeperOutcome.Wide;
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
        Assert.AreEqual(away ? CrowdCue.Relief : CrowdCue.Groan,sound.Stand);
        var resumed=new MatchSoundscape(g);
        Assert.AreEqual(PitchSound.None,resumed.Observe(g,false));
        Assert.AreEqual(CrowdCue.Quiet,resumed.Stand);
        // New shot after the goal kick. A save belongs to the team defending this flight.
        g.restart=Restart.None; g.owner=-1; g.team=0; g.shot=true;
        g.keeperOutcome=KeeperOutcome.None; g.lastKicker=6;
        sound.Observe(g,false);
        g.owner=11; g.team=1; g.shot=false; g.keeperOutcome=KeeperOutcome.Caught;
        g.saveTick=88;
        Assert.AreEqual(PitchSound.Glove,sound.Observe(g,false));
        Assert.AreEqual(away ? CrowdCue.HomeSave : CrowdCue.Groan,sound.Stand);
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
        g.finished=true;
        Assert.AreEqual(PitchSound.FinalWhistle,sound.Observe(g,false));
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
    }

    [Test]
    public void DecisiveMomentUsesPresentationOnlyAndRespectsSilence()
    {
        var g=FullMatch.Start(872101);
        g.period=2; g.periodTick=42*60*FullMatch.Hz; g.pending=false;
        var sound=new MatchSoundscape(g);
        g.pending=true;
        string before=JsonUtility.ToJson(g);
        Assert.AreEqual(PitchSound.Pulse,sound.Observe(g,false));
        Assert.AreEqual(before,JsonUtility.ToJson(g));
        g.saveTick++;
        Assert.AreEqual(PitchSound.None,sound.Observe(g,true));
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
        g.delegated=true; g.blockTick++;
        Assert.AreEqual(PitchSound.None,sound.Observe(g,false));
        g.delegated=false; g.squad[8].x=g.squad[6].x; g.squad[8].y=g.squad[6].y;
        g.rivalShirtsV1=1<<9;
        StringAssert.Contains("Give me",MatchSoundscape.Reply(g,Setback.Wide));
        g.squad[8].id=23;
        StringAssert.Contains("Keep going",MatchSoundscape.Reply(g,Setback.Wide));
    }

    [Test]
    public void AwayFansRememberTransfersAndSavedFilmsKeepTheirOriginalCrowd()
    {
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        var week=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
        Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
        Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
        week.played=1; week.slot=37;
        var game=week.Kickoff(false,pack.nations);
        string rival=game.squad[11].team;
        Assert.True(game.awayFixture);
        var normal=CrowdProfile.For(week,game);
        Assert.False(normal.hostile);
        week.continuity.Remember("supporters/"+week.ClubCountry+"/"+rival,-2);
        var hostile=CrowdProfile.For(week,game);
        Assert.True(hostile.hostile);
        Assert.Greater(hostile.attendance,normal.attendance);
        week.callbacks.Add(new StoryCallback());
        var saved=new AcademySave {week=week,crowdV1=hostile};
        game.restart=Restart.None; game.hold=0;
        game.pending=true; game.owner=FullMatch.User; game.team=0;
        saved.CaptureDecision(game);
        Assert.AreEqual(hostile.attendance,saved.recordedCrowdV1.attendance);
        week.goals=34;
        var loaded=JsonUtility.FromJson<AcademySave>(JsonUtility.ToJson(saved));
        Assert.Greater(CrowdProfile.For(loaded.week,game).attendance,loaded.recordedCrowdV1.attendance);
        Assert.True(loaded.recordedCrowdV1.hostile);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void EachGoalLiftsOnlyTheScoringEndOnce(bool away)
    {
        var match=FullMatch.Start(872101,awayFixture:away);
        var profile=CrowdProfile.For(new AcademyWeek(),match);
        var crowd=new MatchCrowd(profile,match);
        int host=away ? 1 : 0;
        match.goals[host]++;
        string before=JsonUtility.ToJson(match);
        Assert.AreEqual(CrowdCue.HomeGoal,crowd.Observe(match));
        Assert.AreEqual(CrowdCue.Quiet,crowd.Observe(match));
        var home=crowd.Frame(0);
        Assert.Greater(home.y,home.z);
        Assert.AreEqual(before,JsonUtility.ToJson(match));
        Assert.AreEqual(CrowdCue.Quiet,new MatchCrowd(profile,match).Observe(match));
        match.goals[1-host]++;
        Assert.AreEqual(CrowdCue.AwayGoal,crowd.Observe(match));
        var visitors=crowd.Frame(0);
        Assert.Greater(visitors.z,visitors.y);
        var calm=crowd.Frame(3);
        Assert.AreEqual(calm.y,calm.z);
        match.delegated=true; match.goals[host]++;
        Assert.AreEqual(CrowdCue.Quiet,crowd.Observe(match));
    }

    [Test]
    public void ClubsKeepTheirColoursAndChangeForClashes()
    {
        var clubs=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text).clubs;
        Assert.AreEqual(8,clubs.Select(c=>ClubStrip.Home(c.name).motif).Distinct().Count());
        foreach(var club in clubs)
        {
            var kit=ClubStrip.Home(club.name);
            Assert.AreEqual(kit.shirt,ClubStrip.Home(club.name).shirt);
            Assert.AreEqual(kit.trim,kit.Away.shirt);
            Assert.AreNotEqual(kit.shirt,kit.Away.shirt);
            foreach(var other in clubs)
            {
                var host=ClubStrip.Home(other.name);
                Assert.False(ClubStrip.Clash(kit.Visiting(host).shirt,host.shirt));
            }
        }
        Assert.False(ClubStrip.Home(null).Active);
        Assert.AreEqual(ClubStrip.Home("Glasswater Assembly").shirt,ClubStrip.Home("Glasswater").shirt);
    }

    [Test]
    public void MilestonesPreserveOutfitsAcrossReloadAndResetForTheNextPlayer()
    {
        string key="Touchline.Test.Outfits."+System.Guid.NewGuid();
        var sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
        var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
        try
        {
            var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(w.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(w.Sign(pack.nations,"MAS",w.offers[0]));
            w.clubTrophies.Add("Legacy win");
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=w,lookV1=FootballerLook.Original}));
            var slot=AcademySave.Read(sheet,key);
            slot.Store();
            Assert.IsEmpty(slot.clubCupsV1);
            w=slot.week;
            int year=w.Year;
            w.national.trophies++;
            w.national.championYear=year;
            w.clubTrophies.Add("Second cup");
            w.lifestyle.owned=w.lifestyle.wearing=1<<(int)LifestyleItem.Boots;
            slot.Store();
            slot.lookV1=FootballerLook.Veteran;
            slot.identityV1.style=new MatchStyle {build=1,longSleeves=true,trim=1};
            w.lifestyle.wearing=0;
            w.honours.Add(new SeasonRecord {year=year,club=w.Team(0),leagueTitle=true,cup=true});
            w.clubTrophies.Add("Third cup");
            w.seasonsDone=1; w.pastGames=w.played=w.SeasonGames; w.slot=w.played*21;
            w.national.Schedule(w.startYear,294);
            slot.Store();
            Assert.True(w.AcceptDeal(w.Season,1));
            slot.Store();
            slot.lookV1=FootballerLook.Original;
            slot.identityV1.style=default;
            slot.Store();
            var loaded=AcademySave.Read(sheet,key);
            loaded.Store();
            var league=loaded.SeasonLook(year,false);
            Assert.AreEqual(loaded.week.formerClub,league.club);
            Assert.AreEqual(league.club,loaded.departureV1.club);
            Assert.AreEqual(league.club,loaded.clubCupsV1[0].club);
            Assert.AreNotEqual(loaded.week.Team(0),league.club);
            Assert.AreEqual(16,league.age);
            Assert.AreEqual(FootballerLook.Veteran,league.face);
            Assert.True(league.style.longSleeves);
            Assert.AreEqual(1,league.style.trim);
            Assert.AreEqual(1,league.style.build);
            Assert.False(league.boots);
            Assert.True(loaded.SeasonLook(year,true).boots);
            Assert.AreEqual(FootballerLook.Original,loaded.SeasonLook(year,true).face);
            Assert.AreEqual(1,loaded.seasonsV1.Count);
            Assert.AreEqual(2,loaded.clubCupsV1.Count);
            Assert.AreEqual(2,loaded.clubCupsV1[0].number);
            Assert.AreEqual(FootballerLook.Veteran,loaded.clubCupsV1[1].face);
            Assert.AreEqual(FootballerLook.Veteran,loaded.departureV1.face);
            loaded.PassShirt(new AcademyWeek {generation=2,ratings=new int[24]});
            loaded.Store();
            loaded=AcademySave.Read(sheet,key);
            Assert.AreEqual(5,loaded.familyPrizesV1.Count);
            Assert.True(loaded.familyPrizesV1.All(prize=>prize.generation==1));
            Assert.AreEqual(FootballerLook.Veteran,loaded.familyPrizesV1.Single(prize=>
                prize.kind==AcademyHub.Milestone.League).look.face);
            Assert.IsEmpty(loaded.week.honours);
            Assert.IsEmpty(loaded.seasonsV1);
            Assert.IsEmpty(loaded.clubCupsV1);
            Assert.IsEmpty(loaded.internationalsV1);
            Assert.False(loaded.departureV1.Valid);
        }
        finally { PlayerPrefs.DeleteKey(key); PlayerPrefs.Save(); }
    }

    [UnityTest, Explicit("Use scripts/unity.sh MilestoneCapture with graphics")]
    public IEnumerator CaptureMilestones()
    {
        const string key="Touchline.Academy.Offers.v1",motion="Touchline.Menu.ReduceMotion";
        var prior=PlayerPrefs.GetString(key,"");
        int savedMotion=PlayerPrefs.GetInt(motion,-1);
        var panel=UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/Settings/MobilePanel.asset");
        var old=panel.targetTexture;
        var target=new RenderTexture(780,1688,24);
        var pixels=new Texture2D(780,1688,TextureFormat.RGB24,false);
        VisualElement Root()=>Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var button=Root().Q<Button>(id);
            Assert.NotNull(button,id);
            using var submit=NavigationSubmitEvent.GetPooled();
            submit.target=button; button.SendEvent(submit);
        }
        IEnumerator Watch(string id,bool movie=false,string prefix="Prize")
        {
            var mark=Root().Q("Milestone");
            Assert.NotNull(mark,id);
            Assert.True(mark.ClassListContains(id));
            var before=PlayerPrefs.GetString(key);
            bool record=movie && System.Environment.GetEnvironmentVariable("TOUCHLINE_MILESTONE_CLIP")=="1";
            var award=GameObject.Find("Prize "+id);
            if(id!="Retirement" && id!="Transfer") Assert.NotNull(award);
            float start=Time.realtimeSinceStartup;
            for(int i=0;i<70;i++)
            {
                if(!record && i!=4 && i!=33 && i!=69) continue;
                while(Time.realtimeSinceStartup-start<(i+1)*.05f) yield return null;
                var previous=RenderTexture.active;
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
                pixels.Apply();
                RenderTexture.active=previous;
                File.WriteAllBytes($"Logs/{prefix}{id}{i:00}.png",pixels.EncodeToPNG());
                if(i==33)
                {
                    var title=mark.Q<Label>(className:"medal-title").worldBound;
                    float scale=target.width/Root().panel.visualTree.worldBound.width;
                    int ink=0,total=0;
                    for(int x=(int)(title.xMin*scale);x<title.xMax*scale;x+=2)
                    for(int y=(int)(title.yMin*scale);y<title.yMax*scale;y+=2)
                    {
                        var c=pixels.GetPixel(x,target.height-1-y);
                        if(c.r>.82f && c.g>.65f && c.b<.78f) ink++;
                        total++;
                    }
                    Assert.That((float)ink/total,Is.InRange(.015f,.42f),id+" title ink");
                    if(award)
                    {
                        Assert.Greater(award.transform.localPosition.y,1.85f);
                        var skin=award.transform.parent.GetComponentInChildren<SkinnedMeshRenderer>();
                        foreach(string side in new[]{"L","R"})
                        {
                            var upper=skin.bones.Single(b=>b.name=="GW_Arm"+side);
                            var elbow=skin.bones.Single(b=>b.name=="GW_Elbow"+side);
                            Assert.Greater((upper.position.x-award.transform.position.x)*(elbow.position.x-award.transform.position.x),0,
                                "Raised arms must stay on their own sides");
                        }
                    }
                }
            }
            Assert.False(GameObject.Find("Portrait camera").GetComponent<Camera>().enabled);
            Assert.AreEqual(before,PlayerPrefs.GetString(key));
        }
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var w=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(w.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(w.Sign(pack.nations,"MAS",w.offers[0]));
            w.honours.Add(new SeasonRecord {year=w.Year,club=w.Team(0),rank=1,leagueTitle=true,cup=true,
                risingStar=true,tier=1,games=26,goals=32,wins=24,caps=6,internationalGoals=4,ratingTotal=2880});
            w.seasonsDone=1; w.pastGames=w.played=w.SeasonGames; w.slot=w.played*21;
            w.national.Schedule(w.startYear,294);
            PlayerPrefs.SetInt(motion,0);
            void Load()
            {
                PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=w}));
                Tap("Academy");
            }
            target.Create(); panel.targetTexture=target;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return new WaitForSecondsRealtime(.6f);
            var sheet=JsonUtility.FromJson<SquadSheet>(Resources.Load<TextAsset>("Glasswater/SquadRecords").text);
            var first=w.honours[0];
            w.honours.Clear();
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=w}));
            w.honours.Add(first);
            var career=AcademySave.Read(sheet,key);
            career.week.honours.Add(first);
            career.lookV1=FootballerLook.Veteran;
            career.identityV1.style=new MatchStyle {longSleeves=true,trim=1};
            career.Store();
            career.lookV1=FootballerLook.Original;
            career.identityV1.style=default;
            career.Store();
            Tap("Academy"); Tap("Ceremony");
            yield return Watch("Meridian",true);
            var winner=GameObject.Find("Prize Meridian").transform.parent.GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.AreEqual(1f,winner.sharedMaterial.GetFloat("_PearlTrim"));
            Assert.Greater(winner.sharedMaterial.GetVector("_LookHair").w,0f);
            Tap("NextPrize"); yield return Watch("League",true);
            Tap("NextPrize"); yield return Watch("International");
            Tap("NextPrize"); yield return Watch("RisingStar");
            Tap("AllYears"); yield return null;
            Assert.Null(GameObject.Find("Prize RisingStar"));
            Tap("ExitAcademy");
            var heir=new AcademyWeek {offerSeed=872101,ratings=new int[24],generation=2};
            Assert.True(heir.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(heir.Sign(pack.nations,"MAS",heir.offers[0]));
            career.PassShirt(heir);
            career.Store();
            Tap("Academy"); Tap("OpenPhone"); Tap("PhonePeople"); Tap("PhoneFamily"); Tap("FamilyPrizes");
            yield return Watch("RisingStar",false,"Family");
            Tap("OlderPrize"); Tap("OlderPrize");
            yield return Watch("League",false,"Family");
            Tap("NewerPrize"); Tap("WeekBack"); Tap("ExitAcademy");
            var record=w.honours[0];
            record.rank=2; record.risingStar=record.leagueTitle=record.cup=false;
            Load(); Tap("Ceremony");
            Assert.Null(Root().Q("Milestone"));
            Assert.Null(Root().Q("NextPrize"));
            Tap("ExitAcademy");
            Assert.True(w.AcceptDeal(w.Season,1));
            Load(); Tap("ClubGoodbye"); yield return Watch("Transfer");
            Tap("GoodbyeDone"); Tap("ExitAcademy");
            w.seasonsDone=17; w.slot=w.played*21+18;
            w.childYear=w.Year-10;
            Assert.True(w.BeginHandover(w.slot));
            Load(); yield return Watch("Retirement",true);
            Assert.NotNull(Root().Q<Button>("AllSummers"));
            Tap("ExitAcademy");
            PlayerPrefs.SetInt(motion,1);
            Load();
            yield return new WaitForSecondsRealtime(.5f);
            Assert.False(GameObject.Find("Portrait camera").GetComponent<Camera>().enabled);
            Tap("ExitAcademy");
        }
        finally
        {
            panel.targetTexture=old;
            Object.Destroy(target); Object.Destroy(pixels);
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            if(savedMotion<0) PlayerPrefs.DeleteKey(motion); else PlayerPrefs.SetInt(motion,savedMotion);
            PlayerPrefs.Save();
        }
    }

    [UnityTest, Explicit("Use scripts/unity.sh MatchdayCapture with graphics")]
    public IEnumerator CaptureMatchday()
    {
        const string key="Touchline.Academy.Offers.v1",motion="Touchline.Menu.ReduceMotion";
        var prior=PlayerPrefs.GetString(key,"");
        int savedMotion=PlayerPrefs.GetInt(motion,-1);
        var panel=UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/Settings/MobilePanel.asset");
        var old=panel.targetTexture;
        var target=new RenderTexture(780,1688,24);
        var pixels=new Texture2D(780,1688,TextureFormat.RGB24,false);
        VisualElement Root()=>Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var button=Root().Q<Button>(id);
            Assert.NotNull(button,id);
            using var submit=NavigationSubmitEvent.GetPooled();
            submit.target=button; button.SendEvent(submit);
        }
        void Capture(string id)
        {
            var previous=RenderTexture.active;
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/Matchday"+id+".png",pixels.EncodeToPNG());
            if(id=="Arrival" || id=="Tunnel12")
            {
                // Missing or corrupt font atlases can leave a perfectly clickable, unreadable menu.
                var button=Root().Q<Button>(id=="Arrival" ? "CareerPlay" : "SkipWalkout");
                var bounds=button.worldBound;
                float scale=target.width/Root().panel.visualTree.worldBound.width;
                int dark=0,total=0,spill=0;
                for(int x=(int)((bounds.xMin+6)*scale);x<(bounds.xMax-6)*scale;x+=2)
                for(int y=(int)((bounds.yMin+5)*scale);y<(bounds.yMax-5)*scale;y+=2)
                {
                    var pixel=pixels.GetPixel(x,target.height-1-y);
                    if(pixel.g<.4f) dark++;
                    if(Mathf.Abs(y/scale-bounds.center.y)>bounds.height*.3f &&
                        (pixel.r<.75f || pixel.g<.8f || pixel.b>.55f)) spill++;
                    total++;
                }
                Assert.That((float)dark/total,Is.InRange(.012f,.32f),id+" button text coverage");
                Assert.Less((float)spill/total,.012f,id+" glyphs outside the button caption");
            }
            if(id=="Break12" || id=="Win12" || id=="Draw" || id=="Loss")
            {
                var bounds=Root().Q("MatchdayReport").worldBound;
                float scale=target.width/Root().panel.visualTree.worldBound.width;
                int leak=0;
                for(int x=(int)(bounds.xMin*scale);x<bounds.xMax*scale;x+=4)
                for(int y=(int)(bounds.yMin*scale);y<bounds.yMax*scale;y+=4)
                {
                    var pixel=pixels.GetPixel(x,target.height-1-y);
                    if(pixel.r>.8f && pixel.g>.8f && pixel.b<.5f) leak++;
                }
                Assert.Zero(leak,"Heading overlaps "+id+" statistics");
            }
        }
        try
        {
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            week.slot=16;
            PlayerPrefs.SetInt(motion,0);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            target.Create(); panel.targetTexture=target;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return new WaitForSecondsRealtime(.5f);
            Tap("Academy"); Tap("PlayerTab"); Tap("Wardrobe"); Tap("WearMatch");
            var unchanged=PlayerPrefs.GetString(key);
            yield return new WaitForSecondsRealtime(.45f);
            Capture("HomeStrip");
            Tap("PreviewAway");
            yield return new WaitForSecondsRealtime(.45f);
            Capture("AwayStrip");
            Tap("CancelWardrobe");
            Assert.AreEqual(unchanged,PlayerPrefs.GetString(key));
            Tap("Today"); Tap("TodayOpen");
            Assert.NotNull(Root().Q("Conversation"));
            yield return new WaitForSecondsRealtime(.9f);
            Capture("Arrival");
            Tap("CareerPlay");
            yield return WaitForScene("InteractiveMoment3D");
            var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            var original=PlayerPrefs.GetString(key);
            var saved=JsonUtility.FromJson<MemorySave>(original);
            var sample=JsonUtility.FromJson<FullMatch>(saved.fixture);
            Assert.Zero(sample.tick);
            IEnumerator Sequence(string id)
            {
                bool clip=System.Environment.GetEnvironmentVariable("TOUCHLINE_MATCHDAY_CLIP")=="1";
                for(int n=0;n<60;n++)
                {
                    for(int tick=0;tick<3;tick++) host.MatchTick();
                    if(!clip && n!=12 && n!=49) continue;
                    yield return null; yield return null;
                    Capture(id+n.ToString("00"));
                }
            }
            yield return Sequence("Tunnel");
            var ours=ClubStrip.Home(sample.squad[0].team);
            if(sample.awayFixture) ours=ours.Visiting(ClubStrip.Home(sample.squad[11].team));
            Assert.True(ours.Active);
            var theirs=ClubStrip.Home(sample.squad[11].team);
            if(!sample.awayFixture) theirs=theirs.Visiting(ours);
            Assert.False(ClubStrip.Clash(ours.shirt,theirs.shirt));
            Assert.True(Object.FindObjectsByType<SkinnedMeshRenderer>()
                .Any(s=>s.sharedMaterial && s.sharedMaterial.GetVector("_ClubShirt")== (Vector4)ours.shirt.linear));
            Assert.NotNull(GameObject.Find(ClubStrip.Ground(week.Team(0))));
            Assert.Positive(sample.homeSupportV1.receiveMillimetres);
            var crowdRecord=JsonUtility.FromJson<AcademySave>(original).crowdV1;
            Assert.Positive(crowdRecord.attendance);
            StringAssert.Contains(crowdRecord.attendance.ToString("N0"),Root().Q<Label>(className:"news").text);
            Assert.AreEqual(original,PlayerPrefs.GetString(key));
            Tap("SkipWalkout");
            Assert.Null(Root().Q("SkipWalkout"));
            Assert.Null(GameObject.Find("Players tunnel"));
            Tap("PauseFixture");
            Assert.Zero(JsonUtility.FromJson<FullMatch>(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).fixture).tick);
            Tap("BackToWeek"); yield return WaitForScene("MainMenu");
            Tap("CareerContinue"); yield return WaitForScene("InteractiveMoment3D");
            host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            Assert.Null(Root().Q("SkipWalkout"));
            sample.periodTick=FullMatch.Half+60*FullMatch.Hz-1;
            sample.tick=sample.periodTick; sample.added=60*FullMatch.Hz;
            sample.shots[0]=3; sample.shots[1]=4; sample.catches=2;
            sample.passes[0]=181; sample.passes[1]=170;
            sample.completed=11; sample.userPasses=13;
            sample.timeline[0]="23′    Saved"; sample.timeline[1]="38′    Away goal"; sample.entries=2;
            sample.minuteLimit=60;
            sample.goals[1]=1;
            host.LoadControlSample(sample);
            host.MatchTick();
            Assert.True(sample.interval);
            StringAssert.Contains("60 min",Root().Q<Label>("HalfTalk").text);
            yield return Sequence("Break");
            Tap("Substitute");
            StringAssert.Contains("replacement",Root().Q<Label>("HalfTalk").text);
            Tap("Substitute"); Tap("ResumeHalf");
            Assert.AreEqual(2,sample.period);
            Assert.Null(Root().Q("HalfTalk"));
            sample.minuteLimit=90;
            sample.goals[0]=1;
            sample.team=0; sample.celebrate=true; sample.hold=FullMatch.Hz*2;
            sample.lastKicker=FullMatch.User;
            for(int i=0;i<32;i++) host.MatchTick();
            yield return null; yield return null;
            StringAssert.Contains("home end",Root().Q<Label>(className:"news").text);
            Capture("HomeRoar");
            Tap("SkipGoal");
            sample.periodTick=FullMatch.Half+60*FullMatch.Hz-1;
            sample.tick=2*sample.periodTick; sample.added=60*FullMatch.Hz;
            sample.timeline[2]="54′    Equaliser"; sample.timeline[3]="83′    Winner"; sample.entries=4;
            sample.scored=1;
            sample.goals[0]=2;
            host.MatchTick();
            Assert.True(sample.finished);
            var final=PlayerPrefs.GetString(key);
            Assert.IsEmpty(JsonUtility.FromJson<MemorySave>(final).fixture);
            Assert.AreEqual("VICTORY",Root().Q<Label>("MatchHeading").text);
            yield return Sequence("Win");
            foreach(int goals in new[]{1,0})
            {
                var variation=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(sample));
                variation.goals[0]=goals; variation.scored=0;
                variation.entries=goals==0 ? 2 : 3;
                host.LoadControlSample(variation);
                Assert.AreEqual(goals==0 ? "DEFEAT" : "DRAW",Root().Q<Label>("MatchHeading").text);
                for(int i=0;i<70;i++) host.MatchTick();
                yield return null; yield return null;
                Capture(goals==0 ? "Loss" : "Draw");
            }
            var tie=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(sample));
            tie.returnLeg=true; tie.aggregateLead=-2;
            host.LoadControlSample(tie);
            Assert.AreEqual("ELIMINATED",Root().Q<Label>("MatchHeading").text);
            tie.aggregateLead=0;
            host.LoadControlSample(tie);
            Assert.AreEqual("THROUGH",Root().Q<Label>("MatchHeading").text);
            tie.aggregateLead=-1; tie.penalties=true;
            tie.penGoals[0]=3; tie.penGoals[1]=4;
            host.LoadControlSample(tie);
            Assert.AreEqual("DEFEAT",Root().Q<Label>("MatchHeading").text);
            host.LoadControlSample(sample);
            Assert.AreEqual(final,PlayerPrefs.GetString(key));
            Assert.NotNull(Root().Q<Button>("BackToWeek"));
            Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Assert.AreEqual(JsonUtility.FromJson<MemorySave>(final).week.played,
                JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.played);
            Tap("ExitAcademy");
            PlayerPrefs.SetInt(motion,1);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            Tap("Academy"); Tap("CareerPlay");
            yield return WaitForScene("InteractiveMoment3D");
            Assert.Null(Root().Q("SkipWalkout"));
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Tap("ExitAcademy");
            PlayerPrefs.SetInt(motion,0);
            week.played=1; week.slot=37;
            week.goals=34; // Staged high-reputation away crowd.
            Assert.True(week.Away);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=week}));
            Tap("Academy"); Tap("TodayOpen");
            yield return new WaitForSecondsRealtime(.9f);
            Capture("AwayArrival");
            Tap("CareerPlay");
            yield return WaitForScene("InteractiveMoment3D");
            host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            yield return Sequence("AwayTunnel");
            var awayGame=JsonUtility.FromJson<FullMatch>(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).fixture);
            var visitingFans=JsonUtility.FromJson<AcademySave>(PlayerPrefs.GetString(key)).crowdV1;
            Assert.Greater(visitingFans.Fill,crowdRecord.Fill);
            Assert.True(awayGame.awayFixture);
            Assert.NotNull(GameObject.Find(ClubStrip.Ground(week.Team(week.Opponent))));
            Assert.True(awayGame.HomeSide(1));
            Tap("SkipWalkout");
            awayGame.periodTick=FullMatch.Half+60*FullMatch.Hz-1;
            awayGame.tick=awayGame.periodTick;
            awayGame.added=60*FullMatch.Hz;
            host.LoadControlSample(awayGame);
            host.MatchTick();
            Assert.True(awayGame.interval);
            yield return Sequence("AwayBreak");
            Tap("ResumeHalf");
            awayGame.goals[0]=1; awayGame.team=0;
            awayGame.celebrate=true; awayGame.hold=FullMatch.Hz*2;
            awayGame.lastKicker=FullMatch.User;
            for(int i=0;i<32;i++) host.MatchTick();
            yield return null; yield return null;
            StringAssert.Contains("away end",Root().Q<Label>(className:"news").text);
            Capture("AwayRoar");
            Tap("SkipGoal"); Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
        }
        finally
        {
            panel.targetTexture=old;
            Object.Destroy(target); Object.Destroy(pixels);
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            if(savedMotion<0) PlayerPrefs.DeleteKey(motion); else PlayerPrefs.SetInt(motion,savedMotion);
            PlayerPrefs.Save();
        }
    }
#endif

    [UnityTest]
    public IEnumerator AcademyToFixtureAndBack()
    {
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        string exhibition=PlayerPrefs.GetString("Touchline.Fixture.1","");
        VisualElement Root() => Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        void Tap(string id)
        {
            var b=Root().Q<Button>(id);
            Assert.IsNotNull(b,id);
            Assert.True(b.enabledSelf,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=b; b.SendEvent(e);
        }
        try
        {
            PlayerPrefs.DeleteKey(key);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Tap("Academy"); Tap("CancelIdentity");
            Tap("StartAsia"); Tap("StartMAS");
            string offer=Root().Q<Button>("Offer1").text;
            Tap("ExitAcademy"); Tap("Academy");
            Assert.AreEqual(offer,Root().Q<Button>("Offer1").text);
            Tap("Offer1"); Tap("Compare"); Tap("Offer1"); Tap("SignClub");
            string beforeScene=PlayerPrefs.GetString(key);
            Tap("TurningPoint");
            Assert.NotNull(Root().Q("Conversation"));
            Assert.AreEqual(beforeScene,PlayerPrefs.GetString(key));
            Tap("Pledge0");
            Assert.IsNull(Root().Q("TurningPoint"));
            Tap("ClubTab"); Tap("Journal");
            Assert.True(Root().Query<Label>().ToList().Any(l=>l.text.Contains("completed passes")));
            Tap("WeekBack");
            Tap("ClubTab"); Tap("WorldFootball"); Tap("RegionEurope"); Tap("NationENG"); Tap("Tier2");
            Tap("BackWorld"); Tap("RegionAsia"); Tap("NationMAS");
            Assert.IsNull(Root().Q("Tier1"));
            Assert.IsNull(Root().Q("RepresentMAS"));
            Tap("BackWorld"); Tap("Bracket"); Tap("WeekBack");
            Tap("Techniques");
            Assert.IsNull(Root().Q("Mentor4"));
            Assert.IsNull(Root().Q("Equip0"));
            Tap("Film1");
            Assert.NotNull(Root().Q("TechniqueReplay"));
            Tap("PlayFilm"); Tap("FilmBack");
            Tap("WeekBack");
            Tap("PlayerTab"); Tap("Honours"); Tap("WeekBack");
            Tap("ClubTab"); Tap("Table"); Tap("WeekBack"); Tap("ClubTab"); Tap("Journal"); Tap("WeekBack");
            for(int i=0;i<16;i++)
            {
                if(i==1) { Tap("Storyshirt0"); Tap("Visit"); continue; }
                if(i==2) { Tap("CareerCity"); Assert.IsNull(Root().Q("Meet-mei")); Tap("FollowEvent"); Tap("Cooperate"); continue; }
                Tap(i%3==1 ? "Session2" : "Session1"); Tap("Book");
            }
            Tap("ExitAcademy"); Tap("Academy");
            Tap("CareerPlay");
            yield return WaitForScene("InteractiveMoment3D");
            Tap("PauseFixture"); Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            Assert.NotNull(Root().Q("CareerContinue"));
            Tap("ExitAcademy");
            PlayerPrefs.DeleteKey(key);
            Tap("Academy"); Tap("CancelIdentity");
            Tap("StartEurope"); Tap("StartENG"); Tap("Offer0"); Tap("SignClub");
            Tap("PlayerTab"); Tap("PlayerLife"); Tap("Family"); Tap("WeekBack");
            Tap("FastWeek"); Tap("AdvanceWeek");
            Tap("CareerSim");
            yield return WaitForScene("InteractiveMoment3D");
            for(int i=0;i<450 && Root().Q("BackToWeek")==null;i++) yield return null;
            Assert.IsNull(Root().Q("Resume"),"No resume after the final whistle");
            Assert.IsNull(Root().Q("Again"),"A career result cannot be replayed");
            Tap("BackToWeek");
            yield return WaitForScene("MainMenu");
            for(int i=0;i<4;i++) { Tap("Session0"); Tap("Book"); }
            Assert.True(Root().Query<Label>().ToList().Any(l=>l.text.Contains("WEEK 02") && l.text.Contains("210 CR")));
            Assert.AreEqual(exhibition,PlayerPrefs.GetString("Touchline.Fixture.1",""));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator MatchReviewBypassesAcademy()
    {
        const string key="Touchline.Academy.Offers.v1";
        string before=PlayerPrefs.GetString(key);
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        void Tap(string id)
        {
            var button=Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<Button>(id);
            Assert.IsNotNull(button,id);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=button; button.SendEvent(e);
        }
        Tap("SceneGallery"); Tap("MatchReview");
        yield return WaitForScene("InteractiveMoment3D");
        Tap("Check7"); Tap("Repeat"); Tap("PauseFixture"); Tap("ReviewIndex");
        Tap("ReviewExit");
        yield return WaitForScene("MainMenu");
        Assert.AreEqual(before,PlayerPrefs.GetString(key));
    }

    [UnityTest]
    public IEnumerator BootstrapAndMenuRoundTrip()
    {
        yield return SceneManager.LoadSceneAsync("Bootstrap");
        yield return WaitForScene("MainMenu");
        foreach (var destination in new[] { "Match2D", "InteractiveMoment3D", "MainMenu",
                     "CharacterCreator", "MainMenu", "InteractiveMoment3D", "Match2D", "MainMenu" })
        {
            var document = Object.FindAnyObjectByType<UIDocument>();
            if(SceneManager.GetActiveScene().name=="MainMenu")
            {
                var gallery=document.rootVisualElement.Q<Button>("SceneGallery");
                using var open=NavigationSubmitEvent.GetPooled();
                open.target=gallery; gallery.SendEvent(open);
            }
            var button = document.rootVisualElement.Q<Button>(destination);
            Assert.That(button, Is.Not.Null, destination);
            using (var submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }
            yield return WaitForScene(destination);
        }
    }

    [UnityTest]
    [Explicit("Run with the Capture command")]
    public IEnumerator CaptureMenu()
    {
        if (System.Environment.GetEnvironmentVariable("TOUCHLINE_CAPTURE") != "1")
            Assert.Ignore("Use scripts/unity.sh Capture with graphics enabled.");
#if UNITY_EDITOR
        var panel=UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/Settings/MobilePanel.asset");
        var before=panel.targetTexture;
        var target = new RenderTexture(780, 1688, 24);
        var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        const string key="Touchline.Academy.Offers.v1";
        string prior=PlayerPrefs.GetString(key,"");
        var previous = RenderTexture.active;
        const string motion="Touchline.Menu.ReduceMotion";
        int priorMotion=PlayerPrefs.GetInt(motion,-1);
        try
        {
            PlayerPrefs.DeleteKey(key);
            target.Create();
            panel.targetTexture = target;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            var doc = Object.FindAnyObjectByType<UIDocument>();
            // Allow UI Toolkit to finish layout and glyph upload even after a slow import frame.
            for(int frame=0;frame<8;frame++) yield return null;
            yield return new WaitForSecondsRealtime(.6f);
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            pixels.Apply();
            Assert.That(pixels.GetPixels32().Any(c => c.g > 220 && c.b < 160), Is.True,
                "Expected the lime accent in the rendered menu");
            File.WriteAllBytes("Logs/MainMenu.png", pixels.EncodeToPNG());
            RenderTexture.active=previous;
            using var e=NavigationSubmitEvent.GetPooled();
            var career=doc.rootVisualElement.Q<Button>("Academy");
            e.target=career; career.SendEvent(e);
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            File.WriteAllBytes("Logs/Academy.png", pixels.EncodeToPNG());
            RenderTexture.active=previous;
            foreach(string id in new[]{"CancelIdentity","Identity","Everyday","SaveIdentity","Wardrobe","Varsity","Sage","WearTraining","WearMatch","LongKit","SaveWardrobe","StartAsia","StartMAS","Offer0","SignClub","IntakeTrial","WeekBack","TurningPoint","Pledge0","Techniques","Film1","PlayerTab","Growth","ClubTab","WorldFootball","RegionAsia","NationMAS"})
            {
                var b=doc.rootVisualElement.Q<Button>(id);
                using var click=NavigationSubmitEvent.GetPooled();
                click.target=b; b.SendEvent(click);
                if(id=="Identity")
                {
                    doc.rootVisualElement.Q<TextField>("DisplayName").value="Kai Azlan";
                    doc.rootVisualElement.Q<TextField>("ShirtName").value="Azlan";
                    doc.rootVisualElement.Q<TextField>("ShirtNumber").value="29";
                }
                if(id=="WearMatch")
                    GameObject.Find("Player portrait").transform.Rotate(0,180,0);
                // A slow import frame can consume the whole wall-clock wait before text renders.
                for(int frame=0;frame<8;frame++) yield return null;
                yield return new WaitForSecondsRealtime(.5f);
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply();
                RenderTexture.active=previous;
                File.WriteAllBytes("Logs/"+id+".png",pixels.EncodeToPNG());
                var root=doc.rootVisualElement;
                void CheckTitle(string className,bool lime=false)
                {
                    var label=root.Q<Label>(className:className);
                    Assert.NotNull(label,id+" missing "+className);
                    var title=label.worldBound;
                    float scale=target.width/root.worldBound.width;
                    int ink=0;
                    for(int x=(int)(title.xMin*scale);x<title.xMax*scale;x++)
                    for(int y=(int)(title.yMin*scale);y<title.yMax*scale;y++)
                    {
                        Color pixel=pixels.GetPixel(x,target.height-1-y);
                        if(pixel.r>.85f && pixel.g>.85f && (lime ? pixel.b<.35f : pixel.b>.8f)) ink++;
                    }
                    Assert.Greater(ink,50,id+" "+className+" missing from rendered frame");
                }
                // The player card uses the lime overall score as its academy title.
                if(id=="PlayerTab") CheckTitle("club-name");
                CheckTitle("academy-title",id=="PlayerTab");
            }
            void Submit(string name)
            {
                var button=doc.rootVisualElement.Q<Button>(name);
                Assert.NotNull(button,name);
                using var press=NavigationSubmitEvent.GetPooled();
                press.target=button; button.SendEvent(press);
            }
            Submit("ExitAcademy");
            var pack=JsonUtility.FromJson<AcademyCatalogue>(Resources.Load<TextAsset>("Glasswater/Career").text);
            var week=new AcademyWeek {offerSeed=872101,ratings=new int[24]};
            Assert.True(week.Shortlist(pack.nations.First(n=>n.code=="MAS")));
            Assert.True(week.Sign(pack.nations,"MAS",week.offers[0]));
            var legacy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            var record=new SeasonRecord {year=legacy.Year,club=legacy.Team(0),tier=1,strength=1,
                games=legacy.SeasonGames,goals=legacy.SeasonGames,wins=legacy.SeasonGames,
                ratingTotal=90*legacy.SeasonGames,leagueTitle=true};
            record.Vote(legacy,pack.nations);
            Assert.True(record.risingStar);
            legacy.honours.Add(record);
            legacy.goals=record.goals; legacy.wins=record.wins;
            legacy.chapters.Add(new CareerChapter {season=1,round=2,club=record.club,title="The spare shirt",
                choice="Feed the forwards",outcome="Six passes completed.",kept=true});
            legacy.seasonsDone=1;
            legacy.pastGames=legacy.played=legacy.SeasonGames;
            legacy.slot=legacy.played*21;
            legacy.national.Schedule(legacy.startYear,294);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=legacy}));
            Submit("Academy");
            string beforeHistory=PlayerPrefs.GetString(key);
            Submit("ClubTab"); Submit("Journal"); Submit("Timeline");
            Assert.NotNull(doc.rootVisualElement.Q(className:"chapter-card"));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/LegacyTimeline.png",pixels.EncodeToPNG());
            Submit("Year"+record.year);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/LegacyVote.png",pixels.EncodeToPNG());
            Submit("AllYears");
            Assert.AreEqual(2,doc.rootVisualElement.Query(className:"medal-row").ToList().Count);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/LegacyHonours.png",pixels.EncodeToPNG());
            Submit("AwardRace"); Submit("WeekBack"); Submit("NationalHonours");
            StringAssert.Contains("Cutoff "+legacy.national.Cutoff,doc.rootVisualElement.Q<Label>("SelectionScore").text);
            Submit("Bracket"); Submit("BackWorld");
            Assert.AreEqual(beforeHistory,PlayerPrefs.GetString(key));
            Submit("ExitAcademy");
            var senior=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            senior.seasonsDone=17;
            senior.pastGames=senior.played=senior.SeasonGames*17;
            senior.slot=senior.played*21+1;
            senior.ratings[9]=68; senior.ratings[10]=71;
            senior.EnableWorld(pack.worldPlayers);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=senior}));
            Submit("Academy"); Submit("PlayerTab"); Submit("CareerPath");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/VeteranPath.png",pixels.EncodeToPNG());
            Assert.NotNull(doc.rootVisualElement.Q<Button>("MentorJunior"));
            Submit("RoleTrial"); Submit("ExitAcademy");
            Assert.True(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.playmakerV1);
            // Stage the awards, then play the actual exhibition through the whistle.
            senior.slot=senior.played*21+18;
            senior.childYear=senior.Year-12;
            senior.homeLife.otherYear=senior.Year-10;
            senior.goals=137;
            for(int year=1;year<=pack.familyLife.legendSeasons;year++)
                senior.honours.Add(new SeasonRecord {year=senior.Year-year,club=senior.Team(0),
                    games=20,goals=13-year,leagueTitle=year==1,rank=year==1 ? 1 : 8});
            Assert.True(senior.BeginHandover(senior.slot,pack.familyLife));
            var farewell=senior.StartFarewell(senior.slot);
            for(int i=0;i<30000 && !farewell.finished;i++)
            {
                if(farewell.pending) farewell.Timeout();
                farewell.Step();
            }
            Assert.True(senior.FinishFarewell(farewell));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=senior}));
            Submit("Academy");
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("CLUB LEGEND")));
            WeatherPixels();
            File.WriteAllBytes("Logs/TestimonialTribute.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var pupil=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            pupil.generation=2;
            System.Array.Fill(pupil.ratings,65);
            var tape=new AcademySave {week=pupil,playVersion=1};
            var parentMove=FullMatch.Start(872101,Situation.Escape);
            parentMove.squad[14].vx=-80;
            tape.parentPlay=JsonUtility.ToJson(parentMove);
            tape.RestoreFamilyMoment();
            Assert.AreEqual(1,pupil.parentMomentV1.frames.Count);
            Assert.True(parentMove.Choose(MatchAction.Carry,-250,650));
            for(int i=0;i<40;i++) { parentMove.Step(); pupil.parentMomentV1.SampleMoment(parentMove); }
            Assert.True(pupil.JoinIntake());
            var trial=pupil.StartIntake(0);
            foreach(var move in new[]{MatchAction.Cushion,MatchAction.Carry,MatchAction.Recover})
            {
                for(int i=0;i<180 && !trial.pending;i++) trial.Step();
                Assert.True(trial.Choose(move,0,650));
                for(int i=0;i<240 && !trial.finished;i++) trial.Step();
                Assert.True(pupil.GradeEpisode(trial,out var nextTrial));
                trial=nextTrial;
            }
            tape.showComparisonV1=true;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(tape));
            Submit("Academy");
            Assert.NotNull(doc.rootVisualElement.Q("ParentClip"));
            Assert.NotNull(doc.rootVisualElement.Q("ChildClip"));
            yield return new WaitForSecondsRealtime(1.4f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TwoGenerations.png",pixels.EncodeToPNG());
            Submit("ToggleComparison");
            Assert.Null(doc.rootVisualElement.Q("CompareFamily"));
            Submit("ExitAcademy");
            Assert.True(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.hideComparisonV1);
            Submit("Academy"); Submit("ClubTab"); Submit("Journal"); Submit("MatchMemories");
            Submit("ToggleComparison"); Submit("CompareFamily"); Submit("FinishComparison"); Submit("ExitAcademy");
            var life=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            var morning=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            morning.slot=3;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new AcademySave {week=morning}));
            Submit("Academy");
            yield return new WaitForSecondsRealtime(.65f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Briefing71.png",pixels.EncodeToPNG());
            Submit("PlanDay");
            yield return new WaitForSecondsRealtime(.65f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Planner71.png",pixels.EncodeToPNG());
            Submit("RoutineFilter");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/EveryInvite71.png",pixels.EncodeToPNG());
            Submit("RunDay");
            Assert.AreEqual("An open microphone",doc.rootVisualElement.Q<Label>(className:"today-title").text);
            yield return new WaitForSecondsRealtime(1.9f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Arrival71.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            morning.slot=16;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new AcademySave {week=morning}));
            Submit("Academy");
            yield return new WaitForSecondsRealtime(.65f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Kickoff72.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var played=morning.Kickoff(true);
            played.finished=true; played.goals[0]=2; played.goals[1]=1; played.scored=1; played.completed=17;
            Assert.True(morning.Complete(played,pack.nations));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new AcademySave {week=morning}));
            Submit("Academy");
            yield return new WaitForSecondsRealtime(.65f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Result71.png",pixels.EncodeToPNG());
            Submit("ShowWeek"); Submit("WeekHighlights");
            yield return new WaitForSecondsRealtime(.65f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Highlights71.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            life.slot=1;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(life)+"}");
            Submit("Academy");
            string beforeBrowse=PlayerPrefs.GetString(key);
            string CardTitle() => doc.rootVisualElement.Q<Label>(className:"today-title").text;
            string firstCard=CardTitle();
            Submit("TodayNext");
            Assert.AreNotEqual(firstCard,CardTitle());
            Submit("TodayPrev");
            Assert.AreEqual(firstCard,CardTitle());
            Assert.AreEqual(beforeBrowse,PlayerPrefs.GetString(key));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/CareerToday.png",pixels.EncodeToPNG());
            Submit("PlayerTab"); Submit("Appearance"); Submit("ResetLook"); Submit("LookPart6");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/CareerStudio.png",pixels.EncodeToPNG());
            Submit("CancelLook"); Submit("Today");
            Assert.AreEqual(beforeBrowse,PlayerPrefs.GetString(key));
            Submit("OtherPlans");
            foreach(int id in new[]{2,4,5,9})
                Assert.AreEqual(1,doc.rootVisualElement.Query<Button>("Plan"+id).ToList().Count);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TrainingChoice.png",pixels.EncodeToPNG());
            IEnumerator Performance(string scene,string action)
            {
                var stage=doc.rootVisualElement.Q("Conversation");
                Assert.NotNull(stage.Q(scene+"Set"));
                Assert.True(doc.rootVisualElement.Q<Button>(action).enabledInHierarchy);
                var saved=PlayerPrefs.GetString(key);
                bool capture=System.Environment.GetEnvironmentVariable("TOUCHLINE_FOOTBALL_CLIP")=="1";
                float start=Time.realtimeSinceStartup;
                for(int i=0;i<(capture ? 64 : 12);i++)
                {
                    while(Time.realtimeSinceStartup-start<(i+1)*.05f) yield return null;
                    if(!capture) continue;
                    WeatherPixels();
                    File.WriteAllBytes($"Logs/{scene}Take{i:00}.png",pixels.EncodeToPNG());
                }
                Assert.AreEqual(saved,PlayerPrefs.GetString(key));
                if(capture) Assert.False(GameObject.Find("Portrait camera").GetComponent<Camera>().enabled);
            }
            PlayerPrefs.SetInt(motion,0);
            Submit("Plan2");
            Assert.NotNull(doc.rootVisualElement.Q("AdvanceBar").Q<Button>("LiveTraining"));
            Assert.NotNull(doc.rootVisualElement.Q("AdvanceBar").Q<Button>("Book"));
            Assert.NotNull(doc.rootVisualElement.Q("TrainingLinks").Q<Button>("Rethink"));
            Assert.NotNull(GameObject.Find("Story_owen(Clone)"));
            yield return Performance("Training","LiveTraining");
            WeatherPixels();
            File.WriteAllBytes("Logs/TrainingPreview.png",pixels.EncodeToPNG());
            Submit("ChangeActivity");
            Assert.Null(doc.rootVisualElement.Q("LiveTraining"));
            foreach(int drill in new[]{4,5,9})
            {
                Submit("Plan"+drill);
                Assert.NotNull(doc.rootVisualElement.Q("TrainingSet"));
                Assert.True(doc.rootVisualElement.Q<Button>("LiveTraining").enabledInHierarchy);
                Submit("ChangeActivity");
            }
            Submit("Plan2");
            Submit("Rethink");
            Assert.AreEqual(beforeBrowse,PlayerPrefs.GetString(key));
            Submit("TodayOpen");
            Submit("StreetOther");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/BeaReply.png",pixels.EncodeToPNG());
            Submit("StreetDone");
            yield return new WaitForSecondsRealtime(.45f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TimeChange.png",pixels.EncodeToPNG());
            yield return new WaitForSecondsRealtime(1.55f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TimeEvening.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var cafeSave=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(2,cafeSave.week.neighbours.bea.path);
            cafeSave.week.slot=22;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(cafeSave));
            Submit("Academy");
            StringAssert.Contains("Bea",CardTitle());
            Submit("TodayOpen");
            StringAssert.Contains("passing game",doc.rootVisualElement.Q<Button>("StreetJoin").text);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/BeaReturn.png",pixels.EncodeToPNG());
            Submit("StreetJoin");
            Assert.True(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.neighbours.bea.finished);
            Submit("StreetDone"); Submit("ExitAcademy");
            PlayerPrefs.SetString(key,beforeBrowse);
            Submit("Academy");
            Submit("OpenPhone"); Submit("PhoneWallet"); Submit("PhoneStyle");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Lifestyle.png",pixels.EncodeToPNG());
            Submit("ShopBoots"); Submit("ConfirmStyle");
            Submit("Sponsors"); Submit("SignSponsor0");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Sponsor.png",pixels.EncodeToPNG());
            Submit("ShareFee");
            StringAssert.Contains("Quayside Collective",PlayerPrefs.GetString(key));
            Submit("ExitAcademy");
            var styleWeek=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            styleWeek.personality.history="SPTRTT";
            styleWeek.personality.source="Terrace reply";
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=styleWeek}));
            Submit("Academy");
            Submit("PlayerTab");
            Submit("Personality");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Personality.png",pixels.EncodeToPNG());
            Assert.Greater(doc.rootVisualElement.Q<Label>(className:"feed-line").resolvedStyle.width,140f);
            Submit("PersonalityVisit");
            Assert.AreEqual(1,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.personality.visitSeason);
            Submit("ExitAcademy");
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=styleWeek}));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneWallet"); Submit("PhoneStyle"); Submit("Sponsors");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/PersonalitySponsor.png",pixels.EncodeToPNG());
            Submit("SignSponsor0");
            Assert.AreEqual(pack.lifestyle.campaigns[0].fee+styleWeek.personality.Lead(pack.personality).feeBoost,
                JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.lifestyle.agreement.fee);
            Submit("ExitAcademy");
            var scoutWeek=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            scoutWeek.EnableWorld(pack.worldPlayers);
            scoutWeek.seasonsDone=3;
            scoutWeek.pastGames=scoutWeek.played=3*scoutWeek.SeasonGames;
            scoutWeek.slot=scoutWeek.played*21+1;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=scoutWeek}));
            Submit("Academy"); Submit("ClubTab"); Submit("Table"); Submit("ScoutLeague");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/WorldScouting.png",pixels.EncodeToPNG());
            Submit("ScoutOpponent");
            string striker=scoutWeek.ActiveSquads.Player(scoutWeek.Team(scoutWeek.Opponent),9).name;
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(label=>label.text.Contains(striker)));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/WorldSquad.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var abroad=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(scoutWeek));
            abroad.EnableMarket(pack.market);
            abroad.slot=abroad.played*21+15;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=abroad}));
            Submit("Academy"); Submit("Contracts"); Submit("OverseasOffers");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/OverseasOffers.png",pixels.EncodeToPNG());
            Submit("OverseasRelease");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/OverseasReview.png",pixels.EncodeToPNG());
            Submit("SignOverseas"); Submit("ExitAcademy"); Submit("Academy");
            var movedWeek=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreNotEqual("MAS",movedWeek.ClubCountry);
            Assert.AreEqual("MAS",movedWeek.national.country);
            Submit("ClubTab"); Submit("Table");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/OverseasLeague.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var cupWeek=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            cupWeek.PrepareCups(pack.nations);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=cupWeek}));
            Submit("Academy"); Submit("ClubTab"); Submit("Table"); Submit("ClubCups");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/CupDraw.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            cupWeek.domesticCup.field=new[]{cupWeek.Team(0),cupWeek.Team(1)};
            cupWeek.domesticCup.dates=new[]{7};
            cupWeek.slot=7;
            var cupFinal=cupWeek.Kickoff(true,pack.nations);
            cupFinal.finished=true; cupFinal.goals[0]=2; cupFinal.goals[1]=1;
            Assert.True(cupWeek.Complete(cupFinal));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=cupWeek}));
            Submit("Academy");
            yield return new WaitForSecondsRealtime(1.8f);
            WeatherPixels();
            Assert.True(doc.rootVisualElement.Q("Milestone").ClassListContains("ClubCup"));
            File.WriteAllBytes("Logs/CupLift.png",pixels.EncodeToPNG());
            Submit("CupContinue"); Submit("ExitAcademy");
            var busy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            busy.slot=16; busy.energy=100; busy.fatigue=23; busy.sharpness=100;
            busy.recentMinutes.Add(new AcademyWeek.Appearance {day=2,minutes=90});
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=busy}));
            Submit("Academy"); Submit("TodayOpen");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("ManageLoad"));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Rotation.png",pixels.EncodeToPNG());
            Submit("ManageLoad");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("PlayShort"));
            Submit("WeekBack"); Submit("TodayOpen"); Submit("RestFixture"); Submit("ConfirmRest");
            Assert.AreEqual(1,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.unusedGames);
            Submit("ExitAcademy");
            var breakIn=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            breakIn.EnableWorld(pack.worldPlayers);
            breakIn.slot=16; breakIn.reviewed=true; breakIn.selectionMinutes=0;
            breakIn.injuredMember=breakIn.SquadMember(14); breakIn.fitDay=7;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=breakIn}));
            Submit("Academy"); Submit("TodayOpen");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("CareerPlay"));
            Assert.Null(doc.rootVisualElement.Q<Button>("Bench"));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/WingPlace.png",pixels.EncodeToPNG());
            Assert.NotNull(doc.rootVisualElement.Q("AdvanceBar").Q<Button>("CareerPlay"));
            Assert.NotNull(doc.rootVisualElement.Q("AdvanceBar").Q<Button>("CareerSim"));
            Submit("ExitAcademy");
            breakIn.EnableRotation(pack.rotation);
            var audition=breakIn.Kickoff(true,pack.nations);
            audition.completed=10; audition.offMinute=30; audition.finished=true;
            Assert.True(breakIn.Complete(audition,pack.nations));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=breakIn}));
            Submit("Academy"); Submit("CoachDoor");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Breakthrough.png",pixels.EncodeToPNG());
            Submit("ShareCredit");
            Assert.False(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.breakthrough.open);
            Submit("ExitAcademy");
            var trip=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            trip.seasonsDone=1;
            trip.pastGames=trip.played=trip.SeasonGames;
            trip.slot=trip.played*21+1;
            Assert.True(trip.AnswerManager(trip.slot,trip.lifeRevision,true,pack.lifestyle.transfers));
            Assert.True(trip.AcceptDeal(trip.Season,1));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=trip}));
            Submit("Academy"); Submit("ClubTab"); Submit("Journal"); Submit("ClubStory");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/FirstShirt.png",pixels.EncodeToPNG());
            Submit("JourneySponsor"); Submit("SignSponsor0"); Submit("ShareFee"); Submit("ExitAcademy");
            trip=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreEqual(-1,trip.SupporterMemory(trip.journey.firstClub));
            trip.slot+=20;
            Assert.True(trip.SignCampaign(trip.slot,trip.lifeRevision,pack.lifestyle,0));
            Assert.True(trip.FulfilCampaign(trip.slot,trip.lifeRevision,true));
            trip.seasonsDone++;
            trip.played+=trip.SeasonGames;
            trip.pastGames=trip.played;
            trip.slot=trip.played*21+1;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=trip}));
            Submit("Academy"); Submit("ClubTab"); Submit("Journal"); Submit("ClubStory");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/Homecoming.png",pixels.EncodeToPNG());
            Submit("ReturnHome"); Submit("ConfirmHome");
            Assert.AreEqual(trip.journey.firstClub,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.Team(0));
            Submit("ExitAcademy");
            var household=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            household.seasonsDone=3; household.slot=2;
            foreach(var sample in new[]{(0,"Infant"),(2,"Little"),(5,"Junior"),(13,"Teen"),(18,"Grown"),(5,"JuniorSibling")})
            {
                var parent=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(household));
                parent.seasonsDone=4+sample.Item1;
                parent.childYear=parent.Year-sample.Item1;
                parent.homeLife.otherYear=parent.childYear+(sample.Item2.EndsWith("Sibling") ? -1 : 1);
                if(sample.Item1==0) parent.homeLife.otherYear=0;
                parent.city.stories=System.Array.Empty<CityStory>();
                if(sample.Item1==13) parent.homeLife.conflict=AcademyWeek.ChildContact;
                PlayerPrefs.SetInt(motion,0);
                PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=parent}));
                string beforeFamily=PlayerPrefs.GetString(key);
                Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhonePersonal");
                var relative=GameObject.Find("Story_"+sample.Item2+"(Clone)");
                Assert.NotNull(relative,sample.Item2);
                var face=relative.GetComponentInChildren<SkinnedMeshRenderer>();
                int lips=Enumerable.Range(0,face.sharedMesh.blendShapeCount).Single(i=>
                    face.sharedMesh.GetBlendShapeName(i).Split('.').Last()=="Open");
                bool recordFamily=System.Environment.GetEnvironmentVariable("TOUCHLINE_FAMILY_CLIP")=="1"
                    && (sample.Item1==0 || sample.Item1==13);
                float entrance=Time.realtimeSinceStartup;
                for(int i=0;i<(recordFamily ? 64 : 11);i++)
                {
                    while(Time.realtimeSinceStartup-entrance<(i+1)*.05f) yield return null;
                    if(recordFamily)
                    {
                        WeatherPixels();
                        File.WriteAllBytes($"Logs/{sample.Item2}Shot{i:00}.png",pixels.EncodeToPNG());
                    }
                    if(i==10 && sample.Item1>=pack.familyLife.schoolAge)
                        Assert.Greater(face.GetBlendShapeWeight(lips),0);
                }
                if(sample.Item1<pack.familyLife.schoolAge) Assert.Zero(face.GetBlendShapeWeight(lips));
                if(recordFamily) Assert.False(GameObject.Find("Portrait camera").GetComponent<Camera>().enabled);
                WeatherPixels();
                File.WriteAllBytes("Logs/Family"+sample.Item2+".png",pixels.EncodeToPNG());
                Assert.AreEqual(beforeFamily,PlayerPrefs.GetString(key));
                if(sample.Item1==0)
                {
                    Submit("PromiseEvening"); Submit("KeepEvening"); Submit("ExitAcademy");
                    var keepsake=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
                    Assert.AreEqual(AcademyWeek.ChildContact,keepsake.week.letters.Single().person);
                    StringAssert.Contains("dragon",keepsake.week.letters.Single().origin);
                    keepsake.week.slot=44;
                    PlayerPrefs.SetString(key,JsonUtility.ToJson(keepsake));
                    Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneLetterHome");
                    Assert.NotNull(GameObject.Find("Story_Infant(Clone)"));
                    Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("handprint")));
                    yield return new WaitForSecondsRealtime(.5f);
                    WeatherPixels();
                    File.WriteAllBytes("Logs/FamilyKeepsake.png",pixels.EncodeToPNG());
                }
                Submit("ExitAcademy");
                yield return null;
                Assert.True(relative==null);
            }
            household.city.stories=new[]{new CityStory {person="mei",decisions=new[]{Connection.Meet,Connection.Date,
                Connection.Cooperate,Connection.Couple,Connection.Marry}}};
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(household)+"}");
            PlayerPrefs.SetInt(motion,0);
            var originalHousehold=PlayerPrefs.GetString(key);
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhonePersonal");
            Assert.True(doc.rootVisualElement.Q("Conversation").ClassListContains("reaction-Warm"));
            Assert.NotNull(doc.rootVisualElement.Q("SpeakerArt"));
            Assert.NotNull(GameObject.Find("Street07(Clone)"));
            var speaker=GameObject.Find("Story_mei(Clone)").GetComponentInChildren<SkinnedMeshRenderer>();
            int mouth=Enumerable.Range(0,speaker.sharedMesh.blendShapeCount).Single(i=>
                speaker.sharedMesh.GetBlendShapeName(i).Split('.').Last()=="Open");
            float talking=0;
            var shot=GameObject.Find("Portrait camera").GetComponent<Camera>();
            float wide=shot.orthographicSize;
            Assert.True(doc.rootVisualElement.Q<Button>("PromiseEvening").enabledInHierarchy);
            // Capture the actual reaction, including the final held frame, at 20 samples per second.
            bool export=System.Environment.GetEnvironmentVariable("TOUCHLINE_CONVERSATION_CLIP")=="1";
            float started=Time.realtimeSinceStartup;
            for(int frame=0;frame<64;frame++)
            {
                while(Time.realtimeSinceStartup-started<(frame+1)*.05f) yield return null;
                talking=Mathf.Max(talking,speaker.GetBlendShapeWeight(mouth));
                if(!export && frame!=18) continue;
                WeatherPixels();
                var png=pixels.EncodeToPNG();
                if(export) File.WriteAllBytes($"Logs/EveningShot{frame:00}.png",png);
                if(frame==18) File.WriteAllBytes("Logs/FamilyEvening.png",png);
            }
            Assert.Greater(talking,20,"Guest should speak during the opening line");
            Assert.AreEqual(0,speaker.GetBlendShapeWeight(mouth));
            Assert.False(shot.enabled,"The reaction camera must stop when the pose settles");
            Assert.Less(shot.orthographicSize,wide);
            Assert.AreEqual(originalHousehold,PlayerPrefs.GetString(key));
            Submit("PromiseEvening");
            yield return null;
            Assert.True(speaker==null,"Opening the confirmation should destroy the original guest");
            Assert.NotNull(GameObject.Find("Story_mei(Clone)"));
            Submit("ExitAcademy");
            yield return null;
            Assert.Null(GameObject.Find("Conversation guest"));
            Submit("Academy");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("TodayPersonal"));
            StringAssert.StartsWith("Time with ",CardTitle());
            Submit("OpenPhone");
            Assert.AreEqual("QuickPersonal",doc.rootVisualElement.Q<Button>(className:"mail-row").name);
            Submit("PhoneClose");
            Submit("TodayOpen");
            Submit("KeepEvening"); Submit("ExitAcademy");
            var letterSave=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual("mei",letterSave.week.letters.Single().person);
            letterSave.week.slot=44;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(letterSave));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneLetterHome");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/HomeLetter.png",pixels.EncodeToPNG());
            Submit("LetterFirst"); Submit("ExitAcademy");
            letterSave=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(44,letterSave.week.slot);
            Assert.AreEqual(1,letterSave.week.letters.Single().reply);
            letterSave.week.seasonsDone++;
            letterSave.week.slot=107;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(letterSave));
            Submit("Academy"); Submit("MailHome");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/HomeReturn.png",pixels.EncodeToPNG());
            Submit("LetterBook"); Submit("LetterDone"); Submit("ExitAcademy");
            letterSave=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(108,letterSave.week.slot);
            Assert.True(letterSave.week.letters.Single().Finished);
            var crisis=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(household));
            crisis.crises.home="mei";
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(crisis)+"}");
            Submit("Academy");
            Assert.AreEqual("The empty chair",CardTitle());
            Submit("TodayOpen");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/EmptyChair.png",pixels.EncodeToPNG());
            Submit("Pledge0"); Submit("ExitAcademy");
            Assert.AreEqual("arc.home",JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.pledgeId);
            crisis.chapters.Add(new CareerChapter {id="arc.home",season=crisis.Season,kept=false,
                choice="Keep a dinner free",club=crisis.Team(0),title="The empty chair"});
            crisis.seasonsDone++;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(crisis)+"}");
            Submit("Academy"); Submit("TurningPoint");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/SecondPlace.png",pixels.EncodeToPNG());
            Submit("DeclinePledge"); Submit("ExitAcademy");
            Assert.False(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.HasPledge);
            household.childYear=household.Year-1;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(household)+"}");
            Submit("Academy"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneFamily");
            Submit("SecondChild"); Submit("SiblingAdopt"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneFamily");
            Submit("ChooseSibling");
            Submit("ExitAcademy"); Submit("Academy"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneFamily");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("Academy intake 2045")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/SuccessorChoice.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var succession=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            succession.week.slot=18;
            succession.lookV1="112211334";
            succession.recordedLookV1="000000000";
            succession.recordedAge=16;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(succession));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneFamily");
            Submit("Retire");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/RetirementPreview.png",pixels.EncodeToPNG());
            Submit("ReviewSuccessor"); Submit("ChooseSibling"); Submit("ExitAcademy");
            succession=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual(2044,succession.week.NextYear);
            Assert.True(succession.week.BeginHandover(18));
            PlayerPrefs.SetString(key,JsonUtility.ToJson(succession));
            Submit("Academy");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("PlayFarewell"));
            yield return new WaitForSecondsRealtime(.6f);
            WeatherPixels();
            File.WriteAllBytes("Logs/LastRun.png",pixels.EncodeToPNG());
            Submit("AllSummers"); Submit("Intake");
            Submit("Identity");
            Assert.AreEqual("",doc.rootVisualElement.Q<TextField>("DisplayName").value);
            Assert.True(doc.rootVisualElement.Q<Button>("PreferredFoot").enabledSelf);
            Submit("CancelIdentity");
            Submit("Appearance"); Submit("FamilyLook"); Submit("SaveLook");
            var heir=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            Assert.AreEqual("112000034",heir.lookV1);
            Assert.AreEqual("112211334",heir.parentLookV1);
            Assert.AreEqual("000000000",heir.parentFilmLookV1);
            Assert.AreEqual(16,heir.parentFilmAge);
            Submit("StartAsia"); Submit("StartMAS");
            Submit("Offer0"); Submit("SignClub"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneFamily");
            Assert.Null(doc.rootVisualElement.Q<Button>("ChooseSibling"));
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("adopted sibling   /   Age 15")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/SiblingRecord.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            var qualified=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            qualified.trust=20;
            qualified.lifestyle.jobs=pack.lifestyle.partnershipJobs;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(qualified)+"}");
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneWallet"); Submit("PhoneStyle"); Submit("Partners");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/SponsorOffers.png",pixels.EncodeToPNG());
            Submit("ReviewPartner0"); Submit("StretchTerms"); Submit("StretchTerms"); Submit("DeclinePartner"); Submit("ReviewPartner1"); Submit("ConfirmPartner");
            Submit("ExitAcademy"); Submit("Academy"); Submit("OpenPhone"); Submit("PhoneWallet"); Submit("PhoneContract");
            Submit("PartnerJobs");
            Assert.Null(doc.rootVisualElement.Q<Button>("SignSponsor0"));
            Assert.NotNull(doc.rootVisualElement.Q<Button>("SignSponsor1"));
            Submit("ExitAcademy");
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(life)+"}");
            Submit("Academy");
            string beforeMap=PlayerPrefs.GetString(key);
            Submit("CityMap");
            yield return new WaitForSecondsRealtime(.5f);
            var viewport=doc.rootVisualElement.Q("CityViewport");
            Submit("OpenPhone");
            yield return new WaitForSecondsRealtime(.5f);
            var handset=doc.rootVisualElement.Q("CareerPhone");
            Assert.NotNull(handset);
            var apps=handset.Query<Button>(className:"phone-app").ToList();
            Assert.AreEqual(9,apps.Count);
            Assert.NotNull(handset.Q<Button>("PhoneSocial"));
            foreach(var app in apps) Assert.GreaterOrEqual(app.worldBound.height,44);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/CareerPhone.png",pixels.EncodeToPNG());
            foreach(var app in apps)
            {
                Submit(app.name);
                Assert.AreEqual(app.name.Substring(5),handset.Q<Label>(className:"phone-title").text);
                Submit("PhoneBack");
            }
            Submit("PhoneClose");
            Assert.IsNull(doc.rootVisualElement.Q("CareerPhone"));
            yield return new WaitForSecondsRealtime(.4f);
            Assert.AreSame(viewport,doc.rootVisualElement.Q("CityViewport"));
            Assert.AreEqual(beforeMap,PlayerPrefs.GetString(key));
            var places=viewport.Query<Button>(className:"landmark").ToList();
            Assert.AreEqual(7,places.Count);
            foreach(var pin in places)
            {
                Assert.GreaterOrEqual(pin.worldBound.height,43f);
                foreach(var other in places)
                    if(pin!=other) Assert.False(pin.worldBound.Overlaps(other.worldBound));
            }
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/ExploreCity.png",pixels.EncodeToPNG());
            var stadium=viewport.Q<Button>("VisitStadium");
            float initialX=stadium.worldBound.x;
            Submit("ZoomIn");
            yield return new WaitForSecondsRealtime(.3f);
            Assert.AreNotEqual(initialX,stadium.worldBound.x);
            Submit("ZoomOut");
            foreach(var district in System.Enum.GetNames(typeof(District)))
            {
                Submit("Visit"+district);
                Assert.NotNull(doc.rootVisualElement.Q("Interior").Q<Button>(className:"landmark"));
                Submit("BackToCity");
            }
            Submit("VisitMarket");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/ExploreShop.png",pixels.EncodeToPNG());
            Submit("TouchMapShop"); Submit("CityMap");
            Assert.AreEqual(beforeMap,PlayerPrefs.GetString(key));
            Submit("CityGuide"); Submit("PinStadium");
            yield return new WaitForSecondsRealtime(.5f);
            var pins=doc.rootVisualElement.Query<Button>(className:"map-pin").ToList();
            Assert.AreEqual(7,pins.Count);
            foreach(var a in pins)
            {
                Assert.GreaterOrEqual(a.worldBound.height,43f);
                foreach(var b in pins)
                    if(a!=b) Assert.False(a.worldBound.Overlaps(b.worldBound),a.name+" overlaps "+b.name);
            }
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/GlasswaterMap.png",pixels.EncodeToPNG());
            var views=new System.Collections.Generic.HashSet<Rect>();
            foreach(var district in System.Enum.GetNames(typeof(District)))
            {
                Submit("Pin"+district);
                var scene=doc.rootVisualElement.Q<Image>("VenueScene");
                Assert.NotNull(scene.image,district);
                Assert.True(views.Add(scene.uv),district);
                Submit("VenueTalk");
                Assert.AreEqual(scene.uv,doc.rootVisualElement.Q<Image>("VenueScene").uv);
                Assert.NotNull(doc.rootVisualElement.Q<Button>("VenueFollow"));
                if(district=="Cafe")
                {
                    yield return new WaitForSecondsRealtime(.5f);
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                    pixels.Apply();
                    RenderTexture.active=previous;
                    File.WriteAllBytes("Logs/VenueCafe.png",pixels.EncodeToPNG());
                }
                Submit("VenueBack");
                Assert.AreEqual(scene.uv,doc.rootVisualElement.Q<Image>("VenueScene").uv);
            }
            Assert.AreEqual(beforeMap,PlayerPrefs.GetString(key));
            Submit("OpenPhone"); Submit("PhoneMessages");
            yield return new WaitForSecondsRealtime(.4f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/PhoneMessages.png",pixels.EncodeToPNG());
            Submit("PhoneOuting");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("LifeRoute0"));
            Submit("CityMap"); Submit("CityGuide");
            Submit("PinStation"); Submit("MapOuting"); Submit("CityMap"); Submit("CityGuide");
            Submit("PinMarket"); Submit("MapShop"); Submit("CityMap"); Submit("CityGuide");
            Submit("PinHome"); Submit("MapSession0"); Submit("Rethink"); Submit("CityMap"); Submit("CityGuide");
            Submit("PinGround"); Submit("MapSession3"); Submit("Rethink"); Submit("CityMap"); Submit("CityGuide");
            Submit("PinPier"); Submit("MapSession1"); Submit("Rethink"); Submit("CityMap"); Submit("CityGuide");
            Submit("PinCafe");
            Assert.Null(doc.rootVisualElement.Q<Button>("MapSession12"));
            Assert.AreEqual(beforeMap,PlayerPrefs.GetString(key));
            Submit("Today"); Submit("OffPitch");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/PersonalLife.png",pixels.EncodeToPNG());
            Submit("LifeBudget"); Submit("ReviewTravelPass"); Submit("ConfirmLife");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/Budget.png",pixels.EncodeToPNG());
            Submit("BudgetEvent"); Submit("LifeRoute0"); Submit("ExitAcademy"); Submit("Academy");
            Submit("ClubTab"); Submit("Journal");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("OFF THE PITCH")));
            Submit("ExitAcademy");
            var star=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            star.slot=22; star.played=1; star.trust=2; star.offerSeed=872101;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=star}));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneOuting");
            yield return new WaitForSecondsRealtime(.5f);
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("FIRST AUTOGRAPH")));
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/FirstAutograph.png",pixels.EncodeToPNG());
            Submit("LifeRoute0"); Submit("ExitAcademy");
            Assert.True(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.lifeSeen.Contains("fame.ink"));
            var returning=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key));
            returning.week.slot=64;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(returning));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneOuting");
            yield return new WaitForSecondsRealtime(.5f);
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("THE SHIRT RETURNS")));
            WeatherPixels();
            File.WriteAllBytes("Logs/ShirtReturns.png",pixels.EncodeToPNG());
            Submit("LifeRoute0"); Submit("ExitAcademy");
            var fans=JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week;
            Assert.AreEqual(2,fans.LocalFanLift);
            var friendly=FullMatch.Start(872101);
            friendly.squad[0].team=fans.Team(0);
            friendly.squad[11].team="Visitors";
            var crowd=CrowdProfile.For(fans,friendly);
            var original=CrowdProfile.For(returning.week,friendly);
            Assert.AreEqual(original.attendance+original.capacity*2/100,crowd.attendance);
            friendly.awayFixture=true;
            Assert.AreEqual(CrowdProfile.For(returning.week,friendly).attendance,CrowdProfile.For(fans,friendly).attendance);
            var rainy=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(life));
            rainy.slot=1; rainy.offerSeed=872103;
            PlayerPrefs.SetInt(motion,0);
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(rainy)+"}");
            Submit("Academy"); Submit("CityMap");
            string rainSave=PlayerPrefs.GetString(key);
            yield return new WaitForSecondsRealtime(.5f);
            Assert.AreEqual("Showers",doc.rootVisualElement.Q<Label>(className:"forecast").text);
            Assert.NotNull(doc.rootVisualElement.Q("Atmosphere"));
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/GlasswaterRain.png",pixels.EncodeToPNG());
            Color[] WeatherPixels()
            {
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply();
                RenderTexture.active=previous;
                return pixels.GetPixels(100,1080,520,250);
            }
            var moving=WeatherPixels();
            yield return new WaitForSecondsRealtime(.35f);
            Assert.False(moving.SequenceEqual(WeatherPixels()),"Rain did not move");
            PlayerPrefs.SetInt(motion,1);
            Submit("CityMap");
            yield return new WaitForSecondsRealtime(.5f);
            var still=WeatherPixels();
            yield return new WaitForSecondsRealtime(.35f);
            Assert.True(still.SequenceEqual(WeatherPixels()),"Reduced motion changed the weather frame");
            Assert.AreEqual("Showers",doc.rootVisualElement.Q<Label>(className:"forecast").text);
            PlayerPrefs.SetInt(motion,0);
            var surprise=new GlasswaterGuide(rainy,pack,JsonUtility.FromJson<CityPack>(
                Resources.Load<TextAsset>("Glasswater/AfterHours").text)).encounter;
            Assert.NotNull(surprise);
            Submit("Visit"+surprise.area); Submit("TouchStreetMeet");
            yield return new WaitForSecondsRealtime(.4f);
            WeatherPixels();
            File.WriteAllBytes("Logs/GlasswaterChance.png",pixels.EncodeToPNG());
            Submit("StreetLeave");
            Assert.AreEqual(rainSave,PlayerPrefs.GetString(key));
            PlayerPrefs.SetInt(motion,1);
            Submit("StreetMeet");
            Assert.NotNull(GameObject.Find("Conversation guest"));
            Assert.True(doc.rootVisualElement.Q("Conversation").ClassListContains("still"));
            yield return new WaitForSecondsRealtime(.5f);
            var fixedPose=WeatherPixels();
            yield return new WaitForSecondsRealtime(.35f);
            Assert.True(fixedPose.SequenceEqual(WeatherPixels()),"Reduced motion changed the conversation frame");
            Assert.False(GameObject.Find("Portrait camera").GetComponent<Camera>().enabled);
            Assert.AreEqual(rainSave,PlayerPrefs.GetString(key));
            PlayerPrefs.SetInt(motion,0);
            Assert.NotNull(doc.rootVisualElement.Q<Button>("StreetOther"));
            Submit("StreetJoin");
            yield return new WaitForSecondsRealtime(.6f);
            WeatherPixels();
            File.WriteAllBytes("Logs/StreetResponse.png",pixels.EncodeToPNG());
            Submit("StreetDone");
            Assert.AreNotEqual(rainSave,PlayerPrefs.GetString(key));
            Submit("ExitAcademy");
            life.slot=2;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(life)+"}");
            Submit("Academy"); Submit("CityMap"); Submit("CityGuide"); Submit("PinCafe");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/LocalSupper.png",pixels.EncodeToPNG());
            Submit("OpenPhone"); Submit("PhoneCalendar");
            Submit("PhoneNow");
            Assert.NotNull(doc.rootVisualElement.Q("Interior"));
            Submit("LocalEvent"); Submit("Rethink"); Submit("CityMap"); Submit("CityGuide"); Submit("PinCafe");
            Submit("MapSession12"); Submit("Book"); Submit("ClubTab"); Submit("Journal");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("Family  3")));
            Submit("ExitAcademy");
            life.slot=17; life.played=1; life.lastScored=1;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(life)+"}");
            Submit("Academy"); Submit("CityMap");
            yield return new WaitForSecondsRealtime(.5f);
            Assert.NotNull(doc.rootVisualElement.Q<Image>("VisitorPortrait").image);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/GlasswaterVisitor.png",pixels.EncodeToPNG());
            Submit("CityGuide");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/CityEveningMap.png",pixels.EncodeToPNG());
            Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneEvening");
            Submit("CareerCity"); Submit("DeclineEvent");
            Submit("OpenPhone"); Submit("PhoneMessages");
            Assert.Null(doc.rootVisualElement.Q<Button>("PhoneEvening"));
            Submit("PhoneClose"); Submit("CityMap"); Submit("CityGuide"); Submit("PinStadium");
            Assert.Null(doc.rootVisualElement.Q<Button>("CareerCity"));
            Submit("ExitAcademy");
            life.played=0; life.lastScored=0;
            life.slot=16;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(life)+"}");
            Submit("Academy");
            StringAssert.StartsWith("Facing ",CardTitle());
            Assert.Null(doc.rootVisualElement.Q<Button>("TodayNext"));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TodayFixture.png",pixels.EncodeToPNG());
            Submit("TodayOpen");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("BackToCity"));
            Submit("CityMap"); Submit("CityGuide"); Submit("PinHome");
            Assert.Null(doc.rootVisualElement.Q<Button>("MapSession0"));
            Submit("MapKickoff");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("CareerPlay"));
            Submit("ExitAcademy");
            week.journal.AddRange(new[]{"court0","court1"});
            week.slot=1;
            Assert.True(week.Visit(1,pack.events.First(e=>e.id=="court2")));
            week.slot=4;
            Assert.True(week.Book(4,13));
            week.slot=16;
            var debut=week.Kickoff(true);
            debut.finished=true; debut.completed=5; debut.userPasses=7; debut.goals[0]=1;
            debut.highlights[0]="68'  Saved"; debut.eventCount=1;
            Assert.True(week.Complete(debut));
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(week)+"}");
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneNews");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/FootballNews.png",pixels.EncodeToPNG());
            Assert.NotNull(doc.rootVisualElement.Q("NewsStats"));
            Assert.AreEqual(week.media.Latest.Fan,doc.rootVisualElement.Q<Label>(className:"fan-line").text);
            var readOnlyNews=PlayerPrefs.GetString(key);
            Submit("PhoneDiscuss");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("@RowSeven")));
            Submit("PhoneBack");
            Assert.AreEqual(readOnlyNews,PlayerPrefs.GetString(key));
            Submit("PhoneReporter");
            Assert.NotNull(doc.rootVisualElement.Q("PressMic"));
            Assert.NotNull(doc.rootVisualElement.Q<Button>("PressChallenge"));
            yield return Performance("Interview","PressCreate");
            WeatherPixels();
            File.WriteAllBytes("Logs/PressRoom.png",pixels.EncodeToPNG());
            File.WriteAllBytes("Logs/PressRival.png",pixels.EncodeToPNG());
            Submit("PressCreate"); Submit("ExitAcademy"); Submit("Academy");
            Assert.Null(doc.rootVisualElement.Q<Button>("MediaRequest"));
            Submit("OpenPhone"); Submit("PhoneSocial");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("next appearance")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/FanFeed.png",pixels.EncodeToPNG());
            var readOnlyFeed=PlayerPrefs.GetString(key);
            Submit("PhoneThread0");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/PostDiscussion.png",pixels.EncodeToPNG());
            Submit("PhoneBack"); Submit("PhoneCircleTab");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("Adi Lim")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/InnerCircle.png",pixels.EncodeToPNG());
            Submit("PhoneSocialTab");
            Assert.AreEqual(readOnlyFeed,PlayerPrefs.GetString(key));
            Submit("PhoneThread0"); Submit("PhoneReply"); Submit("ReplyChallenge");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TerraceDraft.png",pixels.EncodeToPNG());
            Submit("PhoneBack");
            Assert.AreEqual(readOnlyFeed,PlayerPrefs.GetString(key));
            Submit("PhoneReply"); Submit("ReplySupport"); Submit("ReplyConfirm");
            Assert.Null(doc.rootVisualElement.Q<Button>("PhoneReply"));
            Submit("PhoneBack"); Submit("PhoneCircleTab");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("having my back")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TerracePrivate.png",pixels.EncodeToPNG());
            Submit("PhoneClose"); Submit("ExitAcademy"); Submit("Academy");
            Submit("OpenPhone"); Submit("PhoneSocial"); Submit("PhoneThread0");
            Assert.Null(doc.rootVisualElement.Q<Button>("PhoneReply"));
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("@StandThree")));
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TerracePosted.png",pixels.EncodeToPNG());
            Submit("PhoneClose"); Submit("ExitAcademy");
            PlayerPrefs.SetString(key,readOnlyFeed);
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneClub"); Submit("PhoneSquad"); Submit("OfficeTalk");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/ManagerOffice.png",pixels.EncodeToPNG());
            Assert.NotNull(doc.rootVisualElement.Q<Button>("OfficeMove"));
            Submit("OfficeInside"); Submit("ExitAcademy");
            Assert.True(JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.room.officePlan);
            var conflict=JsonUtility.FromJson<MemorySave>(readOnlyFeed);
            conflict.week.personality.history="RRR";
            PlayerPrefs.SetString(key,JsonUtility.ToJson(conflict));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneClub"); Submit("PhoneSquad");
            StringAssert.Contains(conflict.week.RoomTerms(pack).passTarget+" passes",doc.rootVisualElement.Q<Button>("RoomCompete").text);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/PersonalitySquad.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            PlayerPrefs.SetString(key,readOnlyFeed);
            Submit("Academy"); Submit("OpenPhone");
            Submit("PhoneClose"); Submit("OpenPhone"); Submit("PhoneClub"); Submit("PhoneSquad");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/SquadLife.png",pixels.EncodeToPNG());
            Submit("RoomTogether"); Submit("ExitAcademy"); Submit("Academy");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("TodaySquad"));
            Submit("TeamTalk");
            yield return Performance("Lockers","TalkTrain");
            for(int frame=0;frame<10;frame++) yield return null;
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            Assert.NotNull(GameObject.Find("Story_owen(Clone)"));
            File.WriteAllBytes("Logs/DressingRoom.png",pixels.EncodeToPNG());
            Submit("TalkTrain"); Submit("ExitAcademy"); Submit("Academy");
            Assert.Null(doc.rootVisualElement.Q<Button>("TeamTalk"));
            Submit("ClubTab"); Submit("Journal"); Submit("TalkHints"); Submit("Routes"); Submit("StoryHints");
            Submit("ClubTab"); Submit("Journal"); Submit("MatchMemories");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/MatchMemories.png",pixels.EncodeToPNG());
            Submit("ExitAcademy");
            week.slot=22;
            week.energy=100;
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(week)+"}");
            Submit("Academy"); Submit("ClubInvite");
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/ClubInvite.png",pixels.EncodeToPNG());
            Submit("ClubDrill13"); Submit("ExitAcademy"); Submit("Academy");
            Assert.Null(doc.rootVisualElement.Q<Button>("ClubInvite"));
            Submit("ClubTab"); Submit("Journal");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("Last club session")));
            Submit("ExitAcademy");
            week.talks.Clear();
            week.played=week.SeasonGames/2;
            week.slot=week.played*21;
            week.coachScore=70;
            var fit=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            fit.personality.history=new string(fit.ManagerPreference(pack.personality).code[0],3);
            PlayerPrefs.SetString(key,JsonUtility.ToJson(new MemorySave {week=fit}));
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneNews"); Submit("PhoneRumour1"); Submit("MeetManager");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/PersonalityManager.png",pixels.EncodeToPNG());
            Submit("PromiseStay");
            Assert.AreEqual(fit.ManagerTerms(pack).keptTrust,JsonUtility.FromJson<MemorySave>(PlayerPrefs.GetString(key)).week.saga.terms.keptTrust);
            Submit("ExitAcademy");
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(week)+"}");
            Submit("Academy"); Submit("OpenPhone"); Submit("PhoneNews");
            var rumour=doc.rootVisualElement.Q<Button>("PhoneRumour1");
            StringAssert.Contains(week.Choices()[1].club,rumour.text);
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/TransferWindow.png",pixels.EncodeToPNG());
            Submit("PhoneRumour1");
            Submit("MeetManager");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/ManagerMeeting.png",pixels.EncodeToPNG());
            Submit("LaterManager"); Submit("MeetManager"); Submit("SeekBid");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/RivalBid.png",pixels.EncodeToPNG());
            var priorBid=PlayerPrefs.GetString(key);
            var rivalOffer=JsonUtility.FromJson<MemorySave>(priorBid).week.Choices()[3];
            StringAssert.Contains((AcademyWeek.Allowance+rivalOffer.bonus)+" CR / week",
                doc.rootVisualElement.Q<Button>("Contract3").Q<Label>(className:"deal-terms").text);
            Submit("Contract3");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/BidReview.png",pixels.EncodeToPNG());
            Submit("CompareDeals");
            Assert.AreEqual(priorBid,PlayerPrefs.GetString(key));
            Submit("ClubTab"); Submit("ClubOffers");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("Contract3"));
            Submit("ExitAcademy"); Submit("Academy");
            Submit("OpenPhone"); Submit("PhoneMessages"); Submit("PhoneBid");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("Contract3"));
            Submit("WeekBack"); Submit("OpenPhone"); Submit("PhonePeople"); Submit("PhoneAgent");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/PersonalAgent.png",pixels.EncodeToPNG());
            Submit("AgentDeals"); Submit("Contract0"); Submit("AskAgent"); Submit("CancelCounter");
            Submit("Contract0"); Submit("AskAgent");
            yield return new WaitForSecondsRealtime(.5f);
            WeatherPixels();
            File.WriteAllBytes("Logs/AgentCounter.png",pixels.EncodeToPNG());
            Submit("SendCounter"); Submit("ExitAcademy"); Submit("Academy"); Submit("Contracts");
            Submit("Contract0");
            Assert.Null(doc.rootVisualElement.Q<Button>("AskAgent"));
            Submit("CompareDeals");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("Contract1"));
            Submit("WeekBack"); Submit("Contracts");
            for(int frame=0;frame<10;frame++) yield return null;
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/Contracts.png",pixels.EncodeToPNG());
            foreach(string id in new[]{"Contract0","Contract1","Contract2"})
            {
                var button=doc.rootVisualElement.Q<Button>(id);
                var crest=button.Q<VisualElement>(className:"club-crest");
                Assert.Less(crest.worldBound.xMax,button.worldBound.xMin+button.worldBound.width/4,
                    id+" crest overlaps the button label");
            }
            Submit("Contract1"); Submit("AcceptDeal");
            Assert.Null(doc.rootVisualElement.Q<Button>("ClubGoodbye"),"A pending transfer is not a registration");
            Assert.Null(doc.rootVisualElement.Q<Button>("Contracts"));
            Submit("OpenPhone"); Submit("PhoneNews");
            Assert.Null(doc.rootVisualElement.Q<Button>("PhoneRumour1"));
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("AGREEMENT")));
            Submit("PhoneClose");
            Submit("ExitAcademy");
            var rival=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(week));
            rival.seasonsDone=1;
            rival.city.TeamConnection("malik",true);
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(rival)+"}");
            Submit("Academy"); Submit("TurningPoint");
            Assert.True(doc.rootVisualElement.Q<Button>("Pledge0").text.Contains("truce"));
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/ShirtContest.png",pixels.EncodeToPNG());
            Submit("Pledge0"); Submit("ExitAcademy"); Submit("Academy");
            Assert.True(doc.rootVisualElement.Query<Label>().ToList().Any(l=>l.text.Contains("Offer a truce")));
            Submit("ExitAcademy");
            week.played=0;
            week.seasonsDone=16; week.slot=18; week.childYear=week.Year-11;
            Assert.True(week.BeginHandover(week.slot));
            Assert.True(week.AdvanceHandover(week.Year));
            PlayerPrefs.SetString(key,"{\"week\":"+JsonUtility.ToJson(week)+"}");
            Submit("Academy"); Submit("NextSummer");
            Submit("ExitAcademy"); Submit("Academy");
            Submit("AllSummers");
            for(int frame=0;frame<10;frame++) yield return null;
            yield return new WaitForSecondsRealtime(.5f);
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/Summer.png",pixels.EncodeToPNG());
            Submit("Intake");
            Assert.NotNull(doc.rootVisualElement.Q<Button>("StartAsia"));
        }
        finally
        {
            if(prior=="") PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,prior);
            if(priorMotion<0) PlayerPrefs.DeleteKey(motion); else PlayerPrefs.SetInt(motion,priorMotion);
            PlayerPrefs.Save();
            RenderTexture.active = previous;
            panel.targetTexture = before;
            target.Release();
            Object.Destroy(target);
            Object.Destroy(pixels);
        }
#endif
    }
}
