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
        const string ledgerKey="Touchline.Exhibition.Records.v1";
        var oldLedger=PlayerPrefs.GetString(ledgerKey,"");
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
        void Pointer(string name,EventType type,Vector2 offset)
        {
            var pad=root.Q(name);
            Assert.IsNotNull(pad,name);
            var input=new Event {type=type,button=0,mousePosition=pad.worldBound.center+offset};
            using EventBase e=type==EventType.MouseDown ? PointerDownEvent.GetPooled(input) :
                type==EventType.MouseDrag ? PointerMoveEvent.GetPooled(input) : PointerUpEvent.GetPooled(input);
            e.target=pad; pad.SendEvent(e);
        }
        void Aim(float x,float y)
        {
            Pointer("Stick",EventType.MouseDown,Vector2.zero);
            Pointer("Stick",EventType.MouseDrag,new Vector2(x,y));
            Pointer("Stick",EventType.MouseUp,new Vector2(x,y));
        }
        void Charge(int ticks)
        {
            Pointer("Strike",EventType.MouseDown,Vector2.zero);
            for(int i=0;i<ticks;i++) host.MatchTick();
            Assert.IsTrue(root.Q<Label>("Strike").text.Contains(Mathf.RoundToInt(ticks*100f/60)+"%"));
        }
        void Fire()
        {
            Pointer("Strike",EventType.MouseUp,Vector2.zero);
            Assert.IsNull(root.Q("Strike"));
        }
        // Optional actor-local joint trace for the offline Blender fitting rig.
        bool movementReview=System.Environment.GetEnvironmentVariable("TOUCHLINE_MOVEMENT_REVIEW")=="1";
        if(movementReview) Directory.CreateDirectory("Logs/ME48");
        bool study=System.Environment.GetEnvironmentVariable("TOUCHLINE_RIG_STUDY")=="1";
        bool footworkMovie=System.Environment.GetEnvironmentVariable("TOUCHLINE_FOOTWORK_MOVIE")=="1";
        int footworkFrame=0;
        if(footworkMovie) Directory.CreateDirectory("Logs/ME41");
        if(study) File.WriteAllText("Logs/ME40.csv","");
        void Trace(string clip,int frame,int slot=3,bool withBall=false)
        {
            if(!study) return;
            var actor=GameObject.Find("Footballer "+slot).transform;
            var joints=actor.GetComponentsInChildren<Transform>();
            var row=new System.Collections.Generic.List<string>{clip,frame.ToString()};
            void Add(float n) => row.Add(n.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
            void Point(Vector3 v) { Add(v.x); Add(v.y); Add(v.z); }
            Point(withBall ? actor.InverseTransformPoint(GameObject.Find("Ball(Clone)").transform.position) : Vector3.zero);
            void Joint(Transform joint)
            {
                Point(actor.InverseTransformPoint(joint.position));
                var q=Quaternion.Inverse(actor.rotation)*joint.rotation;
                Add(q.x); Add(q.y); Add(q.z); Add(q.w);
            }
            Joint(actor.Find("Spine")); Joint(actor.Find("Spine/Head"));
            foreach(int sign in new[]{-1,1})
            {
                Transform Limb(string name) => sign<0 ? System.Array.Find(joints,t=>t.name==name) :
                    System.Array.FindLast(joints,t=>t.name==name);
                var arm=Limb("Sleeve"); var thigh=Limb("Thigh");
                Joint(arm); Joint(arm.Find("Elbow")); Joint(thigh);
                Joint(thigh.Find("Shin")); Joint(thigh.Find("Shin/Boot"));
            }
            File.AppendAllText("Logs/ME40.csv",string.Join(",",row)+System.Environment.NewLine);
        }
        bool movie=System.Environment.GetEnvironmentVariable("TOUCHLINE_MOTION_MOVIE")=="1";
        bool runMovie=System.Environment.GetEnvironmentVariable("TOUCHLINE_RUNUP_MOVIE")=="1";
        int runFrame=0;
        if(runMovie) Directory.CreateDirectory("Logs/RunUp");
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
            for(int move=0;move<12;move++)
            {
                if(move!=0) Tap("NextGoal");
                for(int tick=0;tick<120;tick++)
                {
                    if(move>=8) Trace("goal"+move,tick);
                    if(goalsMovie && tick%2==0) yield return Frame($"Goals/{move*60+tick/2:000}",2);
                    if(tick==40)
                    {
                        yield return Frame("GoalPose"+move);
                        poses.Add(GameObject.Find("Footballer 3/Spine").transform.localRotation);
                    }
                    host.MatchTick();
                }
            }
            Assert.AreEqual(12,poses.Count);
            Tap("PickGoal"); Assert.AreEqual(11,PlayerPrefs.GetInt(choice));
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
            Tap("EditLook"); Tap("KaiLook"); Tap("SaveLook");
            Assert.AreEqual(FootballerLook.Kai,FootballerLook.ForPlayer(7));
            var kaiTexture=Resources.Load<Texture2D>("KaiSkin");
            Assert.IsNotNull(kaiTexture);
            Assert.AreSame(kaiTexture,facial.sharedMaterial.GetTexture("_KaiSkin"));
            Assert.IsFalse(facial.sharedMaterial.shader.name.Contains("Error"));
            yield return Frame("KaiFace");
            // Check that the same face can still emote after applying the preset.
            var kaiIdentity=Identity(facial);
            Tap("Expression");
            for(int i=0;i<22;i++) host.MatchTick();
            Assert.Greater(Weight("Knit"),95);
            CollectionAssert.AreEqual(kaiIdentity,Identity(facial));
            yield return Frame("KaiFocus");
            for(int i=0;i<5;i++) Tap("Expression");
            for(int i=0;i<22;i++) host.MatchTick();
            Assert.AreEqual(0,Weight("Knit"));
            CollectionAssert.AreEqual(kaiIdentity,Identity(facial));
            Tap("Turn"); yield return Frame("KaiProfile");
            Tap("Turn"); Tap("Turn"); Tap("Turn");
            Tap("Zoom"); yield return Frame("Kit07");
            Tap("Turn"); yield return Frame("KaiSide");
            Tap("Turn"); Tap("Turn"); Tap("Turn");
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
            Assert.IsTrue(skin.sharedMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0),"Missing shirt coordinates");
            if(movie) Directory.CreateDirectory("Logs/ME29Stride");
            var runningElbows=System.Array.FindAll(hip.parent.GetComponentsInChildren<Transform>(),t=>t.name=="Elbow");
            Assert.AreEqual(2,runningElbows.Length);
            bool pushedOff=false;
            float lowestAnkle=float.PositiveInfinity,highestAnkle=float.NegativeInfinity;
            for(int f=0;f<120;f++)
            {
                host.MatchTick();
                Trace("run",f);
                if(movementReview && f<60) yield return Frame($"ME48/{f:000}",2);
                float heightAboveRoot=hip.parent.InverseTransformPoint(boot.position).y;
                foreach(var joint in runningElbows)
                    Assert.Less(Vector3.Angle(joint.localRotation*Vector3.right,Vector3.right),1,"Running elbow twist");
                float toeY=hip.parent.InverseTransformPoint(boot.TransformPoint(new Vector3(0,-.099f,.2f))).y;
                Assert.GreaterOrEqual(toeY,-.005f,"Running toe below grass");
                if(toeY<.03f && heightAboveRoot>.15f) pushedOff=true;
                lowestAnkle=Mathf.Min(lowestAnkle,heightAboveRoot);
                highestAnkle=Mathf.Max(highestAnkle,heightAboveRoot);
                if(movie && f%2==0) yield return Frame($"ME29Stride/{f/2:000}",2);
            }
            Assert.True(pushedOff,"Missing heel lift before toe-off");
            Assert.That(lowestAnkle,Is.InRange(.10f,.13f),"Running foot missed the pitch");
            Assert.Greater(highestAnkle-lowestAnkle,.15f,"Missing recovery after push-off");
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
            // Inspect the support-side wrist in actor space on both feet.
            var actor=hip.parent;
            foreach(string foot in new[]{"L","R"})
            {
                var sleeve=System.Array.Find(actor.GetComponentsInChildren<Transform>(),
                    t=>t.name=="Sleeve" && (t.localPosition.x<0)==(foot=="R"));
                var elbow=sleeve.Find("Elbow");
                Vector3 Wrist() => actor.InverseTransformPoint(elbow.TransformPoint(Vector3.down*.28f));
                FullMatch Strike(bool pass)
                {
                    var example=FullMatch.Start(872101,Situation.Finish);
                    example.squad[FullMatch.User].foot=foot;
                    Assert.True(example.Choose(pass ? MatchAction.Pass : MatchAction.Shoot,0,0,90,ShotMethod.Power));
                    return example;
                }
                host.RenderMotionSample(Strike(true));
                var low=Wrist();
                var drive=Strike(false);
                foreach(var situation in new[]{Situation.Finish,Situation.Penalty,Situation.FreeKick})
                {
                    var shotStep=FullMatch.Start(872101,situation);
                    shotStep.squad[FullMatch.User].foot=foot;
                    Assert.True(shotStep.Choose(MatchAction.Shoot,0,0,90,ShotMethod.Power));
                    var elbows=System.Array.FindAll(actor.GetComponentsInChildren<Transform>(),t=>t.name=="Elbow");
                    Assert.AreEqual(2,elbows.Length);
                    var previousElbow=new Quaternion[2];
                    for(int lead=20;lead>=0;lead--)
                    {
                        host.RenderMotionSample(shotStep,lead);
                        for(int arm=0;arm<2;arm++)
                        {
                            var local=elbows[arm].localRotation;
                            Assert.Less(Vector3.Angle(local*Vector3.right,Vector3.right),1f,
                                $"Sideways elbow twist {foot} {situation} {lead} arm {arm}");
                            if(lead<20) Assert.Less(Quaternion.Angle(previousElbow[arm],local),7f,
                                $"Elbow snap {foot} {situation} {lead} arm {arm}");
                            previousElbow[arm]=local;
                        }
                    }
                    var hips=System.Array.FindAll(actor.GetComponentsInChildren<Transform>(),t=>t.name=="Thigh");
                    var rear=System.Array.Find(hips,t=>(t.localPosition.x<0)==(foot=="L")).Find("Shin/Boot");
                    var support=System.Array.Find(hips,t=>(t.localPosition.x<0)!=(foot=="L")).Find("Shin/Boot");
                    if(situation!=Situation.Finish)
                    {
                        host.RenderMotionSample(shotStep,28);
                        var footprint=rear.position;
                        for(int lead=28;lead>=23;lead--)
                        {
                            host.RenderMotionSample(shotStep,lead);
                            Assert.Less(Vector3.Distance(rear.position,footprint),.018f,"Setup boot slipped "+situation);
                            Assert.Greater(actor.InverseTransformPoint(rear.position).x*(foot=="L" ? -1 : 1),.045f,"Crossover");
                        }
                    }
                    for(int lead=24;lead>=20;lead--)
                    {
                        host.RenderMotionSample(shotStep,lead);
                        var toe=rear.TransformPoint(new Vector3(0,-.099f,.2f));
                        Assert.GreaterOrEqual(actor.InverseTransformPoint(toe).y,0,"Push boot below pitch "+situation);
                    }
                    Vector3 pushOff=rear.position;
                    host.RenderMotionSample(shotStep,12);
                    Assert.Greater(Wrist().y,1.18f,"Late balancing arm "+situation);
                    Assert.Greater(Mathf.Abs(Wrist().x),.56f,"Narrow balancing arm "+situation);
                    host.RenderMotionSample(shotStep,6);
                    Assert.That(Quaternion.Angle(Quaternion.identity,elbow.localRotation),Is.InRange(7f,13f),
                        "Support arm should reach without locking "+foot+" "+situation);
                    if(situation==Situation.Penalty)
                    {
                        var trailing=elbows[0]==elbow ? elbows[1] : elbows[0];
                        var hand=actor.InverseTransformPoint(trailing.TransformPoint(Vector3.down*.28f));
                        Assert.That(Quaternion.Angle(Quaternion.identity,elbow.localRotation),Is.InRange(12f,25f),
                            "Penalty reach should keep a soft elbow "+foot);
                        Assert.Greater(Wrist().y-hand.y,.31f,"Penalty arms lifted together "+foot);
                        Assert.Less(hand.z,actor.InverseTransformPoint(trailing.parent.position).z,
                            "Trailing hand advanced before plant "+foot);
                    }
                    var heel=actor.InverseTransformPoint(rear.position);
                    var knee=actor.InverseTransformPoint(rear.parent.position);
                    Assert.Greater(heel.y,knee.y+.05f,"Low backswing "+foot+" "+situation);
                    Assert.Greater(Mathf.Abs(knee.x),.22f,"Narrow kicking knee "+situation);
                    Assert.Greater(Wrist().y,1.38f,"Low support arm at plant "+situation);
                    Assert.Greater(actor.InverseTransformPoint(actor.Find("Spine/Head").position).z,.12f,
                        "Torso behind the strike "+situation);
                    Vector3 plantPoint=support.position;
                    float strideLength=Vector3.ProjectOnPlane(plantPoint-pushOff,Vector3.up).magnitude;
                    Assert.That(strideLength,Is.InRange(1.38f,1.90f),"Final step "+foot+" "+situation);
                    host.RenderMotionSample(shotStep);
                    Assert.Less(Vector3.Distance(plantPoint,support.position),.012f,"Support foot moved "+situation);
                }
                host.RenderMotionSample(drive,9);
                var load=Wrist();
                host.RenderMotionSample(drive);
                Assert.Greater(Wrist().y,low.y+.35f);
                Assert.Greater(Wrist().z,load.z+.14f);
                Assert.That(Mathf.Sign(load.x),Is.EqualTo(foot=="R" ? -1f : 1f));
            }
            foreach(string foot in new[]{"L","R"})
            {
                var passSample=FullMatch.Start(872101,Situation.Finish);
                passSample.squad[FullMatch.User].foot=foot;
                Assert.True(passSample.Choose(MatchAction.Pass,0,0,70,ShotMethod.Normal));
                var passingBoot=System.Array.Find(actor.GetComponentsInChildren<Transform>(),
                    t=>t.name=="Thigh" && (t.localPosition.x<0)==(foot=="L")).Find("Shin/Boot");
                for(int tick=0;tick<=12;tick++)
                {
                    if(tick>0) passSample.Step();
                    host.RenderMotionSample(passSample);
                    float passHeight=actor.InverseTransformPoint(passingBoot.position).y;
                    Assert.That(passHeight,Is.InRange(.085f,.295f),"Ground pass height "+foot+" "+tick);
                }
            }
            bool polish=System.Environment.GetEnvironmentVariable("TOUCHLINE_POLISH_REVIEW")=="1";
            if(polish)
            {
                Directory.CreateDirectory("Logs/ME57");
                var camera=Camera.main;
                var football=GameObject.Find("Ball(Clone)").transform;
                var pad=root.Q("MatchPad");
                var visibility=pad.style.visibility;
                pad.style.visibility=Visibility.Hidden;
                var hint=root.Q("DuelBall");
                var previousHint=hint.style.visibility;
                hint.style.visibility=Visibility.Hidden;
                int[] pulls={250,650,1000,1000,650,1000};
                for(int clip=0;clip<pulls.Length;clip++)
                {
                    var sample=FullMatch.Start(872101,Situation.Escape);
                    sample.y=sample.squad[FullMatch.User].y=0;
                    sample.dribbling=clip==2 ? 30 : clip==3 ? 90 : 65;
                    for(int i=11;i<22;i++) sample.squad[i].y=30000;
                    if(clip==4)
                    {
                        sample.squad[14].x=sample.x+1800;
                        sample.squad[14].y=1300;
                    }
                    if(clip==2 || clip==3 || clip==5)
                    {
                        sample.squad[FullMatch.User].vy=130;
                        sample.sprinting=true;
                    }
                    Assert.True(sample.Choose(MatchAction.Carry,0,pulls[clip]));
                    if(clip==5)
                    {
                        for(int i=0;i<9;i++) sample.Step();
                        sample.steerX=960; sample.steerY=280;
                    }
                    bool race=false;
                    bool contact=false;
                    for(int f=0;f<39;f++)
                    {
                        sample.Step();
                        host.RenderMotionSample(sample);
                        if(sample.ControllingTouch)
                        {
                            var point=sample.TouchPoint;
                            Assert.Less(Vector3.Distance(football.position,new Vector3(point.X*.001f,.11f,point.Y*.001f)),.002f);
                        }
                        race|=sample.loose && sample.touchRace;
                        contact|=sample.DribbleContact;
                        var focus=actor.position+new Vector3(0,.78f,.35f);
                        var offset=clip>=4 ? new Vector3(-2,5,-6) : new Vector3(5,1.75f,-1.35f);
                        camera.fieldOfView=42;
                        camera.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
                        yield return Frame($"ME57/{(clip==5 ? 16 : clip)*39+f:000}",1);
                    }
                    if(clip==5) Assert.True(race,"Missing heavy touch");
                    if(clip!=4) Assert.True(contact,"No dribbling touch "+clip);
                }
                for(int clip=5;clip<=14;clip++)
                {
                    bool kick=clip>=9 && clip<=12;
                    var sample=clip==5 ? FullMatch.DefenderDrill(910201,DefenderStyle.Screen) :
                        clip==8 ? FullMatch.ChopDrill(872101) :
                        FullMatch.Start(872101,kick ? Situation.Finish : Situation.Escape);
                    if(clip==7)
                    {
                        sample.squad[14].x=sample.x+530;
                        sample.squad[14].y=sample.y;
                        sample.squad[14].vx=-60;
                        sample.squad[FullMatch.User].faceX=-100;
                        sample.squad[FullMatch.User].faceY=0;
                        sample.strength=90;
                    }
                    if(clip==14)
                    {
                        sample.celebrate=true;
                        sample.lastKicker=FullMatch.User;
                        sample.scenario=Situation.League;
                        sample.squad[8].x=sample.x+1900;
                        sample.squad[8].y=sample.y-650;
                    }
                    else
                    {
                        var method=clip==10 ? ShotMethod.Finesse : clip==11 ? ShotMethod.Trivela : ShotMethod.Power;
                        bool ok=clip==6 ? sample.ChooseDribble(DribbleMove.Stepover,900,700) :
                            clip==7 ? sample.Choose(MatchAction.Shield) :
                            kick ? sample.Choose(clip==12 ? MatchAction.Pass : MatchAction.Shoot,0,0,90,method) :
                            clip==13 ? sample.Choose(MatchAction.Cushion) :
                            sample.Choose(MatchAction.Carry,0,clip==5 ? 450 : 1000);
                        Assert.True(ok,"Review setup "+clip);
                    }
                    for(int f=0;f<39;f++)
                    {
                        if(clip==14) sample.hold=120-2*f;
                        else if(!kick || f>15) sample.Step();
                        host.RenderMotionSample(sample,kick ? Mathf.Max(0,15-f) : 0);
                        var focus=actor.position+new Vector3(0,.83f,.25f);
                        var offset=new Vector3(5.6f,1.2f,1.45f);
                        if(clip==5 || clip==8)
                        {
                            var rival=sample.squad[14];
                            focus=Vector3.Lerp(focus,new Vector3(rival.x*.001f,.82f,rival.y*.001f),.45f);
                            offset=new Vector3(5,5,-6);
                        }
                        if(clip==7) offset=new Vector3(-2,2.8f,5.5f);
                        if(kick)
                        {
                            focus=new Vector3(sample.originX*.001f,.89f,sample.originY*.001f);
                            offset=actor.rotation*new Vector3(5.7f,.68f,-1.4f);
                        }
                        if(clip!=14)
                        {
                            camera.fieldOfView=42;
                            camera.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
                        }
                        yield return Frame($"ME57/{clip*39+f:000}",1);
                    }
                    if(clip==8) Assert.AreEqual(SlideResult.Ball,sample.slideV1.result);
                }
                hint.style.visibility=previousHint;
                pad.style.visibility=visibility;
            }
            bool dribbleReview=System.Environment.GetEnvironmentVariable("TOUCHLINE_DRIBBLE_REVIEW")=="1";
            bool chopReview=System.Environment.GetEnvironmentVariable("TOUCHLINE_CHOP_REVIEW")=="1";
            if(dribbleReview || chopReview)
            {
                string folder=chopReview ? "ME56" : "ME49";
                Directory.CreateDirectory("Logs/"+folder);
                var pad=root.Q("MatchPad");
                var visibility=pad.style.visibility;
                pad.style.visibility=Visibility.Hidden;
                var camera=Camera.main;
                // The game cue is projected by the gameplay camera, not this review camera.
                var reviewCue=root.Q("DuelBall");
                var oldCue=reviewCue.style.visibility;
                reviewCue.style.visibility=Visibility.Hidden;
                var football=GameObject.Find("Ball(Clone)").transform;
                var body=actor.Find("Spine");
                bool overhead=System.Environment.GetEnvironmentVariable("TOUCHLINE_TURN_OVERHEAD")=="1";
                if(overhead) Directory.CreateDirectory("Logs/ME52");
                var turnBoots=System.Array.FindAll(actor.GetComponentsInChildren<Transform>(),t=>t.name=="Boot");
                Assert.AreEqual(2,turnBoots.Length);
                var turns=new[]{CarryTurn.BodyFeint,CarryTurn.RonaldoChop,CarryTurn.Pullback,CarryTurn.Cruyff,CarryTurn.ReverseChop};
                int[] pulls={650,1000,450,700,1000};
                for(int clip=0;clip<(chopReview ? 4 : 8+turns.Length);clip++)
                {
                    bool slideClip=chopReview || clip==7;
                    bool lateFlick=chopReview && clip==3;
                    var sample=slideClip ? FullMatch.ChopDrill(872101) : FullMatch.Start(872101,Situation.Escape);
                    if(!slideClip)
                    {
                        sample.y=sample.squad[FullMatch.User].y=0;
                        sample.squad[FullMatch.User].faceX=0;
                        sample.squad[FullMatch.User].faceY=1;
                        if(clip<3 || clip>=8) sample.squad[FullMatch.User].vy=104;
                        for(int m=11;m<22;m++) sample.squad[m].y=30000;
                    }
                    bool chosen=slideClip ? sample.Choose(MatchAction.Carry,0,1000) : clip<3 || clip>=8 ? sample.Choose(MatchAction.Carry,0,650)
                        : clip==3 ? sample.Choose(MatchAction.Feint,900,600)
                        : sample.ChooseDribble(clip==4 ? DribbleMove.Stepover :
                            clip==5 ? DribbleMove.Cut : DribbleMove.StopGo,clip==6 ? 0 : 900,700);
                    Assert.True(chosen,"Dribble setup "+clip);
                    // Start the close review eleven ticks into the approach.
                    if(chopReview) for(int i=0;i<11;i++) sample.Step();
                    int duration=sample.feintUntil-sample.controlStart;
                    bool planted=false,cutAcross=false;
                    var boots=chopReview ? System.Array.FindAll(GameObject.Find("Footballer 1")
                        .GetComponentsInChildren<Transform>(),t=>t.name=="Boot") : null;
                    var offsets=chopReview ? new Vector3[8] : null;
                    float clearance=float.PositiveInfinity;
                    for(int f=0;f<34;f++)
                    {
                        if(slideClip && f==(lateFlick ? 14 : 13))
                        {
                            Assert.True(sample.Sliding);
                            sample.steerX=!chopReview || lateFlick || clip==1 ? 1000 : clip==0 ? -1000 : 0;
                            sample.steerY=chopReview && clip==2 ? -1000 : 0;
                        }
                        if(!slideClip && f==10 && (clip==1 || clip==2))
                        {
                            sample.steerX=clip==1 ? -1000 : 0;
                            sample.steerY=clip==2 ? -1000 : 0;
                        }
                        if(clip>=8 && f==10)
                        {
                            int pull=pulls[clip-8];
                            sample.steerX=clip<10 ? -pull : 0;
                            sample.steerY=clip<10 ? 0 : -pull;
                        }
                        if(f>0) sample.Step();
                        if(clip>=8 && f>=10 && f<=17) Assert.AreEqual(turns[clip-8],sample.ActiveTurn);
                        bool tackled=lateFlick && sample.slideV1.result==SlideResult.Ball;
                        if(!tackled) Assert.True(sample.ControllingTouch,$"Lost control {clip} {f}");
                        planted|=sample.tick<sample.plantUntilV1;
                        cutAcross|=sample.CuttingAcross;
                        if(chopReview && sample.CuttingAcross) Assert.AreEqual(clip==2,sample.slideV1.backChop);
                        var beforePose=JsonUtility.ToJson(sample);
                        host.RenderMotionSample(sample);
                        Assert.AreEqual(beforePose,JsonUtility.ToJson(sample));
                        var point=sample.TouchPoint;
                        if(!tackled) Assert.Less(Vector3.Distance(football.position,new Vector3(point.X*.001f,.11f,point.Y*.001f)),.002f);
                        if(chopReview && !lateFlick)
                        {
                            Assert.AreEqual(2,boots.Length);
                            // Sweep the ball relative to both boots between frames.
                            for(int j=0;j<8;j++)
                            {
                                var relativePosition=boots[j/4].TransformPoint(new Vector3(0,-.05f,-.04f+.067f*(j%4)))-football.position;
                                var from=f==0 ? relativePosition : offsets[j];
                                var delta=relativePosition-from;
                                float u=Mathf.Clamp01(-Vector3.Dot(from,delta)/Mathf.Max(1e-8f,delta.sqrMagnitude));
                                clearance=Mathf.Min(clearance,(from+delta*u).magnitude);
                                offsets[j]=relativePosition;
                            }
                            if(f==33)
                            {
                                Debug.Log($"Chop {clip} swept boot distance {clearance:F3} m");
                                Assert.Greater(clearance,.25f,"Ball overlaps the defender's boot envelope");
                            }
                        }
                        if(chopReview && !lateFlick && sample.tick==sample.slideV1.chop-1)
                        {
                            Assert.AreEqual(14,sample.slideV1.slot);
                            var tackler=GameObject.Find("Footballer 1").transform;
                            bool left=sample.squad[14].foot=="L";
                            var leg=System.Array.Find(tackler.GetComponentsInChildren<Transform>(),
                                t=>t.name=="Thigh" && (t.localPosition.x<0)==left);
                            var toe=leg.Find("Shin/Boot").TransformPoint(new Vector3(0,-.05f,.16f));
                            float gap=Vector3.Distance(football.position,toe);
                            Debug.Log($"Chop {clip} leading toe to ball centre {gap:F3} m");
                            Assert.Less(gap,.45f,"Tackle too far from the ball");
                            var cutting=System.Array.Find(turnBoots,t=>(t.parent.parent.localPosition.x<0)==(sample.slideV1.side>0));
                            float contact=Vector3.Distance(football.position,cutting.TransformPoint(new Vector3(0,-.05f,.16f)));
                            Debug.Log($"Chop {clip} attacker toe {contact:F3} m");
                            Assert.Less(contact,.20f,"Cutting foot cannot reach the ball");
                            Assert.Less(contact,gap,"Defender reached it first");
                        }
                        if(clip>=8 && clip!=10 && sample.PullAge>=0)
                        {
                            var a=turnBoots[0];
                            var b=turnBoots[1];
                            Assert.Greater(Vector3.Distance(a.parent.position,b.parent.position),.14f,$"Knee clearance {clip}/{f}");
                            for(int u=0;u<=3;u++)
                                for(int v=0;v<=3;v++)
                                {
                                    var first=a.TransformPoint(new Vector3(0,-.05f,-.04f+.067f*u));
                                    var second=b.TransformPoint(new Vector3(0,-.05f,-.04f+.067f*v));
                                    Assert.Greater(Vector3.Distance(first,second),.115f,$"Boot clearance {clip}/{f}");
                                }
                            if((clip==9 || clip==11) && sample.PullAge==4)
                            {
                                var plantFoot=actor.InverseTransformPoint(a.position).x*sample.turnSideV3>0 ? a : b;
                                var behindHeel=actor.InverseTransformPoint(plantFoot.position).z-
                                    actor.InverseTransformPoint(football.position).z;
                                Assert.Greater(behindHeel,.22f,"Ball caught under standing foot "+clip);
                            }
                            if(clip==8 && sample.PullAge==3)
                                Assert.Greater(-sample.turnSideV3*body.localPosition.x,.14f,"Missing false step");
                            if(clip!=8 && sample.PullAge==5)
                                Assert.Greater(Mathf.Abs(actor.InverseTransformPoint(a.position).z-
                                    actor.InverseTransformPoint(b.position).z),.30f,"Missing heel separation");
                        }
                        if(!slideClip && clip>=3 && clip<7 && f==duration/2)
                        {
                            Assert.Less(body.localPosition.y,.92f,"Missing weight shift "+clip);
                            if(clip==4 || clip==6)
                            {
                                var leg=System.Array.Find(actor.GetComponentsInChildren<Transform>(),t=>
                                    t.name=="Thigh" && (t.localPosition.x>0)==(sample.ContactFoot==Boot.Right));
                                var sole=leg.Find("Shin/Boot").TransformPoint(new Vector3(0,-.099f,.09f));
                                Assert.That(sole.y-football.position.y,Is.InRange(.09f,.21f),"Sole clearance "+clip);
                            }
                        }
                        camera.fieldOfView=42;
                        var focus=actor.position+Vector3.up*.84f;
                        var offset=new Vector3(2.15f,1.15f,5.3f);
                        if(clip>=8) offset=new Vector3(3.25f,2.05f,4.4f);
                        if(slideClip)
                        {
                            // Frame the approaching defender as well as the ball carrier.
                            var opponent=sample.squad[sample.SlideVisible ? sample.slideV1.slot : 14];
                            var separation=new Vector3(opponent.x*.001f,0,opponent.y*.001f)-actor.position;
                            focus+=separation*(chopReview ? .32f : .44f);
                            offset=new Vector3(-.75f,3.25f,-6.3f)*(1+separation.magnitude*.054f);
                            if(chopReview) offset=new Vector3(6.15f,5.2f,-1.2f)*(1+separation.magnitude*.043f);
                        }
                        camera.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
                        yield return Frame($"{folder}/{clip*34+f:000}",2);
                        if(overhead && clip>=8)
                        {
                            var above=new Vector3(-2.8f,2.4f,-1.35f);
                            camera.transform.SetPositionAndRotation(actor.position+Vector3.up*.44f+above,Quaternion.LookRotation(-above));
                            yield return Frame($"ME52/{(clip-8)*34+f:000}",2);
                        }
                    }
                    if(lateFlick)
                    {
                        Assert.AreEqual(SlideResult.Ball,sample.slideV1.result);
                        Assert.False(cutAcross);
                    }
                    else if(slideClip) Assert.True(cutAcross,"No chop in slide review");
                    if(!slideClip && (clip==1 || clip==2)) Assert.True(planted,"Missing direction change "+clip);
                }
                reviewCue.style.visibility=oldCue;
                pad.style.visibility=visibility;
            }
            bool reverseShot=footworkMovie && System.Environment.GetEnvironmentVariable("TOUCHLINE_REVERSE_SHOT")=="1";
            if(reverseShot) Directory.CreateDirectory("Logs/ME43");
            // The review camera stays fixed in pitch space. Moving with the
            // pelvis conceals sliding boots and makes a dead ball look mobile.
            IEnumerator FootworkFrame(Vector3 focus,Vector3 offset,string caption)
            {
                var camera=Camera.main;
                camera.fieldOfView=42;
                camera.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
                root.Q<Label>(className:"ticker").text=caption;
                root.Q<Label>(className:"news").text="MOTION REVIEW";
                yield return Frame($"ME41/{footworkFrame++:000}",2);
            }
            if(footworkMovie) root.Q("MatchPad").style.visibility=Visibility.Hidden;
            // A central scoop and mirrored parries must load, extend and
            // recover without modifying the simulation or reading the target.
            var keeperRoot=GameObject.Find("Footballer 2").transform;
            var saveSpine=keeperRoot.Find("Spine");
            foreach(var (side,saveY) in new[]{(-1,950),(0,110),(1,950),(-1,240),(1,1950)})
            {
                var sample=FullMatch.Start(872101,Situation.Penalty);
                host.RenderMotionSample(sample);
                var keeperBones=keeperRoot.GetComponentsInChildren<Transform>();
                var feet=System.Array.FindAll(keeperBones,b=>b.name=="Boot");
                var elbows=System.Array.FindAll(keeperBones,b=>b.name=="Elbow");
                Assert.AreEqual(2,feet.Length);
                Assert.AreEqual(2,elbows.Length);
                float setHeight=saveSpine.localPosition.y;
                Assert.That(setHeight,Is.InRange(.79f,.87f));
                Assert.True(sample.Choose(MatchAction.Shoot,0,0,90,ShotMethod.Power));
                Vector3 impactHip=default,landedAnkle=default;
                for(int t=-32;t<=54;t++)
                {
                    sample.tick=100+t;
                    sample.flight=32+t;
                    sample.x=sample.squad[11].x+side*1200;
                    sample.y=sample.squad[11].y+sample.Direction(1)*Mathf.Max(380,-t*430);
                    sample.height=saveY;
                    if(t>=0)
                    {
                        sample.shot=false;
                        sample.saveTick=100; sample.saveOffset=side*1200; sample.saveHeight=sample.height;
                        if(side!=0)
                        {
                            // Synthetic rebound leaves the hands while the keeper lands.
                            sample.x+=side*t*155;
                            sample.y+=sample.Direction(1)*t*95;
                            sample.height=Mathf.Max(110,saveY-t*22);
                        }
                        sample.keeperIndex=11;
                        sample.keeperOutcome=side==0 ? KeeperOutcome.Caught : KeeperOutcome.Parried;
                        sample.recovery[11]=side==0 ? 0 : 154;
                        sample.owner=side==0 ? 11 : -1;
                        sample.age=t;
                    }
                    host.RenderMotionSample(sample);
                    foreach(var shoe in feet)
                        Assert.Greater(keeperRoot.InverseTransformPoint(shoe.position).y,.098f,$"Ankle {side}/{t}");
                    if(t==0)
                    {
                        float closest=float.MaxValue;
                        var point=new Vector3(side*1.2f*sample.Direction(1),sample.height*.001f,.38f);
                        foreach(var elbow in elbows)
                        {
                            var palm=keeperRoot.InverseTransformPoint(elbow.TransformPoint(Vector3.down*.33f));
                            float gap=Vector3.Distance(palm,point);
                            if(side==0) Assert.Less(gap,.15f,"Both gloves must meet a scoop");
                            closest=Mathf.Min(gap,closest);
                        }
                        Assert.Less(closest,.15f,"Lead glove missed contact");
                    }
                    if(side!=0)
                    {
                        if(t==-14) Assert.Less(saveSpine.localPosition.y,setHeight-.035f,"Missing push-off dip");
                        if(t==0)
                        {
                            impactHip=saveSpine.localPosition;
                            Assert.Greater(impactHip.x*side*sample.Direction(1),.3f);
                            foreach(var shoe in feet)
                                Assert.Greater(keeperRoot.InverseTransformPoint(shoe.position).y,.13f,"Foot still planted at full stretch");
                        }
                        if(t==15)
                        {
                            Assert.Greater(Mathf.Abs(saveSpine.localPosition.x)-Mathf.Abs(impactHip.x),.08f,"Missing lateral carry");
                            landedAnkle=feet[0].position;
                        }
                        if(t==28) Assert.Greater(Vector3.Distance(landedAnkle,feet[0].position),.09f,"Frozen recovery");
                    }
                    if(t==15) Assert.Less(saveSpine.localPosition.y,side==0 ? setHeight : .38f);
                    if(t==53) Assert.Greater(saveSpine.localPosition.y,.79f);
                    if(footworkMovie && side!=0 && (side<0 || saveY!=950) && t%2==0)
                    {
                        var focus=keeperRoot.position+Vector3.up*.82f+Vector3.right*(side*.42f);
                        yield return FootworkFrame(focus,new Vector3(-side*.85f,.52f,-8.7f),
                            saveY>1000 ? "HIGH SAVE" : saveY<400 ? "LOW SAVE" : "DIVING SAVE");
                    }
                    if(polish && side==1 && saveY==950 && t>=-16 && t<=22)
                    {
                        var view=Camera.main;
                        var angle=new Vector3(-.85f,.72f,-7.8f);
                        view.fieldOfView=42;
                        view.transform.SetPositionAndRotation(keeperRoot.position+Vector3.up*.82f+
                            Vector3.right*.42f+angle,Quaternion.LookRotation(-angle));
                        yield return Frame($"ME57/{15*39+16+t:000}",1);
                    }
                    if(side>=0 && saveY<=950) Trace(side==0 ? "catch" : "dive",t,2,true);
                }
            }
            if(study || footworkMovie || movementReview)
            {
                var sideFootSample=FullMatch.Start(872101,Situation.Finish);
                Assert.True(sideFootSample.Choose(MatchAction.Pass,0,0,70,ShotMethod.Normal));
                for(int t=-10;t<=22;t++)
                {
                    if(t>0) sideFootSample.Step();
                    host.RenderMotionSample(sideFootSample,Mathf.Max(0,-t));
                    Trace("pass",t,3,true);
                    if(movementReview)
                    {
                        var camera=Camera.main;
                        var offset=new Vector3(-6,.55f,-2);
                        var spot=new Vector3(sideFootSample.originX*.001f,.92f,sideFootSample.originY*.001f);
                        camera.fieldOfView=42;
                        camera.transform.SetPositionAndRotation(spot+offset,Quaternion.LookRotation(-offset));
                        yield return Frame($"ME48/{70+t:000}",2);
                    }
                }
                foreach(var situation in new[]{Situation.Finish,Situation.Penalty,Situation.FreeKick})
                {
                    if(situation==Situation.FreeKick && !footworkMovie) continue;
                    bool penalty=situation==Situation.Penalty;
                    var take=FullMatch.Start(872101,situation);
                    Assert.True(take.Choose(MatchAction.Shoot,0,0,90,ShotMethod.Power));
                    var spot=new Vector3(take.originX*.001f,.92f,take.originY*.001f);
                    int lead=situation==Situation.FreeKick ? 78 : penalty ? 84 : 24;
                    for(int t=-lead;t<=28;t++)
                    {
                        if(t>0) take.Step();
                        host.RenderMotionSample(take,Mathf.Max(0,-t));
                        if(situation!=Situation.FreeKick) Trace(penalty ? "penalty" : "drive",t,3,true);
                        if(footworkMovie && t%2==0)
                        {
                            var focus=spot+Vector3.back*(lead>24 ? 1f : .5f);
                            yield return FootworkFrame(focus,new Vector3(lead>24 ? 9 : 7,.67f,-2.7f),
                                penalty ? "PENALTY" : lead>24 ? "FREE KICK" : "OPEN PLAY");
                            if(reverseShot)
                            {
                                var offset=new Vector3(-2.5f,.5f,6.7f);
                                Camera.main.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
                                yield return Frame($"ME43/{footworkFrame-1:000}",2);
                            }
                        }
                    }
                }
            }
            if(footworkMovie) root.Q("MatchPad").style.visibility=Visibility.Visible;
            bool captureKicks=System.Environment.GetEnvironmentVariable("TOUCHLINE_KICK_MOVIE")=="1";
            if(captureKicks)
            {
                Directory.CreateDirectory("Logs/Kicks");
                int frame=0;
                var pad=root.Q("MatchPad");
                pad.style.visibility=Visibility.Hidden;
                string[] names={"SIDE FOOT PASS","POWER SHOT","PLACED PENALTY","POWER PENALTY"};
                for(int take=0;take<4;take++)
                {
                    var sample=FullMatch.Start(872101,take<2 ? Situation.Finish : Situation.Penalty);
                    Assert.True(sample.Choose(take==0 ? MatchAction.Pass : MatchAction.Shoot,0,0,90,
                        take==2 ? ShotMethod.Normal : ShotMethod.Power));
                    var camera=Camera.main;
                    Vector3 centre=new Vector3(sample.originX*.001f,1,sample.originY*.001f);
                    var heading=Quaternion.LookRotation(new Vector3(sample.targetX-sample.originX,0,sample.targetY-sample.originY));
                    centre-=heading*Vector3.forward*.32f;
                    foreach(float angle in new[]{85f,-153f})
                    {
                        var replay=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(sample));
                        root.Q<Label>(className:"ticker").text=names[take];
                        root.Q<Label>(className:"news").text="NO. 7    /    "+(angle==85 ? "SIDE" : "FRONT");
                        for(int tick=-14;tick<=24;tick++)
                        {
                            if(tick>0) replay.Step();
                            host.RenderMotionSample(replay,Mathf.Max(0,-tick));
                            var offset=heading*Quaternion.Euler(0,angle,0)*new Vector3(0,.37f,-5.65f);
                            camera.fieldOfView=43;
                            camera.transform.SetPositionAndRotation(centre+offset,Quaternion.LookRotation(-offset));
                            yield return Frame($"Kicks/{frame++:000}",2);
                        }
                    }
                }
                pad.style.visibility=Visibility.Visible;
            }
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
                    var plant=System.Array.Find(leg,t=>t.name=="Thigh" && (t.localPosition.x<0)!=(foot=="L")).Find("Shin/Boot");
                    host.RenderMotionSample(sample,6);
                    var landingPoint=plant.position;
                    for(int lead=5;lead>=0;lead--)
                    {
                        host.RenderMotionSample(sample,lead);
                        Assert.Less(Vector3.Distance(plant.position,landingPoint),.012f,"Final stride slid "+foot+" "+lead);
                    }
                    Vector3 planted=Vector3.zero;
                    Quaternion contact=Quaternion.identity;
                    for(int tick=0;tick<=8;tick+=60/fps)
                    {
                        var untouched=JsonUtility.ToJson(sample);
                        host.RenderMotionSample(sample);
                        Assert.AreEqual(untouched,JsonUtility.ToJson(sample));
                        if(tick==0) { contact=kick.localRotation; planted=plant.position; }
                        Assert.Less(Vector3.Distance(plant.position,planted),.012f,"Planted boot slid");
                        if(tick<8) for(int i=0;i<60/fps;i++) sample.Step();
                    }
                    Assert.Greater(Quaternion.Angle(contact,kick.localRotation),30);
                    if(fps==30) atThirty=kick.localRotation;
                    else Assert.Less(Quaternion.Angle(atThirty,kick.localRotation),.1f);
                }
            }
            Tap("Shoot"); yield return null; yield return null;
            Aim(-58,-58); host.MatchTick();
            Assert.True(root.Q("GoalSight").ClassListContains("outside"));
            Aim(-46.8f,-46.8f); Tap("Method1"); host.MatchTick();
            Assert.False(root.Q("GoalSight").ClassListContains("outside"));
            Assert.IsNull(root.Q("Change"));
            Charge(12);
            Pointer("Strike",EventType.MouseUp,new Vector2(-145,0));
            Assert.IsNull(root.Q("Strike"),"Sliding off must commit the strike");
            for(int i=0;i<220 && root.Q("Again")==null;i++) host.MatchTick();
            // Only the extended outcome presentation receives extra time (0.60 s at 60 Hz).
            for(int i=0;i<36 && host.ShowingSetback;i++) host.MatchTick();
            Assert.NotNull(root.Q("Again"));
            Tap("Lobby"); Tap("Penalty"); Tap("Shoot");
            yield return null; yield return null;
            for(int i=0;i<181;i++) host.MatchTick();
            Assert.False(root.Q("DecisionClock").ClassListContains("urgent"));
            for(int i=0;i<420;i++) host.MatchTick();
            Assert.True(root.Q("DecisionClock").ClassListContains("urgent"));
            Charge(54);
            yield return Frame("Countdown");
            for(int i=0;i<5;i++) host.MatchTick();
            Assert.IsNull(root.Q("Strike"),"Decision timeout must end charging");
            for(int i=0;i<220 && root.Q("Again")==null;i++) host.MatchTick();
            // Only the extended outcome presentation receives extra time (0.60 s at 60 Hz).
            for(int i=0;i<36 && host.ShowingSetback;i++) host.MatchTick();
            Assert.NotNull(root.Q("Again"));
            Tap("Lobby"); Tap("Penalty"); Tap("Shoot");
            yield return null; yield return null;
            Charge(60);
            host.MatchTick();
            Assert.IsNull(root.Q("Strike"),"Overcharge must fire without waiting for release");
            yield return Frame("Overhit");
            for(int i=0;i<220 && root.Q("Again")==null;i++) host.MatchTick();
            // Only the extended outcome presentation receives extra time (0.60 s at 60 Hz).
            for(int i=0;i<36 && host.ShowingSetback;i++) host.MatchTick();
            Assert.NotNull(root.Q("Again"));
            yield return Frame("OverhitResult");
            Tap("Lobby"); Tap("Penalty"); Tap("Shoot");
            yield return null; yield return null;
            Aim(-46.8f,-46.8f); Tap("Method1"); host.MatchTick();
            Charge(45);
            yield return Frame("PlaceKick");
            Fire();
            for(int i=0;i<200 && root.Q("Again")==null;i++) host.MatchTick();
            // Only the extended outcome presentation receives extra time (0.60 s at 60 Hz).
            for(int i=0;i<36 && host.ShowingSetback;i++) host.MatchTick();
            Assert.NotNull(root.Q("Again"));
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
            // Use a staged possession in an exhibition save so the real resume route is exercised.
            var possession=FullMatch.Start(872101,Situation.Distribution);
            possession.scenario=Situation.League;
            possession.squad[7].id=25;
            possession.decisionElapsed=1.25;
            PlayerPrefs.SetString(key,JsonUtility.ToJson(possession));
            Tap("ContinueMatch"); Tap("Through"); Tap("Runner7");
            Tap("PauseFixture"); Tap("Lobby"); Tap("ContinueMatch");
            yield return null; yield return null;
            Assert.True(root.Q<Button>("Runner7").ClassListContains("equipped"));
            Assert.NotNull(root.Q("Change"));
            Assert.AreEqual("14",root.Q<Button>("Runner7").text);
            Charge(36); Fire();
            var delivered=JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key));
            Assert.AreEqual(MatchAction.Through,delivered.lastMove);
            Assert.AreEqual(7,delivered.receiver);
            Assert.AreEqual(1,delivered.decisions);
            Assert.False(delivered.kickDraft.active);
            Tap("PauseFixture"); Tap("Lobby");
            PlayerPrefs.SetString(key,JsonUtility.ToJson(possession));
            Tap("ContinueMatch"); Tap("Shoot");
            yield return null; yield return null;
            Aim(-40,-40); Tap("Method1"); host.MatchTick();
            Tap("PauseFixture"); Tap("Lobby");
            var draft=JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key));
            Assert.True(draft.shotSelected && draft.kickDraft.active);
            Assert.Greater(draft.decisionElapsed,1.25);
            Tap("ContinueMatch");
            yield return null; yield return null;
            Assert.True(root.Q<Button>("Method1").ClassListContains("equipped"));
            Assert.IsNull(root.Q("Change"));
            StringAssert.Contains("HOLD",root.Q<Label>("Strike").text);
            Assert.IsNull(root.Q("ShotArea"));
            Assert.NotNull(root.Q("GoalSight"));
            yield return Frame("ResumeAim");
            Tap("PauseFixture");
            Assert.GreaterOrEqual(JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key)).decisionElapsed,draft.decisionElapsed);
            Tap("Resume"); Charge(45); Fire();
            var resumedStrike=JsonUtility.FromJson<FullMatch>(PlayerPrefs.GetString(key));
            Assert.AreEqual(1,resumedStrike.decisions);
            Assert.AreEqual(MatchAction.Shoot,resumedStrike.lastMove);
            Assert.AreEqual(ShotMethod.Power,resumedStrike.method);
            Assert.AreEqual(75,resumedStrike.shotPower);
            Assert.AreEqual(draft.kickDraft.side,resumedStrike.shotSide);
            Assert.AreEqual(draft.kickDraft.level,resumedStrike.shotLevel);
            Assert.Less(resumedStrike.shotSide,-600);
            Assert.Greater(resumedStrike.shotLevel,750);
            Assert.False(resumedStrike.kickDraft.active);
            Tap("PauseFixture"); Tap("Lobby");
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
                if(n==15)
                {
                    Aim(-29,-31);
                    yield return Frame("Lanes");
                    Pointer("Carry",EventType.MouseDown,Vector2.zero);
                    Pointer("Carry",EventType.MouseDrag,new Vector2(-47,-51));
                    Assert.AreEqual("PUSH",root.Q<Label>("Carry").text);
                    Pointer("Carry",EventType.MouseUp,new Vector2(-47,-51));
                    Assert.IsNull(root.Q("Carry"));
                }
                else
                {
                    if(moves[n]=="Low") { Tap("Deliveries"); yield return null; }
                    Tap(moves[n]);
                }
                yield return null; yield return null;
                if(moves[n]=="Pass" || moves[n]=="Through" || moves[n]=="Low" || moves[n]=="Loft" || moves[n]=="Head")
                {
                    if(moves[n]=="Pass" || n==16) Tap("Runner7");
                    if(n==1) Tap("Runner8");
                    Charge(n==16 ? 60 : 45);
                    if(n==16)
                    {
                        yield return Frame("Targets");
                        Assert.AreEqual(DisplayStyle.Flex,root.Q<Button>("Runner7").resolvedStyle.display);
                        Assert.True(root.Q("Runner7").ClassListContains("equipped"));
                    }
                    Fire();
                }
                if(n==13)
                {
                    for(int i=0;i<30;i++) host.MatchTick();
                    Assert.IsNotNull(root.Q("Tackle"));
                    yield return Frame("Contained");
                    Tap("Tackle");
                }
                var matchBall=GameObject.Find("Ball(Clone)").transform;
                var beforeKick=matchBall.position;
                bool trackRun=n==2 || n==6 || n==7 || n==11;
                int lead=moves[n]!="Shoot" ? 14 : n==6 || n==11 ? 84 : n==7 ? 78 : 24;
                bool record=movie && (n==1 || n==2 || n==4 || n==5 || n==6);
                if(moves[n]=="Shoot")
                {
                    var centre=root.Q("GoalSight").worldBound.center;
                    Aim(40,-40);
                    host.MatchTick();
                    yield return null; yield return null;
                    var corner=root.Q("GoalSight").worldBound.center;
                    Assert.Greater(corner.x,centre.x,"Right corner "+n);
                    Assert.Less(corner.y,centre.y,"High corner "+n);
                    Assert.True(root.Q("MatchPad").worldBound.Contains(corner),"Visible target "+n);
                    Charge(31);
                    for(int i=0;i<14;i++)
                    {
                        host.MatchTick();
                        if(record && i%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                    }
                    yield return Frame($"Aimed{n+1:00}");
                    var start=actor.position;
                    var spot=matchBall.position;
                    Fire();
                    Assert.Less(Vector3.Distance(actor.position,start),.04f,"Jump at release "+n);
                    for(int t=0;t<lead-14;t++)
                    {
                        if(trackRun && runMovie && t%2==0) yield return Frame($"RunUp/{runFrame++:000}",2);
                        if(record && t%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                        host.MatchTick();
                        Assert.Less(Vector3.Distance(matchBall.position,spot),.002f,"Early launch "+n);
                        if(trackRun && t==lead/2-1) yield return Frame($"Stride{n+1:00}");
                    }
                    if(trackRun) Assert.Greater(Vector3.Distance(actor.position,start),lead>24 ? .85f : .14f);

                }
                var heldRotation=matchBall.localRotation;
                for(int i=0;i<18;i++)
                {
                    if(trackRun && runMovie && i%2==0) yield return Frame($"RunUp/{runFrame++:000}",2);
                    if(record && i%2==0) yield return Frame($"Motion/{frameNumber++:000}",2);
                    host.MatchTick();
                    if(trackRun && i<=13)
                        Assert.Less(Vector3.Distance(matchBall.position,beforeKick),.002f,"Moved before contact "+n);
                    if(trackRun && i==14)
                        Assert.Greater(Vector3.Distance(matchBall.position,beforeKick),.05f,"Ball still at launch "+n);
                    if(trackRun && i<=13)
                        Assert.Less(Quaternion.Angle(heldRotation,matchBall.localRotation),.1f,"Spin before contact "+n);
                    if(trackRun && i==14)
                        Assert.Greater(Quaternion.Angle(heldRotation,matchBall.localRotation),1f,"Ball did not rotate "+n);
                    if(i==6 && n==2) yield return Frame("LoadShot");
                    if(i==13 && n==2) yield return Frame("BallStrike");
                    if(i==(moves[n]=="Shoot" ? 14 : n==1 ? 10 : 7) && n>=1 && n<=6)
                        yield return Frame("Contact"+(n+1).ToString("00"));
                }
                yield return Frame("Action"+(n+1).ToString("00"));
                for(int i=0;i<90;i++)
                {
                    if(trackRun && runMovie && i<56 && i%2==0) yield return Frame($"RunUp/{runFrame++:000}",2);
                    if(i==5 && n==2) yield return Frame("FollowShot");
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
            yield return null; yield return null;
            Pointer("Pass",EventType.MouseDown,Vector2.zero);
            Pointer("Pass",EventType.MouseUp,Vector2.zero);
            Assert.IsNull(root.Q("Pass"),"A touch pass must commit immediately");
            Assert.IsNull(root.Q("Strike"),"Quick pass should not require a second press");
            Tap("Repeat");
            yield return null; yield return null;
            Pointer("Pass",EventType.MouseDown,Vector2.zero);
            Pointer("Pass",EventType.MouseDrag,new Vector2(-30,-30));
            for(int i=0;i<30;i++) host.MatchTick();
            StringAssert.Contains("50%",root.Q<Button>("Pass").text);
            yield return Frame("PassGesture");
            Pointer("Pass",EventType.MouseUp,new Vector2(-130,0));
            Assert.AreEqual("PASS",root.Q<Button>("Pass").text);
            Pointer("Shield",EventType.MouseDown,Vector2.zero);
            for(int i=0;i<8;i++) host.MatchTick();
            Assert.AreEqual("HOLD",root.Q<Button>("Shield").text);
            Pointer("Shield",EventType.MouseUp,Vector2.zero);
            host.MatchTick();
            Assert.IsNotNull(root.Q("Carry"));
            yield return null; yield return null;
            Assert.Greater(root.Q("Carry").worldBound.width,0);
            Pointer("Carry",EventType.MouseDown,Vector2.zero);
            Pointer("Carry",EventType.MouseUp,Vector2.zero);
            for(int i=0;i<15;i++) host.MatchTick();
            Assert.IsNotNull(root.Q("Carry"),"Neutral touch settles in 15 ticks");
            var touch=FullMatch.Start(872101,Situation.Escape);
            host.LoadControlSample(touch);
            yield return null; yield return null;
            Aim(-44,0);
            Pointer("Carry",EventType.MouseDown,Vector2.zero);
            Pointer("Carry",EventType.MouseUp,new Vector2(18,-8));
            Assert.Less(touch.carryX,0,"Joystick must beat opposite thumb drift");
            Assert.Greater(touch.carryX*touch.carryX+touch.carryY*touch.carryY,200*200);
            Assert.AreEqual(Boot.Left,touch.ContactFoot);
            bool duelMovie=System.Environment.GetEnvironmentVariable("TOUCHLINE_DUEL_MOVIE")=="1";
            if(duelMovie) Directory.CreateDirectory("Logs/ME16Film");
            int duelFrame=0;
            IEnumerator DuelTicks(int count)
            {
                for(int i=0;i<count;i++)
                {
                    host.MatchTick();
                    if(duelMovie) yield return Frame($"ME16Film/{duelFrame++:000}",2);
                }
            }
            var decoyReview=FullMatch.Start(872101);
            decoyReview.hold=0; decoyReview.restart=Restart.None;
            decoyReview.team=0; decoyReview.owner=7; decoyReview.tick=5; decoyReview.age=0;
            void SetReviewActor(int i,int x,int y)
            { decoyReview.squad[i].x=x; decoyReview.squad[i].y=y; }
            for(int i=0;i<22;i++) SetReviewActor(i,0,i<11 ? 0 : 46000);
            SetReviewActor(2,-29000,42000);
            SetReviewActor(7,2734,21000); decoyReview.x=2734; decoyReview.y=21000;
            SetReviewActor(6,2336,27817); SetReviewActor(8,10298,40560);
            SetReviewActor(13,4674,31083); SetReviewActor(14,-5500,21000); SetReviewActor(15,-5500,21000);
            host.LoadControlSample(decoyReview);
            yield return null; yield return null;
            decoyReview.steerX=1000;
            for(int i=0;i<120 && decoyReview.flankV1.decoys==0;i++) host.MatchTick();
            Assert.AreEqual(1,decoyReview.flankV1.decoys);
            Tap("PauseFixture");
            yield return null; yield return null;
            var frozenRun=JsonUtility.ToJson(decoyReview);
            Tap("WatchRun");
            yield return null; yield return null;
            Assert.NotNull(root.Q("RunComparison"));
            yield return Frame("ME21Review");
            Assert.AreEqual(frozenRun,JsonUtility.ToJson(decoyReview));
            Tap("BackToReport");
            yield return null;
            Tap("Resume");
            var reverseTouch=FullMatch.Start(872101,Situation.Escape);
            reverseTouch.y=reverseTouch.squad[6].y=0;
            for(int i=11;i<22;i++) reverseTouch.squad[i].y=30000;
            reverseTouch.squad[6].vy=130;
            reverseTouch.squad[6].faceY=1;
            host.LoadControlSample(reverseTouch);
            yield return null; yield return null;
            Aim(0,44);
            Pointer("Carry",EventType.MouseDown,Vector2.zero);
            Pointer("Carry",EventType.MouseUp,Vector2.zero);
            Assert.Less(reverseTouch.carryY,0);
            for(int i=0;i<15;i++) host.MatchTick();
            Assert.Less(reverseTouch.squad[6].vy,0);
            yield return Frame("ME24Cut");
            reverseTouch.sprintDebtV1=3000;
            reverseTouch.catchingBreathV1=true;
            host.MatchTick();
            Assert.AreEqual("REST",root.Q<Label>("Sprint").text);
            yield return Frame("ME25Rest");
            reverseTouch.scenario=Situation.League;
            reverseTouch.stamina=30;
            reverseTouch.period=2;
            reverseTouch.periodTick=40*60*FullMatch.Hz;
            host.MatchTick();
            Assert.AreEqual("TIRED",root.Q<Label>("Sprint").text);
            yield return Frame("ME25Tired");
            var quickDelivery=FullMatch.Start(872101,Situation.Escape);
            host.LoadControlSample(quickDelivery);
            yield return null; yield return null;
            Pointer("Pass",EventType.MouseDown,Vector2.zero);
            Pointer("Pass",EventType.MouseDrag,new Vector2(-20,0));
            host.MatchTick();
            string softPass=root.Q<Button>("Pass").text;
            Pointer("Pass",EventType.MouseDrag,new Vector2(-60,0));
            host.MatchTick();
            Assert.AreNotEqual(softPass,root.Q<Button>("Pass").text);
            StringAssert.Contains("100%",root.Q<Button>("Pass").text);
            yield return Frame("ME24Pass");
            Pointer("Pass",EventType.MouseUp,new Vector2(-60,0));
            Assert.AreEqual(1,quickDelivery.userPasses);
            var oneTouch=FullMatch.ReceptionDrill(872101);
            host.LoadControlSample(oneTouch);
            yield return null; yield return null;
            for(int i=0;i<40 && !oneTouch.CanPrepareTouch;i++) host.MatchTick();
            Assert.True(oneTouch.CanPrepareTouch);
            yield return Frame("ME23Receive");
            Aim(-44,0);
            Pointer("ReceivePass",EventType.MouseDown,Vector2.zero);
            Pointer("ReceivePass",EventType.MouseUp,Vector2.zero);
            Assert.True(oneTouch.kickQueuedV1);
            for(int i=0;i<100 && oneTouch.decisions==0;i++) host.MatchTick();
            Assert.AreEqual(1,oneTouch.userPasses);
            var wideTrap=FullMatch.TrapDrill(872101);
            host.LoadControlSample(wideTrap);
            yield return null; yield return null;
            Pointer("Shield",EventType.MouseDown,Vector2.zero);
            yield return DuelTicks(14);
            Assert.Positive(wideTrap.doublesV1);
            yield return Frame("ME23Trap");
            Pointer("Shield",EventType.MouseUp,Vector2.zero);
            var screenDuel=FullMatch.DefenderDrill(910201,DefenderStyle.Screen);
            Assert.True(screenDuel.Choose(MatchAction.Carry,0,450));
            host.LoadControlSample(screenDuel);
            yield return null; yield return null;
            yield return DuelTicks(30);
            Assert.AreEqual(SlideResult.None,screenDuel.slideV1.result);
            yield return Frame("ME18Screen");
            foreach(var delivery66 in new[]{MatchAction.Lob,MatchAction.Through,MatchAction.Loft,MatchAction.Driven,MatchAction.Early,MatchAction.Low})
            {
                var sample66=FullMatch.Start(872101,delivery66==MatchAction.Lob ? Situation.Escape : Situation.Cross);
                host.LoadControlSample(sample66);
                yield return null; yield return null;
                if(delivery66==MatchAction.Lob) yield return Frame("ME66Lob");
                if(delivery66==MatchAction.Loft) yield return Frame("ME66Cross");
                if(delivery66 is MatchAction.Driven or MatchAction.Early or MatchAction.Low)
                {
                    Tap("Deliveries"); yield return null;
                    if(delivery66==MatchAction.Driven) yield return Frame("ME66Types");
                }
                string pad66=delivery66.ToString();
                Pointer(pad66,EventType.MouseDown,Vector2.zero);
                Pointer(pad66,EventType.MouseDrag,new Vector2(-30,-36));
                Pointer(pad66,EventType.MouseUp,new Vector2(-30,-36));
                Assert.AreEqual(delivery66,sample66.lastMove);
                Assert.False(sample66.pending);
            }
            var shoulder=FullMatch.Start(872101,Situation.Escape);
            shoulder.squad[14].x=shoulder.x+530;
            shoulder.squad[14].y=shoulder.y;
            shoulder.squad[14].vx=-60;
            shoulder.squad[FullMatch.User].faceX=-100;
            shoulder.squad[FullMatch.User].faceY=0;
            shoulder.strength=90;
            Assert.True(shoulder.Choose(MatchAction.Shield));
            host.LoadControlSample(shoulder);
            yield return null; yield return null;
            yield return DuelTicks(7);
            Assert.True(shoulder.shield);
            yield return Frame("ME17Shoulder");
            var chop=FullMatch.ChopDrill(872101);
            host.LoadControlSample(chop);
            yield return null; yield return null;
            Pointer("Stick",EventType.MouseDown,Vector2.zero);
            Pointer("Stick",EventType.MouseDrag,new Vector2(0,-55));
            Pointer("Carry",EventType.MouseDown,Vector2.zero);
            Pointer("Carry",EventType.MouseUp,Vector2.zero);
            yield return DuelTicks(15);
            Assert.True(chop.Sliding);
            yield return Frame("ME16Read");
            // The mouse adapter has one pointer. Reacquire after TOUCH captured it.
            Pointer("Stick",EventType.MouseDown,Vector2.zero);
            Pointer("Stick",EventType.MouseDrag,new Vector2(-55,0));
            yield return DuelTicks(14);
            Assert.True(chop.CuttingAcross,$"tick {chop.tick} steer {chop.steerX} phase {chop.slideV1.result} cut {chop.slideV1.chop}");
            yield return Frame("ME16Chop");
            yield return DuelTicks(19);
            Assert.AreEqual(SlideResult.Chopped,chop.slideV1.result);
            yield return Frame("ME16Exit");
            Pointer("Stick",EventType.MouseUp,Vector2.zero);
            var slider=FullMatch.Start(872101,Situation.Press);
            host.LoadControlSample(slider);
            yield return Frame("ME16Defend");
            Pointer("ScanRight",EventType.MouseDown,Vector2.zero);
            host.MatchTick();
            yield return Frame("ME20Scan");
            Pointer("ScanRight",EventType.MouseUp,Vector2.zero);
            Tap("Slide");
            yield return DuelTicks(12);
            Assert.AreEqual(1,slider.tackles);
            yield return Frame("ME16Slide");
            yield return DuelTicks(18);
            var approach=FullMatch.Start(872101);
            approach.hold=0; approach.restart=Restart.None;
            approach.owner=-1; approach.lastKicker=7; approach.receiver=FullMatch.User;
            approach.duration=75; approach.originX=approach.x=0;
            approach.targetX=approach.squad[FullMatch.User].x=21000;
            approach.originY=approach.y=approach.targetY=approach.squad[FullMatch.User].y=9000;
            for(int i=0;i<22;i++) if(i!=FullMatch.User) approach.recovery[i]=90;
            host.LoadControlSample(approach);
            host.MatchTick();
            Assert.AreEqual(3,approach.flight,"Fast forward stops at the reading window");
            host.MatchTick();
            Assert.AreEqual(4,approach.flight);
            var delivery=JsonUtility.ToJson(approach);
            yield return Frame("IncomingPass");
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ReceiveTouch").style.display.value);
            Pointer("ScanLeft",EventType.MouseDown,Vector2.zero);
            host.MatchTick();
            Assert.True(approach.readIncoming);
            Pointer("ScanLeft",EventType.MouseUp,Vector2.zero);
            for(int i=0;i<75 && !approach.pending;i++) host.MatchTick();
            Assert.True(approach.pending);
            Assert.AreEqual(FullMatch.User,approach.owner);
            approach.squad[1].x=29000; approach.squad[1].y=40500;
            approach.squad[FullMatch.User].y=approach.y=36000;
            approach.recovery[1]=0;
            Assert.True(approach.Deliver(1,MatchAction.Pass,75));
            host.LoadControlSample(approach);
            host.MatchTick();
            Assert.True(approach.ChoosingRun);
            yield return Frame("OutsideRun");
            var link=FullMatch.Start(872101);
            link.hold=0; link.restart=Restart.None; link.team=0; link.owner=FullMatch.User;
            link.pending=link.keyMoments=true;
            for(int i=0;i<22;i++) link.squad[i].y=i<11 ? 0 : 44000;
            link.x=link.squad[FullMatch.User].x=8000;
            link.squad[7].x=0;
            link.y=link.squad[FullMatch.User].y=link.squad[7].y=20000;
            Assert.True(link.Deliver(7,MatchAction.Pass,75));
            host.LoadControlSample(link);
            for(int i=0;i<60 && link.owner<0;i++) host.MatchTick();
            Assert.AreEqual(7,link.owner);
            Assert.AreEqual("WIDE",root.Q<Button>("CameraMode").text);
            yield return Frame("OneTwoRun");
            StringAssert.Contains("LEFT",root.Q<Label>("MatchCue").text);
            Tap("Signal");
            Assert.True(link.returnCalledV1);
            for(int i=0;i<40 && link.owner==7;i++) host.MatchTick();
            Assert.True(link.returningV1);
            yield return Frame("OneTwoReturn");
            for(int i=0;i<80 && !link.pending;i++)
            {
                host.MatchTick();
                Assert.AreEqual("WIDE",root.Q<Button>("CameraMode").text);
            }
            Assert.True(link.pending);
            Assert.AreEqual(FullMatch.User,link.owner);
            var reportSample=FullMatch.Start(872101);
            reportSample.goals[0]=1;
            reportSample.userPasses=reportSample.completed=3;
            reportSample.createdShotsV1=2; reportSample.assistsV1=1;
            reportSample.periodTick=FullMatch.Hz*60*24;
            reportSample.shots[0]=3; reportSample.shots[1]=2;
            reportSample.passes[0]=112; reportSample.passes[1]=109;
            reportSample.news="First half";
            host.LoadControlSample(reportSample);
            Tap("PauseFixture");
            yield return Frame("ME08Creation");
            var late=FullMatch.Start(872101);
            late.period=2; late.periodTick=37*60*FullMatch.Hz;
            late.goals[1]=1;
            host.LoadControlSample(late);
            host.MatchTick();
            Assert.True(late.TacticalNotice);
            StringAssert.Contains("BEHIND",root.Q<Label>("MatchCue").text);
            yield return Frame("ME11Push");
            Tap("PauseFixture");
            yield return Frame("ME11Plans");
            var runSample=FullMatch.Start(872101);
            runSample.movementV1=new MovementReport { links=new RunLink[33],offers=4,process=300,
                reached=2,best=85,minute=12,passer=9,offsideMinute=24 };
            runSample.movementV1.links[9]=new RunLink { available=4,recognised=3,selected=2,reached=2 };
            host.LoadControlSample(runSample);
            Tap("PauseFixture");
            yield return Frame("ME12Movement");
            runSample.flankV1=new FlankReport { decoys=1,lastOutlet=9,recoveries=1,lastThreat=20,anticipations=1 };
            host.LoadControlSample(runSample);
            Tap("PauseFixture");
            yield return Frame("ME13Flank");
            var lateGoal=FullMatch.Start(872101);
            lateGoal.period=2; lateGoal.periodTick=42*60*FullMatch.Hz;
            lateGoal.goals[0]=1; lateGoal.celebrate=true; lateGoal.hold=80;
            lateGoal.restart=Restart.None; lateGoal.lastKicker=6; lateGoal.team=0; lateGoal.owner=-1;
            lateGoal.squad[6].x=1300; lateGoal.squad[6].y=-40000;
            lateGoal.squad[8].x=3400; lateGoal.squad[8].y=-41600;
            lateGoal.squad[14].x=-1200; lateGoal.squad[14].y=-42100;
            host.LoadControlSample(lateGoal);
            yield return Frame("ME14Goal");
            var winner=FullMatch.Start(872101);
            winner.period=2; winner.periodTick=42*60*FullMatch.Hz;
            // Start() positions both sides for the first half. Change ends before staging the shot.
            for(int i=0;i<22;i++)
            {
                winner.squad[i].x*=-1;
                winner.squad[i].y*=-1;
                winner.squad[i].faceY=winner.Direction(i/11);
            }
            winner.owner=winner.receiver=-1; winner.hold=0; winner.restart=Restart.None;
            winner.team=0; winner.lastKicker=6; winner.lastMove=MatchAction.Shoot;
            winner.originY=winner.y=-37711; winner.targetY=-52111;
            winner.targetX=-2900; winner.rise=1450; winner.duration=32; winner.shot=true;
            winner.squad[6].x=0; winner.squad[6].y=winner.y;
            winner.squad[8].x=2500; winner.squad[8].y=winner.y-1200;
            winner.squad[14].x=-2600; winner.squad[14].y=winner.y-1800;
            winner.squad[11].x=2200; winner.squad[11].y=-49000;
            for(int i=11;i<22;i++) winner.recovery[i]=60;
            host.LoadControlSample(winner);
            for(int i=0;i<50 && !winner.celebrate;i++) host.MatchTick();
            Assert.True(winner.celebrate);
            var frozenGoal=JsonUtility.ToJson(winner);
            bool filmGoal=System.Environment.GetEnvironmentVariable("TOUCHLINE_REPLAY_MOVIE")=="1";
            if(filmGoal) Directory.CreateDirectory("Logs/ME15Film");
            for(int i=0;i<32;i++)
            {
                host.MatchTick();
                if(filmGoal && i%2==1) yield return Frame($"ME15Film/{i/2:000}",2);
            }
            StringAssert.Contains("REPLAY",root.Q<Label>("DecisionClock").text);
            Assert.AreEqual(frozenGoal,JsonUtility.ToJson(winner));
            yield return Frame("ME15Replay");
            for(int i=32;i<176;i++)
            {
                host.MatchTick();
                if(filmGoal && i%2==1) yield return Frame($"ME15Film/{i/2:000}",2);
                if(i==118) yield return Frame("ME15Team");
                if(i==169) yield return Frame("ME15Close");
            }
            Assert.True(winner.celebrate);
            Tap("SkipGoal");
            Assert.AreEqual(Restart.Kickoff,winner.restart);
            Assert.AreEqual(1,winner.goals[0]);
            var volley=JsonUtility.FromJson<FullMatch>(delivery);
            host.LoadControlSample(volley);
            yield return null; yield return null;
            Aim(-30,-15);
            Pointer("ReceiveShot",EventType.MouseDown,Vector2.zero);
            Pointer("ReceiveShot",EventType.MouseUp,Vector2.zero);
            Assert.True(volley.kickQueuedV1);
            host.MatchTick();
            yield return Frame("ME20Strike");
            for(int i=0;i<80 && volley.decisions==0;i++) host.MatchTick();
            Assert.AreEqual(1,volley.shots[0]);
            var heldScan=JsonUtility.FromJson<FullMatch>(delivery);
            host.LoadControlSample(heldScan);
            yield return null; yield return null;
            var heldButton=root.Q("ScanLeft");
            Pointer("ScanLeft",EventType.MouseDown,Vector2.zero);
            for(int i=0;i<80 && !heldScan.pending;i++) host.MatchTick();
            Assert.True(heldScan.pending);
            Assert.AreSame(heldButton,root.Q("ScanLeft"),"Keep the captured shoulder through receipt");
            Pointer("ScanLeft",EventType.MouseUp,Vector2.zero);
            var early=JsonUtility.FromJson<FullMatch>(delivery);
            host.LoadControlSample(early);
            yield return null; yield return null;
            Aim(-44,0);
            Pointer("ReceiveTouch",EventType.MouseDown,Vector2.zero);
            Pointer("ReceiveTouch",EventType.MouseUp,new Vector2(27,-6));
            Assert.True(early.TouchPrepared);
            Assert.Less(early.firstSideV1,0);
            host.MatchTick();
            yield return Frame("PreparedTouch");
            for(int i=0;i<80 && early.decisions==0;i++) host.MatchTick();
            Assert.True(early.ControllingTouch);
            Assert.Less(early.carryX,0);
            Assert.AreEqual(1,early.decisions);
            var read=FullMatch.Start(872101,Situation.Escape);
            for(int i=0;i<22;i++) if(i!=6 && i!=7 && i!=14 && i!=11) read.cards[i]=2;
            read.squad[7].x=read.x-10500; read.squad[7].y=read.y+1700;
            read.squad[7].vx=-30; read.squad[7].vy=50;
            read.squad[14].x=read.x-4200; read.squad[14].y=read.y+2700;
            read.squad[14].vx=83;
            host.LoadControlSample(read);
            yield return null; yield return null;
            Pointer("ScanLeft",EventType.MouseDown,Vector2.zero);
            for(int i=0;i<9;i++) host.MatchTick();
            yield return Frame("ShoulderRead");
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ScanRunner").style.display.value);
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ScanPressure").style.display.value);
            Assert.Greater(read.decisionElapsed,.14);
            // Continue the sweep past the near marker to a second, farther opponent.
            read.squad[14].x=read.x+9000;
            read.cards[15]=0;
            read.squad[15].x=read.x-8400;
            read.squad[15].y=read.y+5400;
            host.MatchTick();
            StringAssert.Contains("10.0",root.Q<Label>("ScanPressure").text);
            Pointer("ScanLeft",EventType.MouseUp,Vector2.zero);
            read.squad[7].x+=3000;
            host.MatchTick();
            Assert.AreEqual(DisplayStyle.None,root.Q("ScanRunner").style.display.value);
            StringAssert.Contains("#8",root.Q<Button>("Pass").text);
            StringAssert.Contains("SAW LEFT CLOSING  5.0",root.Q<Label>("MatchCue").text);
            yield return Frame("LastPressure");
            Pointer("Pass",EventType.MouseDown,Vector2.zero);
            Pointer("Pass",EventType.MouseUp,Vector2.zero);
            Assert.True(read.scannedPass);
            Assert.AreEqual(7,read.receiver);
            Assert.AreEqual(read.originX-10500-30*PassDrill.Reaction,read.requestedPassX);
            Assert.LessOrEqual(Mathf.Abs(read.targetX-read.requestedPassX),read.deliverySpread);
            Assert.Less(read.deliverySpread,read.DeliveryError(MatchAction.Pass,10000,false));
            foreach(var move in new[]{MatchAction.Shield,MatchAction.Carry,MatchAction.Tackle})
            {
                bool tackle=move==MatchAction.Tackle;
                var duel=FullMatch.Start(872101,tackle ? Situation.Press : Situation.Escape);
                if(tackle)
                {
                    Assert.True(duel.Choose(MatchAction.Contain));
                    for(int j=0;j<30;j++) duel.Step();
                }
                Assert.True(duel.Choose(move,0,1000));
                if(move==MatchAction.Shield) duel.steerX=-1000;
                for(int j=0;j<(tackle ? 6 : move==MatchAction.Carry ? 5 : 12);j++) duel.Step();
                host.LoadControlSample(duel);
                host.MatchTick();
                if(tackle) Assert.True(duel.poked);
                else Assert.True(duel.ControllingTouch);
                yield return Frame("Duel"+move);
                Assert.AreEqual(DisplayStyle.None,root.Q<Button>("Signal").style.display.value);
            }
            // Cross the old camera threshold from either side. A 2 cm step
            // should never cause a jump in framing or change the saved replay.
            foreach(int sign in new[]{-1,1})
            {
                var wing=FullMatch.Start(872101,Situation.Escape);
                wing.pending=false;
                wing.squad[FullMatch.User].x=sign*21990;
                host.RenderMotionSample(wing);
                var eye=Camera.main;
                var start=eye.transform.position;
                var heading=eye.transform.rotation;
                float lens=eye.fieldOfView;
                wing.squad[FullMatch.User].x=sign*22010;
                var beforeWing=JsonUtility.ToJson(wing);
                host.RenderMotionSample(wing);
                Assert.AreEqual(beforeWing,JsonUtility.ToJson(wing));
                Assert.Less(Vector3.Distance(start,eye.transform.position),.12f);
                Assert.Less(Quaternion.Angle(heading,eye.transform.rotation),.5f);
                Assert.Less(Mathf.Abs(lens-eye.fieldOfView),.1f);
                Assert.That(lens,Is.InRange(64f,66f));
            }
            foreach(var skill in new[]{DribbleMove.BodyFeint,DribbleMove.Stepover,DribbleMove.Cut,DribbleMove.StopGo})
            {
                var sample=FullMatch.Start(872101,Situation.Escape);
                host.LoadControlSample(sample);
                yield return null;
                var tab=new Vector2(skill==DribbleMove.Cut ? -74 : skill==DribbleMove.StopGo ? 74 : 0,-57);
                if(skill==DribbleMove.BodyFeint)
                {
                    Pointer("Feint",EventType.MouseDown,Vector2.zero);
                    Pointer("Feint",EventType.MouseDrag,tab);
                    Pointer("Feint",EventType.MouseUp,Vector2.zero);
                    Assert.True(sample.pending);
                    tab=Vector2.zero;
                }
                Pointer("Feint",EventType.MouseDown,Vector2.zero);
                Pointer("Feint",EventType.MouseDrag,tab);
                if(skill==DribbleMove.Stepover) yield return Frame("TechniqueSelector");
                Pointer("Feint",EventType.MouseUp,tab);
                Assert.AreEqual(skill,sample.dribbleMove);
                Assert.AreEqual(1,sample.decisions);
                for(int j=0;j<sample.feintUntil/2;j++) host.MatchTick();
                Assert.True(sample.ShowingFeint);
                yield return Frame("Technique"+skill);
            }
            foreach(var response in new[]{MarkerRead.Shift,MarkerRead.Hold,MarkerRead.Step})
            {
                var feint=FullMatch.Start(872101,Situation.Escape);
                if(response==MarkerRead.Step) feint.squad[14].x=feint.x;
                Assert.True(feint.Choose(MatchAction.Feint,response==MarkerRead.Hold ? -900 : 900,600));
                for(int j=0;j<9;j++) feint.Step();
                host.LoadControlSample(feint);
                host.MatchTick();
                Assert.True(feint.ShowingFeint && feint.MarkerCommitted);
                Assert.AreEqual(response,feint.feintRead);
                yield return Frame("Read"+response);
            }
            foreach(bool contact in new[]{true,false})
            {
                var turn=FullMatch.Start(872101,Situation.Escape);
                turn.tick=turn.age=1;
                Assert.True(turn.Choose(MatchAction.Carry,contact ? 0 : 1000,contact ? 1000 : 0));
                turn.squad[FullMatch.User].vy=contact ? 76 : 0;
                turn.squad[FullMatch.User].vx=contact ? 40 : 100;
                if(contact)
                {
                    turn.squad[14].x=turn.x+530; turn.squad[14].y=turn.y;
                    turn.squad[14].vx=-40; turn.squad[14].vy=76;
                }
                turn.Step();
                host.LoadControlSample(turn);
                host.MatchTick();
                Assert.True(turn.ControllingTouch);
                yield return Frame(contact ? "ShoulderDuel" : "CarryTurn");
                if(!contact) continue;
                var cue=root.Q("DuelBall");
                Assert.AreEqual(DisplayStyle.Flex,cue.style.display.value);
                var visibleBall=GameObject.Find("Ball(Clone)").transform;
                var screenPoint=Camera.main.WorldToViewportPoint(visibleBall.position);
                Assert.That(screenPoint.y,Is.InRange(.28f,.78f));
                Assert.That(screenPoint.x,Is.InRange(.1f,.9f));
                var centre=cue.worldBound.center;
                var bounds=cue.parent.worldBound;
                Assert.That(centre.x,Is.EqualTo(bounds.x+screenPoint.x*bounds.width).Within(2));
                Assert.That(centre.y,Is.EqualTo(bounds.y+(1-screenPoint.y)*bounds.height).Within(2));
                float SoleHeight(Transform boot) => Mathf.Min(
                    boot.TransformPoint(new Vector3(0,-.099f,-.072f)).y,
                    boot.TransformPoint(new Vector3(0,-.099f,.2f)).y);
                float lowest=float.MaxValue;
                foreach(var joint in actor.GetComponentsInChildren<Transform>())
                    if(joint.name=="Boot") lowest=Mathf.Min(lowest,SoleHeight(joint));
                Assert.That(lowest-actor.position.y,Is.InRange(-.01f,.045f));
                float high=Camera.main.transform.position.y;
                var defender=GameObject.Find("Footballer 1/Spine").transform;
                float brace=defender.localPosition.y;
                var state=JsonUtility.ToJson(turn);
                host.RenderMotionSample(turn);
                Assert.AreEqual(state,JsonUtility.ToJson(turn));
                // A second presser in contact range must not stack another
                // shoulder response on the carrier. Keep the first marker closer.
                var spine=actor.Find("Spine");
                var single=spine.localRotation;
                var second=turn.squad[15];
                var carrier=turn.squad[FullMatch.User];
                Assert.Less(Vector3.Distance(actor.position,defender.parent.position),.75f);
                turn.squad[15].x=carrier.x-750;
                turn.squad[15].y=carrier.y;
                host.RenderMotionSample(turn);
                Assert.Less(Quaternion.Angle(single,spine.localRotation),.1f,"Stacked contact poses");
                turn.squad[15]=second;
                host.RenderMotionSample(turn,reduced:true);
                var fixedView=Camera.main.transform.position;
                Assert.Less(fixedView.y,high-1);
                Assert.AreEqual(DisplayStyle.Flex,cue.style.display.value);
                turn.squad[14].x+=6000;
                host.RenderMotionSample(turn,reduced:true);
                Assert.AreEqual(fixedView,Camera.main.transform.position);
                host.RenderMotionSample(turn);
                Assert.Less(Camera.main.transform.position.y,high-1);
                Assert.Greater(defender.localPosition.y,brace+.03f);
                yield return Frame("DuelClear");
                Assert.AreEqual(DisplayStyle.None,cue.style.display.value);
            }
            foreach(bool keeper in new[]{true,false})
            {
                var strike=FullMatch.Start(872101);
                strike.hold=0; strike.restart=Restart.None;
                strike.owner=strike.receiver=-1; strike.team=0; strike.tick=100;
                strike.lastKicker=FullMatch.User; strike.lastMove=MatchAction.Shoot; strike.shot=true;
                strike.originY=37711; strike.targetY=52111; strike.y=49231;
                strike.duration=30; strike.flight=24; strike.rise=keeper ? 1300 : 200;
                strike.squad[6].y=strike.originY; strike.squad[6].x=0;
                strike.squad[11].x=keeper ? -980 : 1800;
                strike.squad[11].y=49711;
                if(!keeper) { strike.squad[14].x=-320; strike.squad[14].y=49711; }
                host.LoadControlSample(strike);
                host.MatchTick();
                Assert.True(strike.FollowingShot);
                Assert.AreEqual(!keeper,strike.LiveBlock);
                yield return Frame(keeper ? "GloveContact" : "ShotBlock");
                for(int j=0;j<14;j++) host.MatchTick();
                if(!keeper)
                {
                    Assert.True(host.ShowingSetback);
                    int wonTick=strike.tick;
                    for(int j=0;j<18;j++) host.MatchTick();
                    Assert.AreEqual(wonTick,strike.tick);
                }
                yield return Frame(keeper ? "KeeperLanding" : "BlockRace");
            }
            foreach(string kind in new[]{"Tackled","MissedTackle","Intercepted","Saved","Wide"})
            {
                var sample=FullMatch.Start(872101,kind=="MissedTackle" ? Situation.Press :
                    kind=="Saved" || kind=="Wide" ? Situation.Penalty : Situation.Escape);
                if(kind=="Tackled" || kind=="Intercepted")
                {
                    sample.squad[14].x=sample.x;
                    sample.squad[14].y=sample.y+220;
                    sample.age=28;
                }
                host.LoadControlSample(sample);
                yield return null; yield return null;
                if(kind=="MissedTackle") Tap("Tackle");
                else if(kind=="Tackled") {
                    Pointer("Carry",EventType.MouseDown,Vector2.zero);
                    Pointer("Carry",EventType.MouseUp,Vector2.zero);
                }
                else if(kind=="Intercepted") {
                    Pointer("Pass",EventType.MouseDown,Vector2.zero);
                    Pointer("Pass",EventType.MouseUp,Vector2.zero);
                }
                else {
                    Tap("Shoot"); yield return null; yield return null;
                    Charge(45); Fire();
                    if(kind=="Wide") sample.targetX=4600;
                }
                for(int i=0;i<200 && !host.ShowingSetback;i++) host.MatchTick();
                Assert.True(host.ShowingSetback,kind);
                int frozen=sample.tick;
                for(int i=0;i<24;i++) host.MatchTick();
                Assert.AreEqual(frozen,sample.tick);
                Assert.AreEqual(DisplayStyle.None,root.Q("MatchPad").style.display.value);
                yield return Frame("After"+kind);
                for(int i=0;i<45;i++) host.MatchTick();
                Assert.True(host.ShowingSetback,kind);
                Assert.AreEqual(frozen,sample.tick);
                if(kind=="Intercepted") yield return Frame("Interception67");
                for(int i=0;i<36;i++) host.MatchTick();
                Assert.False(host.ShowingSetback);
            }
            foreach(int side67 in new[]{-1,1})
            {
                var pass67=FullMatch.Start(872101,Situation.Escape);
                host.LoadControlSample(pass67);
                yield return null; yield return null;
                Aim(side67*42,0);
                host.MatchTick();
                Assert.AreEqual(DisplayStyle.Flex,root.Q("PassGuide").style.display.value);
                Pointer("Pass",EventType.MouseDown,Vector2.zero);
                host.MatchTick();
                Assert.AreEqual(DisplayStyle.Flex,root.Q("PassGuide").style.display.value);
                if(side67==1) yield return Frame("PassAim67");
                Pointer("Pass",EventType.MouseUp,Vector2.zero);
                Assert.Greater(side67*(pass67.requestedPassX-pass67.originX),0);
            }
            var bench67=FullMatch.Start(872101);
            bench67.minuteLimit=30;
            bench67.tick=bench67.periodTick=29*60*FullMatch.Hz;
            host.LoadControlSample(bench67);
            yield return null; yield return null;
            StringAssert.Contains("SUB IN 1 MIN",root.Q<Label>("LiveRating").text);
            yield return Frame("Rating67");
            bench67.tick=bench67.periodTick=30*60*FullMatch.Hz-1;
            host.MatchTick();
            Assert.False(bench67.Manual);
            Assert.IsNull(root.Q("Stick"));
            yield return Frame("Off67");
            Tap("SkipToResult");
            for(int frame67=0;frame67<200 && !bench67.finished;frame67++) host.MatchTick();
            Assert.True(bench67.finished);
            Assert.AreEqual(30,bench67.offMinute);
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
            if(oldLedger.Length==0) PlayerPrefs.DeleteKey(ledgerKey); else PlayerPrefs.SetString(ledgerKey,oldLedger);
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
