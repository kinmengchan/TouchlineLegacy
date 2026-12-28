using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class EyeTests
{
    [UnityTest, Explicit("Use scripts/unity.sh EyeCapture with graphics")]
    public IEnumerator CaptureEye()
    {
#if UNITY_EDITOR
        var panel=UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Project/Settings/MobilePanel.asset");
        var before=panel.targetTexture;
        var active=RenderTexture.active;
        var target=new RenderTexture(780,1688,24);
        var pixels=new Texture2D(780,1688,TextureFormat.RGB24,false);
        float delta=Time.captureDeltaTime;
        try
        {
            Time.captureDeltaTime=1f/60;
            target.Create();
            panel.targetTexture=target;
            yield return SceneManager.LoadSceneAsync("Match2D");
            var host=Object.FindAnyObjectByType<Touchline.Presentation.FoundationScreen>();
            host.ManualPlayback=true;
            var root=Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
            for(int i=0;i<10;i++) yield return null;
            host.SendMessage("OnApplicationPause",true);
            Submit("Timing");
            Submit("Resume");
            for(int flank=0;flank<2;flank++)
            {
                if (flank==1)
                {
                    using var e=NavigationSubmitEvent.GetPooled();
                    var button=root.Q<Button>("Flank");
                    e.target=button;
                    button.SendEvent(e);
                    yield return null;
                }
                Assert.IsTrue(Camera.main.orthographic);
                host.PlaybackTick(true);
                var shoulder=root.Q(flank==0 ? "ShoulderLeft" : "ShoulderRight");
                using(var down=PointerDownEvent.GetPooled(new Event { type=EventType.MouseDown,button=0 }))
                {
                    down.target=shoulder;
                    shoulder.SendEvent(down);
                }
                Assert.IsFalse(Camera.main.orthographic,"voluntary check");
                for(int i=0;i<5;i++) yield return null;
                Capture("Scan-"+flank);
                for(int i=0;i<27;i++) host.PlaybackTick(false);
                using(var up=PointerUpEvent.GetPooled(new Event { type=EventType.MouseUp,button=0 }))
                {
                    up.target=shoulder;
                    shoulder.SendEvent(up);
                }
                Assert.IsFalse(Camera.main.orthographic,"no receiving view");
                for(int i=0;i<5;i++) yield return null;
                Assert.AreEqual(1.68f,Camera.main.transform.position.y,.001f);
                Assert.AreEqual(0,Camera.main.transform.right.y,.001f);
                Assert.AreEqual(flank==0 ? 1 : -1,Mathf.Sign(Camera.main.transform.position.x));
                Assert.IsNotNull(Camera.main.targetTexture);
                Capture("Eye-"+flank);
                var shoot=root.Q("FirstShoot").worldBound;
                float scale=target.width/root.worldBound.width;
                int letters=0;
                for(int y=(int)((shoot.center.y-9)*scale);y<(shoot.center.y+9)*scale;y++)
                for(int x=(int)((shoot.xMin+5)*scale);x<(shoot.xMax-5)*scale;x++)
                {
                    var pixel=pixels.GetPixel(x,target.height-1-y);
                    if (pixel.r>.8f && pixel.g>.8f && pixel.b>.8f) letters++;
                }
                Assert.Greater(letters,100,"Shoot label missing or corrupted");
                var pad=root.Q("TouchPad");
                using(var press=PointerDownEvent.GetPooled(new Event { type=EventType.MouseDown,button=0 }))
                {
                    press.target=pad;
                    pad.SendEvent(press);
                }
                using(var move=PointerMoveEvent.GetPooled(new Event {
                    type=EventType.MouseDrag,button=0,mousePosition=new Vector2(10,-45) }))
                {
                    move.target=pad;
                    pad.SendEvent(move);
                }
                for(int i=0;i<4;i++) yield return null;
                Capture("Drag-"+flank);
                Assert.AreEqual(DisplayStyle.Flex,root.Q("Landing").style.display.value);
                host.SendMessage("OnApplicationPause",true);
                Assert.AreEqual(DisplayStyle.None,root.Q("Landing").style.display.value);
                using (var resume=NavigationSubmitEvent.GetPooled())
                {
                    var button=root.Q<Button>("Resume");
                    resume.target=button;
                    button.SendEvent(resume);
                }
                Assert.AreEqual(DisplayStyle.Flex,root.Q("PlayOn").style.display.value);
                for(int i=0;i<180;i++) host.PlaybackTick(false);
                Assert.IsFalse(Camera.main.orthographic,"window dropped before three seconds");
                for(int i=0;i<160 && !Camera.main.orthographic;i++) host.PlaybackTick(false);
                Assert.AreEqual(DisplayStyle.None,root.Q("PlayOn").style.display.value);
                Assert.IsTrue(Camera.main.orthographic,"no return to pitch");
                Assert.IsNull(Camera.main.targetTexture);
                for(int i=0;i<5;i++) yield return null;
                Assert.AreEqual(DisplayStyle.None,root.Q("Shoulders").style.display.value);
                Capture("Return-"+flank);
            }

            void Submit(string name)
            {
                var b=root.Q<Button>(name);
                using var e=NavigationSubmitEvent.GetPooled();
                e.target=b;
                b.SendEvent(e);
            }
            host.SendMessage("OnApplicationPause",true);
            Submit("Timing");
            Submit("Timing");
            Submit("Resume");
            Submit("Ready");
            host.PlaybackTick(true);
            for(int i=0;i<27;i++) host.PlaybackTick(false);
            var phase=root.Q<Button>("PlayOn");
            StringAssert.Contains("RECEIVE",phase.text);
            for(int i=0;i<480;i++) host.PlaybackTick(false);
            StringAssert.Contains("CHOOSE",phase.text);
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ReceiveControls").style.display.value);
            Submit("ViewToggle");
            for(int i=0;i<6;i++) yield return null;
            Assert.Greater(Camera.main.transform.position.y,2f);
            Capture("Behind");
            Capture("GuidedChoice");
            Tap("FirstShoot");
            for(int i=0;i<4;i++) yield return null;
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ShotSight").resolvedStyle.display);
            Submit("MethodFinesse");
            Submit("MorePower");
            Submit("MorePower");
            var shot=root.Q("FirstShoot");
            var start=shot.worldBound.center;
            var end=start+new Vector2(40,-170);
            using(var e=PointerDownEvent.GetPooled(new Event {type=EventType.MouseDown,button=0,mousePosition=start}))
            {
                e.target=shot;
                shot.SendEvent(e);
            }
            using(var e=PointerMoveEvent.GetPooled(new Event {type=EventType.MouseDrag,button=0,mousePosition=end}))
            {
                e.target=shot;
                shot.SendEvent(e);
            }
            for(int i=0;i<5;i++) yield return null;
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ShotSight").style.display.value);
            Capture("AimShot");
            using(var e=PointerUpEvent.GetPooled(new Event {type=EventType.MouseUp,button=0,mousePosition=end}))
            {
                e.target=shot;
                shot.SendEvent(e);
            }
            StringAssert.Contains("SHOT QUEUED",root.Q<Label>("Intent").text);
            for(int i=0;i<75;i++) host.PlaybackTick(false);
            for(int i=0;i<5;i++) yield return null;
            Capture("ShotFlight");
            for(int i=0;i<180 && !Camera.main.orthographic;i++) host.PlaybackTick(false);
            Assert.AreEqual(DisplayStyle.Flex,root.Q("ReplayShot").style.display.value);
            var result=root.Q<Label>(className:"brief-body").text;
            StringAssert.Contains("Right",result);
            StringAssert.Contains("Finesse  85%",result);
            StringAssert.Contains("High Right",result);
            Submit("ReplayShot");
            for(int i=0;i<148;i++) host.PlaybackTick(false);
            for(int i=0;i<5;i++) yield return null;
            Capture("ShotReplay");
            Submit("ViewToggle");
            host.PlaybackTick(false);
            Assert.AreEqual(1.68f,Camera.main.transform.position.y,.001f);
            Submit("StopReplay");
            Assert.IsTrue(Camera.main.orthographic);
            Assert.AreEqual(result,root.Q<Label>(className:"brief-body").text);
            Submit("Ready");
            Assert.AreEqual(DisplayStyle.None,root.Q("ReplayShot").style.display.value);
            void Tap(string name,float dx=0,float dy=0)
            {
                var action=root.Q(name);
                var tap=action.worldBound.center+new Vector2(dx,dy);
                using var down=PointerDownEvent.GetPooled(new Event {type=EventType.MouseDown,button=0,mousePosition=tap});
                down.target=action;
                action.SendEvent(down);
                using var up=PointerUpEvent.GetPooled(new Event {type=EventType.MouseUp,button=0,mousePosition=tap});
                up.target=action;
                action.SendEvent(up);
            }
            // Charge using the same second hold and left stick as the full match.
            host.PlaybackTick(true);
            for(int i=0;i<480;i++) host.PlaybackTick(false);
            yield return null; yield return null;
            Tap("FirstShoot");
            yield return null; yield return null;
            Tap("ReceiveStick",-30,-34);
            var strike=root.Q("FirstShoot");
            var pos=strike.worldBound.center;
            using(var press=PointerDownEvent.GetPooled(new Event {type=EventType.MouseDown,button=0,mousePosition=pos}))
            { press.target=strike; strike.SendEvent(press); }
            for(int i=0;i<45;i++) host.PlaybackTick(false);
            Assert.AreEqual("75%",root.Q<Label>("FirstShoot").text);
            for(int i=0;i<3;i++) yield return null;
            Capture("DrillCharge");
            using(var lift=PointerUpEvent.GetPooled(new Event {type=EventType.MouseUp,button=0,mousePosition=pos}))
            { lift.target=strike; strike.SendEvent(lift); }
            for(int i=0;i<300 && !Camera.main.orthographic;i++) host.PlaybackTick(false);
            StringAssert.Contains("High Left",root.Q<Label>(className:"brief-body").text);
            Submit("Ready");
            foreach(var follow in new[]{"Dribble","Shield","FirstShoot","FirstPass",null})
            {
                string id=follow==null ? "FirstPass" : "TouchPad";
                host.PlaybackTick(true);
                for(int i=0;i<480;i++) host.PlaybackTick(false);
                StringAssert.Contains("CHOOSE",phase.text);
                if (root.Q<Button>("ViewToggle").text=="1ST PERSON") Submit("ViewToggle");
                for(int i=0;i<5;i++) yield return null;
                if (id=="TouchPad") Capture("GuidedFirstPerson");
                Tap(id);
                host.PlaybackTick(false);
                Assert.AreEqual(DisplayStyle.None,phase.style.display.value,id+" did not commit");
                for(int i=0;i<180 && !Camera.main.orthographic;i++) host.PlaybackTick(false);
                if (follow!=null)
                {
                    StringAssert.Contains("ON BALL",phase.text);
                    Assert.IsFalse(Camera.main.orthographic);
                    if (follow=="Dribble") Submit("ViewToggle");
                    for(int i=0;i<6;i++) yield return null;
                    Assert.AreEqual(DisplayStyle.Flex,root.Q(follow).resolvedStyle.display);
                    Assert.AreEqual(DisplayStyle.None,root.Q("TouchPad").resolvedStyle.display);
                    if (follow=="Dribble") Capture("OnBall");
                    if (follow=="FirstShoot")
                    {
                        Tap("FirstShoot");
                        for(int i=0;i<4;i++) yield return null;
                        Tap("ShotSight",-88,-26);
                        Submit("MethodTrivela");
                        Submit("LessPower");
                        for(int i=0;i<5;i++) yield return null;
                        Capture("Trivela");
                    }
                    Tap(follow);
                    for(int i=0;i<180 && !Camera.main.orthographic;i++) host.PlaybackTick(false);
                    Assert.AreEqual(follow=="FirstShoot" ? DisplayStyle.Flex : DisplayStyle.None,
                        root.Q("ReplayShot").style.display.value);
                    if (follow=="FirstShoot")
                        StringAssert.Contains("Trivela  70%   /   High Left",root.Q<Label>(className:"brief-body").text);
                    if (follow=="Dribble" || follow=="Shield")
                        StringAssert.Contains(follow,root.Q<Label>(className:"brief-body").text);
                }
                Assert.IsTrue(Camera.main.orthographic,id+" never resolved");
                Submit("Ready");
            }
        }
        finally
        {
            Time.captureDeltaTime=delta;
            panel.targetTexture=before;
            RenderTexture.active=active;
            target.Release();
            Object.Destroy(pixels);
            Object.Destroy(target);
        }
        void Capture(string name)
        {
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,780,1688),0,0);
            pixels.Apply();
            RenderTexture.active=active;
            File.WriteAllBytes("Logs/"+name+".png",pixels.EncodeToPNG());
        }
#endif
    }
}
