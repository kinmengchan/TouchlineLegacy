using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // The scene and render target are private to this view. No colliders participate in play.
    internal sealed class EyeView
    {
        readonly Camera camera;
        readonly VisualElement field;
        readonly Image image=new Image { name="Eye", scaleMode=ScaleMode.StretchToFill };
        readonly Label bearing=new Label();
        readonly Label memory=new Label("LAST SEEN   /   08") { pickingMode=PickingMode.Ignore };
        ScanMemory scan;
        public Point? ReturnTarget(int now) => scan.Remaining(now)>0 ? Meeting.At(scan.Last,PassDrill.Reaction) : (Point?)null;
        public bool Assisted { get; set; }
        int shoulder;
        public void Reset() { scan=default; shoulder=0; Hide(); }
        readonly Dictionary<Color,Material> materials=new();
        readonly Transform[] players=new Transform[4];
        public bool Chase { get; set; }
        public bool Replay { get; set; }
        public FirstContact Contact { get; set; }
        float manualYaw;
        int shotFrame=-1;
        public void SetView(bool chase)
        {
            Chase=chase;
            manualYaw=0;
            CancelLook();
        }
        readonly Transform[] legs=new Transform[8];
        readonly Shader shader;
        readonly GameObject stadium=new GameObject("Glasswater stadium");
        readonly Color ink=new Color32(15,33,57,255), teal=new Color32(15,224,209,255);
        RenderTexture texture;
        Transform ball;
        readonly VisualElement strip;
        public void CancelLook()
        {
            int id=pointer;
            pointer=-1;
            if (id>=0 && strip.HasPointerCapture(id)) strip.ReleasePointer(id);
        }
        int pointer=-1;
        float yaw, origin, start;
        public bool Active => stadium && stadium.activeSelf;

        public EyeView(VisualElement field,Camera camera)
        {
            this.camera=camera;
            this.field=field;
            stadium.SetActive(false);
            shader=Resources.Load<Shader>("Stadium");
            image.StretchToParentSize();
            image.style.display=DisplayStyle.None;
            field.Add(image);
            bearing.AddToClassList("bearing");
            image.Add(bearing);
            memory.AddToClassList("sighting");
            image.Add(memory);
            strip=new VisualElement { name="LookStrip" };
            strip.Add(new Label("‹     DRAG TO LOOK     ›") { name="LookPrompt" });
            image.Add(strip);
            strip.RegisterCallback<PointerDownEvent>(e=>{
                if (pointer>=0) return;
                pointer=e.pointerId;
                origin=e.position.x;
                start=Chase ? manualYaw : yaw;
                strip.CapturePointer(pointer);
            });
            strip.RegisterCallback<PointerMoveEvent>(e=>{
                if (pointer!=e.pointerId) return;
                float next=start+(e.position.x-origin)*180/field.contentRect.width;
                if (Chase) manualYaw=next;
                else yaw=next;
            });
            void Release(int id)
            {
                if (id!=pointer) return;
                pointer=-1;
                if (strip.HasPointerCapture(id)) strip.ReleasePointer(id);
            }
            strip.RegisterCallback<PointerUpEvent>(e=>Release(e.pointerId));
            strip.RegisterCallback<PointerCancelEvent>(e=>Release(e.pointerId));
            strip.RegisterCallback<PointerCaptureOutEvent>(e=>Release(e.pointerId));
        }

        Transform Shape(Transform parent,Vector3 at,Vector3 size,Color tint,PrimitiveType type=PrimitiveType.Cube)
        {
            var obj=GameObject.CreatePrimitive(type);
            var collider=obj.GetComponent<Collider>();
            collider.enabled=false;
            Object.Destroy(collider);
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=at;
            obj.transform.localScale=size;
            if (!materials.TryGetValue(tint,out var material))
            {
                material=new Material(shader);
                material.SetColor("_Tint",tint);
                materials.Add(tint,material);
            }
            obj.GetComponent<Renderer>().sharedMaterial=material;
            return obj.transform;
        }

        void Build()
        {
            var root=stadium.transform;
            void Box(float x,float y,float z,float w,float h,float d,Color tint) =>
                Shape(root,new Vector3(x,y,z),new Vector3(w,h,d),tint);
            for(int i=0;i<20;i++)
                Box(0,-.05f,-49.4f+i*5.2f,78,.1f,5.2f,i%2==0 ?
                    new Color32(26,137,98,255):new Color32(29,151,108,255));
            Box(0,.01f,0,68,.02f,.12f,Color.white);
            for(int side=-1;side<=1;side+=2)
            {
                Box(34*side,.01f,0,.12f,.02f,104,Color.white);
                Box(0,.01f,52*side,68,.02f,.12f,Color.white);
                Box(0,.01f,35.5f*side,40.32f,.02f,.12f,Color.white);
                Box(0,.01f,46.5f*side,18.32f,.02f,.12f,Color.white);
                Box(0,2.44f,52*side,7.44f,.14f,.14f,Color.white);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(j*20.16f,.01f,43.75f*side,.12f,.02f,16.5f,Color.white);
                    Box(j*9.16f,.01f,49.25f*side,.12f,.02f,5.5f,Color.white);
                    Box(j*3.66f,1.22f,52*side,.14f,2.44f,.14f,Color.white);
                }
                for(int i=0;i<8;i++)
                {
                    Color tint=i==0 ? teal : i==6 ? Color.white : i%2==0 ? ink : new Color32(37,69,91,255);
                    Box(0,i*1.2f+.58f,side*(56+i),96,1.2f,1,tint);
                    Box(side*(39+i),i*1.2f+.58f,0,1,1.2f,128,tint);
                }
                for(int j=-3;j<=3;j++)
                {
                    Box(side*45,14,j*18,.35f,10,.35f,ink);
                    Box(side*45,19,j*18,.7f,2.2f,6,Color.white);
                }
            }
            for(int i=0;i<4;i++)
            {
                var model=players[i]=new GameObject("Player").transform;
                model.SetParent(root,false);
                Color kit=i==0 || i==3 ? teal : i==1 ? new Color32(255,89,64,255) : new Color32(255,196,60,255);
                if (i==3)
                {
                    // Number and shoulder piping are attached to the shirt, not screen space.
                    Shape(model,new Vector3(0,1.34f,-.151f),new Vector3(.21f,.046f,.012f),Color.white);
                    var seven=Shape(model,new Vector3(.016f,1.19f,-.151f),new Vector3(.05f,.33f,.012f),Color.white);
                    seven.localRotation=Quaternion.Euler(0,0,-22);
                    for(int side=-1;side<=1;side+=2)
                        Shape(model,new Vector3(side*.19f,1.44f,0),new Vector3(.06f,.13f,.3f),Color.white);
                    Shape(model,new Vector3(0,1.49f,0),new Vector3(.27f,.06f,.31f),ink);
                }
                Shape(model,new Vector3(0,1.16f,0),new Vector3(.48f,.67f,.29f),kit);
                Shape(model,new Vector3(0,.82f,0),new Vector3(.46f,.22f,.3f),ink);
                Shape(model,new Vector3(0,1.66f,0),Vector3.one*.33f,new Color32(181,113,82,255),PrimitiveType.Sphere);
                Shape(model,new Vector3(0,1.77f,-.03f),new Vector3(.35f,.18f,.32f),ink,PrimitiveType.Sphere);
                for(int j=0;j<2;j++)
                {
                    int side=j*2-1;
                    Shape(model,new Vector3(side*.32f,1.18f,0),new Vector3(.13f,.56f,.16f),kit);
                    var leg=legs[i*2+j]=new GameObject("Leg").transform;
                    leg.SetParent(model,false);
                    leg.localPosition=new Vector3(side*.12f,.8f,0);
                    Shape(leg,new Vector3(0,-.18f,0),new Vector3(.16f,.36f,.18f),ink);
                    Shape(leg,new Vector3(0,-.4f,0),new Vector3(.14f,.12f,.16f),new Color32(185,116,74,255));
                    Shape(leg,new Vector3(0,-.59f,0),new Vector3(.13f,.28f,.15f),kit);
                    Shape(leg,new Vector3(0,-.74f,.045f),new Vector3(.15f,.12f,.27f),Color.white);
                }
            }
            ball=Shape(root,Vector3.zero,Vector3.one*.22f,Color.white,PrimitiveType.Sphere);
        }

        public void Show(BreakState state,int glance=0,bool guiding=false,bool choosing=false)
        {
            if (!Active)
            {
                if (!ball) Build();
                manualYaw=0;
                shotFrame=-1;
                stadium.SetActive(true);
                image.style.display=DisplayStyle.Flex;
                camera.orthographic=false;
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.backgroundColor=new Color32(123,199,231,255);
                camera.fieldOfView=78;
                camera.nearClipPlane=.04f;
                yaw=Mathf.Atan2(state.Ball.X-state.Winger.x,state.Ball.Y-state.Winger.y)*Mathf.Rad2Deg;
            }
            if (shoulder!=glance)
            {
                shoulder=glance;
                var actor=state.Winger;
                yaw=glance==0 ? Mathf.Atan2(state.Ball.X-actor.x,state.Ball.Y-actor.y)*Mathf.Rad2Deg :
                    Mathf.Atan2(actor.faceX,actor.faceY)*Mathf.Rad2Deg+glance*85;
            }
            float ratio=field.contentRect.width/field.contentRect.height;
            if (!texture || camera.targetTexture!=texture || Mathf.Abs(camera.aspect-ratio)>.001f)
            {
                FreeTexture();
                texture=new RenderTexture(540,Mathf.Clamp(Mathf.RoundToInt(540/ratio),240,1280),24);
                texture.Create();
                camera.targetTexture=texture;
                image.image=texture;
                camera.aspect=ratio;
            }
            var w=state.Winger;
            var feet=new Vector3(w.x*.001f,0,w.y*.001f);
            var goalYaw=Mathf.Atan2(-feet.x,52-feet.z)*Mathf.Rad2Deg;
            bool shooting=Contact?.Shot==ShotStage.Struck && state.ClockTicks>=Contact.ContactTick;
            bool liningUp=shooting || (Replay ? state.ClockTicks>=Contact.ShotTick : Contact?.Shot==ShotStage.Queued);
            if (liningUp && shotFrame<0) shotFrame=Replay ? Contact.ShotTick : state.ClockTicks;
            float turn=liningUp ? Mathf.Clamp01((state.ClockTicks-shotFrame)/14f) : 0;
            var facing=Mathf.Atan2(w.faceX,w.faceY)*Mathf.Rad2Deg;
            if (Chase)
            {
                // Frame the receiving lane, then follow the ball towards goal after contact.
                float opening=state.Mirrored ? 62 : -62;
                float orbit=glance==0 ? Mathf.LerpAngle(opening,goalYaw,turn)+manualYaw : facing+glance*85;
                var direction=Quaternion.Euler(0,orbit,0);
                var position=feet+Vector3.up*2.65f-direction*new Vector3(-.48f,0,4.6f);
                camera.fieldOfView=68;
                camera.transform.SetPositionAndRotation(position,Quaternion.Euler(16,orbit,0));
            }
            else
            {
                camera.fieldOfView=78;
                camera.transform.SetPositionAndRotation(feet+Vector3.up*1.68f,Quaternion.Euler(12,Replay ? Mathf.LerpAngle(yaw,goalYaw,turn) : yaw,0));
            }
            players[3].gameObject.SetActive(Chase);
            void Actor(int i,BreakActor a)
            {
                players[i].SetPositionAndRotation(new Vector3(a.x*.001f,0,a.y*.001f),
                    Quaternion.Euler(0,Mathf.Atan2(a.faceX,a.faceY)*Mathf.Rad2Deg,0));
                float stride=Mathf.Sin(state.ClockTicks*.23f+i)*Mathf.Min(30,Mathf.Abs(a.vx)+Mathf.Abs(a.vy));
                legs[2*i].localRotation=Quaternion.Euler(stride,0,0);
                legs[2*i+1].localRotation=Quaternion.Euler(-stride,0,0);
            }
            Actor(0,state.Carrier); Actor(1,state.Defender); Actor(2,state.Keeper);
            if (Chase)
            {
                Actor(3,w);
                if (shooting)
                {
                    int age=state.ClockTicks-Contact.ContactTick;
                    players[3].rotation=Quaternion.Euler(0,goalYaw,0);
                    var kick=legs[Contact.Used==Boot.Left ? 6 : 7];
                    kick.localRotation=Quaternion.Euler(-62*Mathf.Clamp01(1-age/16f),0,0);
                }
            }
            var seen=camera.WorldToViewportPoint(players[0].position+Vector3.up);
            scan.Observe(state.ClockTicks,w,state.Carrier,seen.z>0 && seen.x>=0 && seen.x<=1 &&
                seen.y>=0 && seen.y<=1,state.Defender,state.Keeper);
            int remaining=scan.Remaining(state.ClockTicks);
            var last=camera.WorldToViewportPoint(new Vector3(scan.Last.x*.001f,1,scan.Last.y*.001f));
            bool show=Assisted && !scan.Visible && remaining>0 && last.z>0 && last.x>0 && last.x<1;
            memory.style.display=show ? DisplayStyle.Flex : DisplayStyle.None;
            if (show)
            {
                memory.style.opacity=remaining/90f;
                memory.style.left=Mathf.Clamp(last.x*field.contentRect.width-54,0,field.contentRect.width-108);
                memory.style.top=(1-last.y)*field.contentRect.height;
            }
            ball.position=new Vector3(state.Ball.X*.001f,.11f,state.Ball.Y*.001f);
            var v=camera.WorldToViewportPoint(ball.position);
            var side=camera.transform.InverseTransformPoint(ball.position).x;
            bearing.text=Replay ? "REPLAY   /   HALF SPEED" :
                Contact?.FollowUp==true && Contact.Active ? "TIME PAUSED   /   IN CONTROL" :
                Contact?.Carrying==true ? (Contact.Action==FirstAction.Shield ? "SHIELDING" : "DRIBBLING") :
                choosing ? "TIME PAUSED   /   FIRST CONTACT" : shooting ? "SHOT   /   IN FLIGHT" : v.z<0 || v.x<0 || v.x>1 ? (side<0 ? "< BALL" : "BALL >") :
                v.y<0 ? "BALL AT FEET" : shoulder!=0 ? "07   /   SCAN" : guiding ? "ASSIST ON   /   LIFT THUMB TO RECEIVE" : "07   /   RECEIVE";
        }

        void FreeTexture()
        {
            camera.targetTexture=null;
            image.image=null;
            if (texture) { texture.Release(); Object.Destroy(texture); texture=null; }
        }

        public void Hide()
        {
            if (!Active) return;
            shoulder=0;
            CancelLook();
            image.style.display=DisplayStyle.None;
            stadium.SetActive(false);
            camera.targetTexture=null;
            camera.orthographic=true;
            camera.transform.rotation=Quaternion.Euler(90,0,0);
        }

        public void Dispose()
        {
            if (camera) FreeTexture();
            else if (texture) Object.Destroy(texture);
            foreach(var material in materials.Values) Object.Destroy(material);
            if (stadium) Object.Destroy(stadium);
        }
    }
}
