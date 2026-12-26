using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Touchline.Presentation;
using Touchline.Domain;

public class FixtureTests
{
    [UnityTest, Explicit("Use scripts/unity.sh MatchCapture with graphics")]
    public IEnumerator RenderFixture()
    {
        const string motionKey="Touchline.Menu.ReduceMotion";
        int priorMotion=PlayerPrefs.GetInt(motionKey,-1);
        PlayerPrefs.SetInt(motionKey,0);
        yield return SceneManager.LoadSceneAsync("InteractiveMoment3D");
#if UNITY_EDITOR
        var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
        host.ManualPlayback=true;
        var doc=Object.FindAnyObjectByType<UIDocument>();
        var root=doc.rootVisualElement;
        var panel=doc.panelSettings;
        var old=panel.targetTexture;
        var dt=Time.captureDeltaTime;
        var rt=new RenderTexture(780,1688,24);
        var pixels=new Texture2D(780,1688,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        const string key="Touchline.Fixture.1";
        var saved=PlayerPrefs.GetString(key,"");
        const string active="Touchline.Exhibition.Active.v1";
        var priorActive=PlayerPrefs.GetString(active,"");
        const string choice="Touchline.Celebration.v1";
        var savedChoice=PlayerPrefs.GetInt(choice,-2);
        var goalsMovie=System.Environment.GetEnvironmentVariable("TOUCHLINE_GOAL_MOVIE")=="1";
        if(goalsMovie) Directory.CreateDirectory("Logs/Goals");
        var oldLook=PlayerPrefs.GetString(FootballerLook.SaveKey,null);
        bool hadLook=PlayerPrefs.HasKey(FootballerLook.SaveKey);
        const string seen="Touchline.Review.1.seen", flagged="Touchline.Review.1.flag";
        int priorSeen=PlayerPrefs.GetInt(seen,-1),priorFlagged=PlayerPrefs.GetInt(flagged,-1);
        void Tap(string name)
        {
            var b=root.Q<Button>(name);
            Assert.IsNotNull(b,name);
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=b; b.SendEvent(e);
        }
        bool movie=System.Environment.GetEnvironmentVariable("TOUCHLINE_MOTION_MOVIE")=="1";
        int frameNumber=0;
        if(movie) Directory.CreateDirectory("Logs/Motion");
        IEnumerator Frame(string file,int wait=8)
        {
            for(int i=0;i<wait;i++) yield return null;
            RenderTexture.active=rt;
            pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
            pixels.Apply();
            RenderTexture.active=previous;
            File.WriteAllBytes("Logs/"+file+".png",pixels.EncodeToPNG());
        }
        try
        {
            PlayerPrefs.DeleteKey(FootballerLook.SaveKey);
            Time.captureDeltaTime=1f/60;
            rt.Create(); panel.targetTexture=rt;
            PlayerPrefs.DeleteKey(seen); PlayerPrefs.DeleteKey(flagged);
            Tap("Penalty"); Tap("PauseFixture"); Tap("Lobby");
            yield return Frame("Centre");
            Tap("Studio");
            yield return Frame("Player07");
            Tap("Turn"); yield return Frame("Profile07");
            Tap("Turn"); Tap("Turn"); Tap("Turn");
            var facial=GameObject.Find("Footballer 3").GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.IsNotNull(facial);
            Assert.AreEqual(14,facial.sharedMesh.blendShapeCount);
            string[] expressions={"BlinkL","BlinkR","Raise","Knit","Smile","Frown","Open"};

            float Weight(string part)
            {
                for(int i=0;i<facial.sharedMesh.blendShapeCount;i++)
                    if(facial.sharedMesh.GetBlendShapeName(i).EndsWith(part)) return facial.GetBlendShapeWeight(i);
                Assert.Fail("Missing facial channel "+part);
                return -1;
            }
            foreach(string keyName in expressions) Assert.AreEqual(0,Weight(keyName));
            foreach(var item in new[]{("Focus","Knit"),("Smile","Smile"),("Surprise","Open"),
                                      ("Frustration","Frown"),("Wink","BlinkL"),("Neutral","")})
            {
                Tap("Expression");
                for(int i=0;i<5;i++) host.MatchTick();
                if(item.Item1=="Focus") Assert.That(Weight("Knit"),Is.InRange(40f,60f));
                for(int i=5;i<22;i++) host.MatchTick();
                if(item.Item2!="") Assert.Greater(Weight(item.Item2),95);
                if(item.Item1=="Wink") Assert.AreEqual(0,Weight("BlinkR"));
                yield return Frame("Face"+item.Item1);
            }
            foreach(string keyName in expressions) Assert.AreEqual(0,Weight(keyName));
            for(int i=0;i<12;i++) host.MatchTick();
            Assert.Greater(Weight("BlinkL"),99);
            Assert.Greater(Weight("BlinkR"),99);
            yield return Frame("FaceBlink");
            for(int i=0;i<10;i++) host.MatchTick();
            Assert.AreEqual(0,Weight("BlinkL"));
            if(System.Environment.GetEnvironmentVariable("TOUCHLINE_FACE_MOVIE")=="1")
            {
                Directory.CreateDirectory("Logs/Expressions");
                // Sample the running studio at 30 fps, including the neutral lead-in.
                for(int frame=0;frame<252;frame++)
                {
                    if(frame%36==0 && frame>0) Tap("Expression");
                    host.MatchTick(); host.MatchTick();
                    yield return null;
                    yield return null;
                    RenderTexture.active=rt;
                    pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
                    pixels.Apply();
                    RenderTexture.active=previous;
                    File.WriteAllBytes($"Logs/Expressions/{frame:000}.png",pixels.EncodeToPNG());
                }
            }
            Tap("StudioExit"); Tap("Studio");
            Tap("Celebrate");
            var poses=new System.Collections.Generic.HashSet<Quaternion>();
            for(int move=0;move<8;move++)
            {
                if(move!=0) Tap("NextGoal");
                for(int tick=0;tick<120;tick++)
                {
                    if(goalsMovie && tick%2==0) yield return Frame($"Goals/{move*60+tick/2:000}",2);
                    if(tick==40)
                    {
                        yield return Frame("GoalPose"+move);
                        poses.Add(GameObject.Find("Footballer 3/Spine").transform.localRotation);
                    }
                    host.MatchTick();
                }
            }
            Assert.AreEqual(8,poses.Count);
            Tap("PickGoal"); Assert.AreEqual(7,PlayerPrefs.GetInt(choice));
            Tap("RotateGoals"); Assert.AreEqual(-1,PlayerPrefs.GetInt(choice));
            Tap("NextGoal"); Tap("PickGoal"); Assert.AreEqual(0,PlayerPrefs.GetInt(choice));
            Tap("CloseCelebrations");
            Tap("EditLook");
            for(int j=0;j<9;j++) Tap("Part"+j);
            yield return Frame("LookPreview");
            Tap("DefaultLook"); Tap("UndoLook");
            Assert.AreEqual(50,Weight("Jaw"));
            Tap("CancelLook");
            Assert.AreEqual(0,Weight("Jaw"));
            Tap("EditLook"); Tap("Part0"); Tap("Part5"); Tap("SaveLook");
            Assert.AreEqual("100001000",FootballerLook.ForPlayer(7));
            Tap("Player10"); yield return Frame("Player09");
            var nine=GameObject.Find("Footballer 10").GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.IsNotNull(nine);
            Assert.AreEqual(14,nine.sharedMesh.blendShapeCount);
            Assert.IsNull(root.Q("EditLook"));
            float[] Identity(SkinnedMeshRenderer player)
            {
                var result=new System.Collections.Generic.List<float>();
                for(int i=0;i<player.sharedMesh.blendShapeCount;i++)
                {
                    string name=player.sharedMesh.GetBlendShapeName(i);
                    if(!System.Array.Exists(expressions,keyName=>name.EndsWith(keyName)))
                        result.Add(player.GetBlendShapeWeight(i));
                }
                Assert.AreEqual(7,result.Count);
                foreach(string tag in new[]{"_LookSkin","_LookHair","_LookEye"})
                {
                    var colour=player.sharedMaterial.GetVector(tag);
                    result.AddRange(new[]{colour.x,colour.y,colour.z});
                }
                return result.ToArray();
            }
            var originalNine=Identity(nine);
            Tap("Record"); yield return Frame("Record09");
            Assert.IsNotNull(root.Q("NextRecord"));
            Tap("PrevRecord"); yield return Frame("Record08");
            Tap("BackStudio");
            Assert.AreNotEqual(Identity(facial),originalNine);
            Tap("Player3"); Tap("EditLook"); Tap("DefaultLook"); Tap("SaveLook");
            Assert.AreEqual(FootballerLook.Original,FootballerLook.ForPlayer(7));
            Tap("Zoom"); yield return Frame("Kit07");
            Tap("Turn"); Tap("RunPose");
            var hip=GameObject.Find("Footballer 3/Thigh").transform;
            var skin=hip.parent.GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.IsNotNull(skin);
            Assert.IsTrue(skin.enabled);
            Assert.AreEqual(12,skin.bones.Length);
            Assert.IsTrue(System.Array.Exists(skin.bones,b=>b.parent==hip));
            // FBX mesh axes can differ from the actor axes after import.
            Vector3 extent=skin.sharedMesh.bounds.size;
            Vector3 up=skin.transform.InverseTransformDirection(hip.parent.up);
            float height=Mathf.Abs(Vector3.Dot(Vector3.Scale(extent,skin.transform.lossyScale),up));
            Assert.That(height,Is.InRange(1.7f,2f));
            var pose=hip.localRotation;
            var boot=hip.Find("Shin/Boot");
            Assert.IsNotNull(boot);
            var ankle=boot.localRotation;
            for(int i=0;i<8;i++) host.MatchTick();
            Assert.Greater(Quaternion.Angle(pose,hip.localRotation),5);
            Assert.Greater(Quaternion.Angle(ankle,boot.localRotation),1);
            yield return Frame("Run07");
            Tap("RunPose"); Tap("Turn"); yield return Frame("Back07");
            Tap("Turn"); Tap("Turn"); Tap("Zoom");
            Tap("Player0"); yield return Frame("Player08");
            Tap("Player1"); yield return Frame("Player04");
            Tap("Player2"); yield return Frame("Player01");
            Tap("StudioExit");
            Tap("Penalty");
            yield return Frame("Penalty");
            CollectionAssert.AreEqual(originalNine,Identity(nine));
            var wingerHead=GameObject.Find("Footballer 3/Spine/Head").GetComponent<MeshFilter>();
            var sharedHead=GameObject.Find("Footballer 5/Spine/Head").GetComponent<MeshFilter>();
            Assert.AreSame(wingerHead.sharedMesh,sharedHead.sharedMesh);
            Assert.AreNotSame(wingerHead.transform,sharedHead.transform);
            Assert.IsFalse(Camera.main.orthographic);
            // Render identical flight ticks at two sample rates. The animation must
            // never feed a transformed position back to the fixture or consume RNG.
            foreach(string foot in new[]{"L","R"})
            {
                Quaternion atThirty=Quaternion.identity;
                foreach(int fps in new[]{30,60})
                {
                    var sample=FullMatch.Start(872101,Situation.Penalty);
                    sample.squad[FullMatch.User].foot=foot;
                    Assert.True(sample.Choose(MatchAction.Shoot,-850,1000,90,ShotMethod.Power));
                    var thighs=GameObject.Find("Footballer 3").transform;
                    var leg=thighs.GetComponentsInChildren<Transform>();
                    var kick=System.Array.Find(leg,t=>t.name=="Thigh" && (t.localPosition.x<0)==(foot=="L"));
                    Quaternion contact=Quaternion.identity;
                    for(int tick=0;tick<=8;tick+=60/fps)
                    {
                        var untouched=JsonUtility.ToJson(sample);
                        host.RenderMotionSample(sample);
                        Assert.AreEqual(untouched,JsonUtility.ToJson(sample));
                        if(tick==0) contact=kick.localRotation;
                        if(tick<8) for(int i=0;i<60/fps;i++) sample.Step();
                    }
                    Assert.Greater(Quaternion.Angle(contact,kick.localRotation),30);
                    if(fps==30) atThirty=kick.localRotation;
                    else Assert.Less(Quaternion.Angle(atThirty,kick.localRotation),.1f);
                }
            }
            Tap("Shoot"); Tap("Aim-1_1"); Tap("Style");
            for(int i=0;i<12;i++) host.MatchTick();
            yield return Frame("PlaceKick");
            Tap("Strike");
            for(int i=0;i<200 && root.Q("Again")==null;i++) host.MatchTick();
            yield return Frame("AfterKick");
            Assert.IsNotNull(root.Q("Again"));
            yield return Frame("Result");
            if(root.Query<Label>().ToList().Exists(l=>l.text=="Goal · Glasswater"))
            {
                var arm=GameObject.Find("Footballer 3/Spine/Sleeve").transform;
                var rest=arm.localRotation;
                for(int i=0;i<48;i++) host.MatchTick();
                Assert.Greater(Quaternion.Angle(arm.localRotation,rest),60);
                yield return Frame("GoalReaction");
                Tap("SkipGoal");
                Assert.AreEqual(DisplayStyle.None,root.Q("SkipGoal").style.display.value);
            }
            Tap("Lobby"); Tap("League");
            if(root.Q("Replace")!=null) Tap("Replace");
            for(int i=0;i<25;i++) host.MatchTick();
            yield return Frame("Eleven");
            Tap("CameraMode");
            yield return Frame("Broadcast");
            Tap("CameraMode");
            Tap("PauseFixture"); Tap("Lobby");
            Tap("ContinueMatch");
            yield return Frame("Resumed");
            Tap("PauseFixture"); Tap("Lobby");
            var held=JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key));
            held.pending=false; held.celebrate=true; held.team=0; held.goals[0]=1;
            held.lastKicker=FullMatch.User; held.hold=83;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(held));
            Tap("ContinueMatch"); Tap("SkipGoal"); Tap("PauseFixture");
            var skipped=JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key));
            Assert.IsFalse(skipped.celebrate);
            Assert.AreEqual(held.tick,skipped.tick);
            Assert.AreEqual(held.periodTick,skipped.periodTick);
            Assert.AreEqual(held.goals,skipped.goals);
            Assert.AreEqual(Restart.Kickoff,skipped.restart);
            Tap("Lobby");
            Tap("FreeKick");
            yield return Frame("FreeKick");
            Tap("PauseFixture"); Tap("Lobby");
            Tap("Cross");
            yield return Frame("Cross");
            Tap("PauseFixture"); Tap("Lobby");
            Tap("ReviewAll");
            string[] moves={"Shoot","Through","Shoot","Loft","Head","Tackle","Shoot","Shoot","Low","Pass","Pass","Shoot","Shoot","Contain","Screen","Carry","Through","Shoot"};
            for(int n=0;n<moves.Length;n++)
            {
                if(n==12)
                {
                    for(int i=0;i<35;i++) host.MatchTick();
                    yield return Frame("Parry");
                    Assert.IsNull(root.Q("Again"));
                }
                for(int i=0;i<1200 && root.Q(moves[n])==null;i++) host.MatchTick();
                Assert.IsNotNull(root.Q(moves[n]),"Missing review action "+n);
                yield return Frame("Review"+(n+1).ToString("00"));
                Tap(moves[n]);
                if(moves[n]=="Pass" || moves[n]=="Through")
                {
                    if(n==16) { Tap("Weight3"); yield return Frame("Targets"); }
                    if(n==16)
                    {
                        Assert.AreEqual(DisplayStyle.Flex,root.Q<Button>("Runner7").resolvedStyle.display);
                        Tap("Runner7");
                    }
                    else Tap(n==1 ? "Target8" : "Target7");
                }
                if(n==15) { yield return Frame("Lanes"); Tap("Push-1"); }
                if(n==13)
                {
                    for(int i=0;i<30;i++) host.MatchTick();
                    Assert.IsNotNull(root.Q("Tackle"));
                    yield return Frame("Contained");
                    Tap("Tackle");
                }
                bool record=movie && (n==1 || n==2 || n==4 || n==5 || n==6);
                if(moves[n]=="Shoot")
                {
                    Tap("Aim1_1");
                    for(int i=0;i<14;i++)
                    {
                        host.MatchTick();
                        if(record && i%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                    }
                    Tap("Strike");
                }
                for(int i=0;i<18;i++)
                {
                    if(record && i%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                    host.MatchTick();
                    if(i==7 && n>=1 && n<=6) yield return Frame("Contact"+(n+1).ToString("00"));
                }
                yield return Frame("Action"+(n+1).ToString("00"));
                for(int i=0;i<90;i++)
                {
                    if(record && i<42 && i%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                    host.MatchTick();
                }
                if(n==13 || n==14) Assert.IsNotNull(root.Q("Shoot"),"Expected counterattack");
                yield return Frame("Outcome"+(n+1).ToString("00"));
                Tap(n==2 ? "Flag" : "Next");
            }
            yield return Frame("Notes");
            Assert.IsTrue(root.Q("Check3").ClassListContains("flagged"));
            Tap("Check3"); Tap("Repeat");
            Assert.IsNotNull(root.Q("Shoot"));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return SceneManager.LoadSceneAsync("InteractiveMoment3D");
            host=Object.FindAnyObjectByType<FoundationScreen>();
            host.ManualPlayback=true;
            doc=Object.FindAnyObjectByType<UIDocument>();
            doc.panelSettings.targetTexture=rt;
            root=doc.rootVisualElement;
            Tap("Studio"); Tap("Player10");
            yield return null;
            yield return null;
            host.MatchTick();
            yield return Frame("Player09Reload");
            var reloaded=GameObject.Find("Footballer 10").GetComponentInChildren<SkinnedMeshRenderer>();
            CollectionAssert.AreEqual(originalNine,Identity(reloaded));
            yield return SceneManager.LoadSceneAsync("MainMenu");
        }
        finally
        {
            if(priorActive.Length==0) PlayerPrefs.DeleteKey(active); else PlayerPrefs.SetString(active,priorActive);
            if(priorMotion<0) PlayerPrefs.DeleteKey(motionKey); else PlayerPrefs.SetInt(motionKey,priorMotion);
            if(savedChoice==-2) PlayerPrefs.DeleteKey(choice); else PlayerPrefs.SetInt(choice,savedChoice);
            if(hadLook) PlayerPrefs.SetString(FootballerLook.SaveKey,oldLook); else PlayerPrefs.DeleteKey(FootballerLook.SaveKey);
            if(priorSeen<0) PlayerPrefs.DeleteKey(seen); else PlayerPrefs.SetInt(seen,priorSeen);
            if(priorFlagged<0) PlayerPrefs.DeleteKey(flagged); else PlayerPrefs.SetInt(flagged,priorFlagged);
            if(saved.Length==0) PlayerPrefs.DeleteKey(key); else PlayerPrefs.SetString(key,saved);
            PlayerPrefs.Save();
            Time.captureDeltaTime=dt;
            panel.targetTexture=old;
            RenderTexture.active=previous;
            rt.Release(); Object.Destroy(rt); Object.Destroy(pixels);
        }
#endif
    }
}
