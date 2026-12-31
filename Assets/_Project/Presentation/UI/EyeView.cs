using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    // The scene and render target are private to this view. No colliders participate in play.
    internal sealed partial class EyeView
    {
        readonly Camera camera;
        readonly VisualElement field;
        readonly Image image=new Image { name="Eye", scaleMode=ScaleMode.StretchToFill };
        readonly VisualElement ballCue=new VisualElement { name="DuelBall", pickingMode=PickingMode.Ignore };
        readonly Label bearing=new Label();
        readonly Label memory=new Label("LAST SEEN   /   08") { pickingMode=PickingMode.Ignore };
        ScanMemory scan;
        public Point? ReturnTarget(int now) => scan.Remaining(now)>0 ? Meeting.At(scan.Last,PassDrill.Reaction) : (Point?)null;
        public bool Assisted { get; set; }
        int shoulder;
        public void Reset() { gatheredTick=-1; scan=default; shoulder=0; ForgetRunner(); ClearTags(); Hide(); }
        readonly Dictionary<(Color,int),Material> materials=new();
        readonly Transform[] players=new Transform[22];
        public bool Chase { get; set; }
        public bool Replay { get; set; }
        public FirstContact Contact { get; set; }
        float manualYaw;
        public Vector2 PitchForward
        {
            get
            {
                var f=camera.transform.forward;
                return new Vector2(f.x,f.z).normalized;
            }
        }
        public int Shoulder { get; set; }
        public Vector3 GoalPoint(int direction,int side,int level,ShotMethod style) =>
            camera.WorldToViewportPoint(new Vector3(direction*side*.004f,
                FullMatch.GoalHeight(level,style)*.001f,direction*52.111f));

        public void FrameGoal(FullMatch match,bool follow=false)
        {
            ballCue.style.display=DisplayStyle.None;
            // Line up the optical axis with the goal, even after a swipe or end change.
            int direction=match.Direction(0);
            var goal=new Vector3(0,1.22f,52.111f*direction);
            var origin=match.pending ? new Vector3(match.x,0,match.y)*.001f :
                match.FollowingShot ? new Vector3(match.strikeX,0,match.strikeY)*.001f :
                new Vector3(match.originX,0,match.originY)*.001f;
            var restart=match.pending ? match.restart : match.launchRestart;
            float behind=restart==Restart.Penalty || restart==Restart.FreeKick ? 2.6f : 1f;
            origin-=Vector3.forward*direction*behind;
            var line=goal-origin; line.y=0;
            if(line.sqrMagnitude<1) line=Vector3.forward*direction;
            // Pull back on long free kicks so the near foot clears the thumb controls.
            var from=origin-line.normalized*Mathf.Max(4.8f,line.magnitude*.49f)+Vector3.up*2.2f;
            var right=Vector3.Cross(Vector3.up,line.normalized);
            from+=right*.42f;
            if(follow)
            {
                // Keep the contact visible past the shooter. Never move during aim or run-up.
                int ticks=match.FollowingShot ? match.contactFlight+match.tick-
                    (match.LiveBlock ? match.blockTick : match.saveTick) : match.flight;
                float lift=Mathf.SmoothStep(0,1,ticks/18f);
                from+=(right*1.55f+Vector3.up*1.25f)*lift;
            }
            float distance=Vector3.Distance(from,goal);
            camera.fieldOfView=Mathf.Clamp(2*Mathf.Atan(5.6f/(distance*camera.aspect))*Mathf.Rad2Deg,18,76);
            camera.transform.SetPositionAndRotation(from,Quaternion.LookRotation(goal-from)*Quaternion.Euler(9*camera.fieldOfView/60,0,0));
        }
        int shotFrame=-1;
        public void SetView(bool chase)
        {
            Chase=chase;
            manualYaw=0;
            CancelLook();
        }
        readonly Transform[] legs=new Transform[44], arms=new Transform[44], knees=new Transform[44];
        public MatchStyle HeroStyle;
        public ClubStrip OurStrip,TheirStrip;

        ClubStrip host;
        Material terrace;
        public string Ground { get; private set; }
        Vector4 crowdFrame;
        public void CrowdFrame(Vector4 frame)
        {
            if(terrace && crowdFrame!=frame)
            {
                terrace.SetVector("_Crowd",frame);
                crowdFrame=frame;
            }
        }
        public void ExhibitionEnd(bool active,bool away,bool reduced)
        {
            if(host.Active) return;
            if(!active) { terrace.SetVector("_Ground",Vector4.zero); return; }
            // Neutral strip colours without changing the players' saved kits.
            Color blue=new Color32(12,93,174,255),red=new Color32(222,55,39,255);
            terrace.SetVector("_ClubShirt",(away ? red : blue).linear);
            terrace.SetVector("_ClubTrim",away ? Color.white : teal.linear);
            terrace.SetVector("_Visitors",(away ? blue : red).linear);
            terrace.SetVector("_Ground",new Vector4(2,reduced ? 0 : 1,0,0));
        }

        public void SetClubs(string ours,string theirs,bool away,bool reduced)
        {
            var home=ClubStrip.Home(away ? theirs : ours);
            host=home;
            var travellers=ClubStrip.Home(away ? ours : theirs);
            var visitor=travellers.Visiting(home);
            Ground=ClubStrip.Ground(away ? theirs : ours);
            if(host.Active)
            {
                stadium.name=Ground;
                if(!terrace) terrace=new Material(shader);
                host.Apply(terrace);
                terrace.SetVector("_Visitors",travellers.shirt.linear);
                terrace.SetVector("_Ground",new Vector4(host.motif+1,reduced ? 0 : 1,0,0));
            }
            OurStrip=away ? visitor : home;
            TheirStrip=away ? home : visitor;
        }
        public bool TrainingKit;
        public string HeroLook;
        public int HeroAge=16;
        readonly Shader shader;
        readonly GameObject stadium=new GameObject("Glasswater stadium");
        readonly Color ink=new Color32(15,33,57,255), teal=new Color32(15,224,209,255);
        RenderTexture texture;
        Transform ball,ballShade;
        Quaternion restBall;

        void RollBall(FullMatch match)
        {
            // Resolve from the release point on every render, including rewind.
            ball.localRotation=restBall;
            if(match.ControllingTouch && match.lastMove==MatchAction.Carry && match.touchTickV2==match.tick)
            {
                var travel=new Vector3(match.rollAxisYV1,0,-match.rollAxisXV1);
                if(travel.sqrMagnitude>0)
                    ball.localRotation=Quaternion.AngleAxis(match.rollDistanceV1/110f*Mathf.Rad2Deg,travel)*restBall;
                return;
            }
            if(match.owner>=0 || match.flight<=0) return;
            var delta=ball.position-new Vector3(match.originX*.001f,ball.position.y,match.originY*.001f);
            if(delta.sqrMagnitude<.000004f) return;
            var axis=Quaternion.LookRotation(delta);
            float turn=match.shot || match.launchHeight>300
                ? match.flight*(match.shot ? 31f : 20f)
                : delta.magnitude/.11f*Mathf.Rad2Deg;
            float curl=match.shot ? Mathf.Clamp(match.bend*.006f,-12,12)*match.flight : 0;
            ball.localRotation=Quaternion.Euler(0,curl,0)*axis*Quaternion.Euler(turn,0,0)*Quaternion.Inverse(axis)*restBall;
        }

        void PlaceBallShade()
        {
            Vector3 centre=ball.position;
            float height=Mathf.Clamp(centre.y-.11f,0,5);
            ballShade.position=new Vector3(centre.x+height*.32f,.008f,centre.z-height*.21f);
            float size=.39f+.09f*height;
            ballShade.localScale=new Vector3(size,.002f,size);
        }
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
            terrace=new Material(shader);
            image.StretchToParentSize();
            image.style.display=DisplayStyle.None;
            field.Add(image);
            bearing.AddToClassList("bearing");
            image.Add(bearing);
            ballCue.AddToClassList("duel-ball");
            image.Add(ballCue);
            memory.AddToClassList("sighting");
            image.Add(memory);
            SetupScan();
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

        Transform Shape(Transform parent,Vector3 at,Vector3 size,Color tint,PrimitiveType type=PrimitiveType.Cube,int surface=0)
        {
            var obj=GameObject.CreatePrimitive(type);
            var collider=obj.GetComponent<Collider>();
            collider.enabled=false;
            Object.Destroy(collider);
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=at;
            obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=Tint(tint,surface);
            return obj.transform;
        }

        Material Tint(Color tint,int surface=0)
        {
            if (!materials.TryGetValue((tint,surface),out var material))
            {
                material=new Material(shader);
                material.SetColor("_Tint",tint);
                material.SetFloat("_Surface",surface);
                materials.Add((tint,surface),material);
            }
            return material;
        }

        Transform Import(string name,Transform parent)
        {
            var model=Object.Instantiate(Resources.Load<GameObject>("Match/"+name),parent,false);
            foreach(var part in model.GetComponentsInChildren<Renderer>())
            {
                var hex=part.sharedMaterial.name;
                if (ColorUtility.TryParseHtmlString("#"+hex,out var color))
                    part.sharedMaterial=Tint(color);
                else part.sharedMaterial=Tint(part.sharedMaterial.color);
            }
            return model.transform;
        }

        readonly Transform[] shadows=new Transform[22];
        readonly MatchPlayer[] rigs=new MatchPlayer[22];
        readonly List<Mesh> kitMeshes=new();
        readonly Mesh[] portraits=new Mesh[5];
        Material kitMaterial;
        readonly FaceRig[] faces=new FaceRig[22];
        readonly Material[] looks=new Material[22];

        public void PreviewLook(string code) => faces[3]?.Apply(code);

        void BindSquadHead(Transform actor,int slot)
        {
            var prefab=Resources.Load<GameObject>("Match/SquadHead");
            if(!prefab) return;
            var model=Object.Instantiate(prefab,actor,false);
            var surface=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if(!surface)
            {
                Object.Destroy(model);
                return;
            }
            // The export is in full-body rest coordinates. Preserve that offset
            // when parenting it to the existing head pivot.
            model.transform.SetParent(rigs[slot].head,true);
            rigs[slot].head.GetComponent<MeshRenderer>().enabled=false;
            faces[slot]=new FaceRig(surface,looks[slot],rigs[slot]);
        }

        void Footballer(int i)
        {
            var actor=players[i]=new GameObject("Footballer "+i).transform;
            actor.SetParent(stadium.transform,false);
            if(!kitMaterial)
            {
                kitMaterial=new Material(shader);
                kitMaterial.SetFloat("_Player",1);
            }
            int index=Order[i];
            looks[i]=new Material(kitMaterial);
            rigs[i]=new MatchPlayer(actor,index%11+1,index>=11,looks[i],kitMeshes,legs,knees,arms,i,portraits,index<11 ? OurStrip : TheirStrip);
            if(index==6)
            {
                BindWinger(actor,i);
                if(OurStrip.Active && (!TrainingKit || HeroStyle.trainInKit)) OurStrip.Apply(looks[i]);
            }
            else BindSquadHead(actor,i);
            faces[i]?.Bind(index+1);
            shadows[i]=Shape(actor,new Vector3(0,.005f,0),new Vector3(2.4f,.002f,2.4f),
                Color.white,surface:6);
        }

        // Bind once in rest pose. Keep the existing animation pivots and procedural fallback.
        void BindWinger(Transform actor,int slot)
        {
            var asset=Resources.Load<GameObject>("Match/"+HeroStyle.Model(TrainingKit));
            if(!asset) return;
            var original=actor.GetComponentsInChildren<MeshRenderer>(true);
            var model=Object.Instantiate(asset,actor,false);
            var skin=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var bones=new Dictionary<string,Transform>();
            if(skin)
                foreach(var bone in skin.bones)
                    if(bone) bones[bone.name]=bone;
            foreach(var name in new[]{"Spine","Head","HipL","HipR","ShinL","ShinR",
                                      "BootL","BootR","ArmL","ArmR","ElbowL","ElbowR"})
                if(!bones.ContainsKey("GW_"+name))
                {
                    Debug.LogWarning("Glasswater rig missing "+name);
                    Object.Destroy(model);
                    return;
                }

            // Both knees point 8 mm forward. Resolve the FBX axis conversion before binding.
            var forward=Vector3.ProjectOnPlane(bones["GW_ShinL"].position-bones["GW_HipL"].position,actor.up);
            model.transform.rotation=Quaternion.FromToRotation(forward,actor.forward)*model.transform.rotation;
            var left=actor.InverseTransformPoint(bones["GW_HipL"].position).x<0;
            var rig=rigs[slot];
            bones["GW_Spine"].SetParent(rig.torso,true);
            bones["GW_Head"].SetParent(rig.head,true);
            for(int j=0;j<2;j++)
            {
                string side=(j==0)==left ? "L" : "R";
                int k=2*slot+j;
                bones["GW_Hip"+side].SetParent(legs[k],true);
                bones["GW_Shin"+side].SetParent(knees[k],true);
                bones["GW_Boot"+side].SetParent(rig.boots[j],true);
                bones["GW_Arm"+side].SetParent(arms[k],true);
                bones["GW_Elbow"+side].SetParent(rig.forearms[j],true);
            }
            skin.rootBone=actor;
            skin.localBounds=new Bounds(Vector3.up,Vector3.one*2.8f);
            looks[slot].SetTexture("_KaiSkin",Resources.Load<Texture2D>("KaiSkin"));
            faces[slot]=new FaceRig(skin,looks[slot]);
            foreach(var part in original) part.enabled=false;
        }

        internal enum Expression { Neutral, Focus, Smile, Surprise, Frustration, Wink }


        // All channels are absolute. Scrubbing a replay never accumulates a previous pose.
        void AnimateFace(float seconds,Expression pose,float strength=1,int slot=3)
        {
            var face=faces[slot];
            if(face==null) return;
            float phase=Mathf.Repeat(seconds,3.8f);
            float blink=Mathf.SmoothStep(0,1,Mathf.Clamp01(1-Mathf.Abs(phase-2.4f)/.105f));
            float wink=pose==Expression.Wink ? strength : 0;
            face.Set("BlinkL",Mathf.Max(blink,wink));
            face.Set("BlinkR",blink);
            face.Set("Raise",pose==Expression.Surprise ? strength : wink*.45f);
            face.Set("Knit",pose==Expression.Focus ? strength : pose==Expression.Frustration ? strength*.7f : 0);
            face.Set("Smile",pose==Expression.Smile ? strength : wink*.75f);
            face.Set("Frown",pose==Expression.Frustration ? strength : pose==Expression.Focus ? strength*.35f : 0);
            face.Set("Open",pose==Expression.Surprise ? strength : 0);
        }

        void Pose(int i,BreakActor a,int tick,bool preview=false)
        {
            players[i].SetPositionAndRotation(new Vector3(a.x*.001f,0,a.y*.001f),
                Quaternion.Euler(0,Mathf.Atan2(a.faceX,a.faceY)*Mathf.Rad2Deg,0));
            if(shadows[i].gameObject.activeSelf==preview) shadows[i].gameObject.SetActive(!preview);
            float pace=Mathf.Clamp01(Mathf.Sqrt((float)a.vx*a.vx+(float)a.vy*a.vy)/85f);
            // Contact phases stay locked to the replay clock. A runner counters
            // pelvic rotation with the shoulders, keeping the gaze downfield.
            float cycle=tick*.222f+i;
            float stride=Mathf.Sin(cycle)*pace;
            float lift=Mathf.Cos(cycle)*pace;
            float ready=1-pace;
            float breath=ready*Mathf.Sin(tick*.047f+i*1.6f);
            rigs[i].head.localRotation=Quaternion.Euler(-pace*13,-stride*9-ready*7,ready*2-stride*2);
            bool keeper=Order[i]%11==0;
            float bend=keeper ? 17 : 8;
            rigs[i].torso.localRotation=Quaternion.Euler(5+pace*12+(keeper ? 9 : 0),stride*11+ready*9,stride*3-ready*2);
            rigs[i].torso.localPosition=new Vector3(-.013f*ready+.012f*stride,.951f+lift*lift*.026f+breath*.004f,pace*.018f);
            for(int j=0;j<2;j++)
            {
                float phase=j==0 ? stride : -stride;
                float recovery=Mathf.Max(0,j==0 ? -lift : lift);
                int k=2*i+j;
                float side=j*2-1;
                legs[k].localRotation=Quaternion.Euler(phase*32-7-ready*(bend+side*10),side*ready*9,side*ready*(keeper ? 14 : 6));
                knees[k].localRotation=Quaternion.Euler(10+recovery*58+Mathf.Max(0,phase)*16+2*ready*bend,0,0);
                // Fit the leg chain to the planted heel and toe without moving the simulation root.
                Vector3 ankle=legs[k].localRotation*new Vector3(0,-.379f,.008f);
                Quaternion shin=legs[k].localRotation*knees[k].localRotation;
                ankle+=shin*new Vector3(0,-.41f,0);
                // Unroll the foot on landing, then point the toe as the trailing leg lifts.
                float pitch=Mathf.DeltaAngle(0,shin.eulerAngles.x);
                var boot=rigs[i].boots[j];
                boot.localRotation=Quaternion.Euler(Mathf.Clamp(-pitch+recovery*39+Mathf.Max(0,phase)*15,-34,26),0,0);
                var sole=shin*boot.localRotation;
                float heel=(ankle+sole*new Vector3(0,-.099f,-.072f)).y;
                float toe=(ankle+sole*new Vector3(0,-.099f,.2f)).y;
                float plant=.018f-Mathf.Min(heel,toe);
                legs[k].localPosition=new Vector3(side*.104f,Mathf.Max(plant,Mathf.Lerp(plant,.893f,pace)),0);
                float drive=phase*.96f+side*lift*.18f;
                arms[k].localRotation=Quaternion.Euler(9-drive*39+ready*side*9+breath*2,
                    -side*(6+drive*10),side*(keeper ? 37 : 11+pace*5));
                rigs[i].forearms[j].localRotation=Quaternion.Euler(-24-pace*48-drive*14,0,-side*(4+pace*6));
            }
        }

        void Build()
        {
            var root=stadium.transform;
            void Box(float x,float y,float z,float w,float h,float d,Color tint) =>
                Shape(root,new Vector3(x,y,z),new Vector3(w,h,d),tint);
            Shape(root,new Vector3(0,-.05f,0),new Vector3(78,.1f,104),Color.white,surface:1);
            // A continuous view-direction sky, independent of pitch and camera orientation.
            foreach(int side in new[]{-1,1})
            {
                Shape(root,new Vector3(0,80,side*140),new Vector3(282,176,1),Color.white,surface:3);
                Shape(root,new Vector3(side*140,80,0),new Vector3(1,176,282),Color.white,surface:3);
            }
            Shape(root,new Vector3(0,167,0),new Vector3(282,1,282),Color.white,surface:3);
            Box(0,-.14f,0,92,.12f,120,new Color32(14,93,79,255));
            Box(0,.01f,0,68,.02f,.12f,Color.white);
            for(int side=-1;side<=1;side+=2)
            {
                Box(34*side,.01f,0,.12f,.02f,104,Color.white);
                Box(0,.01f,52*side,68,.02f,.12f,Color.white);
                Box(0,.01f,35.5f*side,40.32f,.02f,.12f,Color.white);
                Box(0,.01f,46.5f*side,18.32f,.02f,.12f,Color.white);
                var goal=Import("Goal",root);
                float netDepth=0;
                foreach(var piece in goal.GetComponentsInChildren<Renderer>()) netDepth+=piece.bounds.center.z;
                if (netDepth*side<0)
                    goal.localRotation=Quaternion.Euler(0,180,0)*goal.localRotation;
                goal.localPosition=new Vector3(0,0,52*side);
                Box(0,.02f,41*side,.27f,.018f,.27f,Color.white);
                for(int j=-1;j<=1;j+=2)
                {
                    Box(j*20.16f,.01f,43.75f*side,.12f,.02f,16.5f,Color.white);
                    Box(j*9.16f,.01f,49.25f*side,.12f,.02f,5.5f,Color.white);

                }
                for(int i=0;i<8;i++)
                {
                    Color tint=i==0 ? teal : i==6 ? Color.white : i%2==0 ? ink : new Color32(37,69,91,255);
                    // One shared stand material per ground, including crowd and flags.
                    var end=Shape(root,new Vector3(0,i*1.2f+.58f,side*(56+i)),new Vector3(96,1.2f,1),tint);
                    var wing=Shape(root,new Vector3(side*(39+i),i*1.2f+.58f,0),new Vector3(1,1.2f,128),tint);
                    if(terrace)
                    {
                        end.GetComponent<Renderer>().sharedMaterial=terrace;
                        wing.GetComponent<Renderer>().sharedMaterial=terrace;
                    }
                }
                int banks=host.Active ? 2+host.motif%3 : 3;
                for(int j=-banks;j<=banks;j++)
                {
                    float height=host.Active ? 7+host.motif%4*1.5f : 10;
                    float z=j*54f/banks;
                    Box(side*45,9+height/2,z,.35f,height,.35f,ink);
                    Shape(root,new Vector3(side*45,9+height,z),new Vector3(.7f,2.2f,6),Color.white,surface:5);
                }
            }
            for(int j=0;j<64;j++)
            {
                float t=j*Mathf.PI/32;
                var line=Shape(root,new Vector3(9.15f*Mathf.Sin(t),.012f,9.15f*Mathf.Cos(t)),
                    new Vector3(.91f,.018f,.105f),Color.white);
                line.localRotation=Quaternion.Euler(0,t*Mathf.Rad2Deg,0);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float depth=host.Active ? 6+host.motif%4*2 : 10;
                float slope=host.Active ? (host.motif<4 ? 9 : 17) : 0;
                var fascia=host.Active ? host.trim : Color.white;
                float lift=Mathf.Sin(slope*Mathf.Deg2Rad)*depth;
                Shape(root,new Vector3(0,9.8f+lift/2,side*(65-depth/2)),new Vector3(95,.3f,depth),ink,surface:4)
                    .localRotation=Quaternion.Euler(side*slope,0,0);
                Box(0,9.8f+lift,side*(65-depth),95,.3f,.18f,fascia);
                Shape(root,new Vector3(side*(47-depth/2),9.8f+lift/2,0),new Vector3(depth,.3f,112),ink,surface:4)
                    .localRotation=Quaternion.Euler(0,0,-side*slope);
                Box(side*(47-depth),9.8f+lift,0,.18f,.3f,112,fascia);
                for(int post=-1;post<=1;post+=2)
                {
                    Box(post*34,.68f,side*52,.04f,1.36f,.04f,Color.white);
                    Box(post*34,1.2f,side*52+side*.18f,.035f,.27f,.36f,new Color32(255,179,28,255));
                }
            }
            Footballer(0);
            Footballer(1);
            Footballer(2);
            Footballer(3);
            ball=Import("Ball",root);
            restBall=ball.localRotation;
            ballShade=Shape(root,Vector3.zero,Vector3.one,Color.white,surface:2);
            ball.localScale*=1.12f;
        }

        public void Show(BreakState state,int glance=0,bool guiding=false,bool choosing=false,bool fixture=false)
        {
            ballCue.style.display=DisplayStyle.None;
            if (!Active)
            {
                if (!ball) Build();
                strip.style.display=DisplayStyle.Flex;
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
            AnimateFace(state.ClockTicks/60f,choosing || guiding ? Expression.Focus : Expression.Neutral);
            if (shoulder!=glance)
            {
                shoulder=glance;
                var actor=state.Winger;
                yaw=glance==0 ? Mathf.Atan2(state.Ball.X-actor.x,state.Ball.Y-actor.y)*Mathf.Rad2Deg :
                    Mathf.Atan2(actor.faceX,actor.faceY)*Mathf.Rad2Deg+glance*85;
            }
            BindTexture();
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
                Pose(i,a,state.ClockTicks);
                if(fixture || i==2) return;
                var velocity=new Vector3(a.vx,0,a.vy);
                if(velocity.sqrMagnitude>25) RunCycle(i,velocity.magnitude,state.ClockTicks,velocity:velocity);
            }
            Actor(0,state.Carrier); Actor(1,state.Defender); Actor(2,state.Keeper);
            if (Chase)
            {
                Actor(3,w);
                if (shooting)
                {
                    int age=state.ClockTicks-Contact.ContactTick;
                    players[3].rotation=Quaternion.Euler(0,goalYaw,0);
                    StrikePose(3,Contact.Used==Boot.Left ? 0 : 1,age,true,Contact.Method,Contact.Power);
                }
            }
            var seen=camera.WorldToViewportPoint(players[0].position+Vector3.up);
            scan.Observe(state.ClockTicks,w,state.Carrier,seen.z>0 && seen.x>=0 && seen.x<=1 &&
                seen.y>=0 && seen.y<=1,state.Defender,state.Keeper);
            ClearTags();
            if(glance!=0 && !Replay) ReadDrill(state);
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
            ball.localRotation=restBall;
            ball.position=new Vector3(state.Ball.X*.001f,Mathf.Max(110,state.BallHeight)*.001f,state.Ball.Y*.001f);
            if(!fixture)
            {
                var keeper=players[2];
                var local=keeper.InverseTransformPoint(ball.position);
                float ready=shooting ? Mathf.SmoothStep(0,1,(state.ClockTicks-Contact.ContactTick-PassDrill.Reaction)/8f) : 0;
                float reach=ready*Mathf.SmoothStep(0,1,(9-Mathf.Abs(local.z))/8.6f);
                KeeperPose(2,state.ClockTicks,Vector3.Dot(keeper.right,Vector3.right)*state.Keeper.vx,
                    local.x,local.y,reach,false,-1);
            }
            PlaceBallShade();
            var v=camera.WorldToViewportPoint(ball.position);
            var side=camera.transform.InverseTransformPoint(ball.position).x;
            bearing.text=Replay ? "REPLAY   /   HALF SPEED" :
                Contact?.FollowUp==true && Contact.Active ? "TIME PAUSED   /   IN CONTROL" :
                Contact?.Carrying==true ? (Contact.Action==FirstAction.Shield ? "SHIELDING" : "DRIBBLING") :
                choosing ? "TIME PAUSED   /   FIRST CONTACT" : shooting ? "SHOT   /   IN FLIGHT" : v.z<0 || v.x<0 || v.x>1 ? (side<0 ? "< BALL" : "BALL >") :
                v.y<0 ? "BALL AT FEET" : shoulder!=0 ? $"{HeroStyle.Number:00}   /   SCAN" : guiding ? "ASSIST ON   /   LIFT THUMB TO RECEIVE" : $"{HeroStyle.Number:00}   /   RECEIVE";
        }

        // Slot assignments are stable for the whole match, including the end change.
        static readonly int[] Order={7,14,11,6,0,1,2,3,4,5,8,9,10,12,13,15,16,17,18,19,20,21};
        internal static int StarterId(int slot) => Order[slot]+1;

        // Approximate each body by a vertical cylinder along the camera-to-ball sightline.
        void MarkScreenedBall(FullMatch match)
        {
            var point=camera.WorldToViewportPoint(ball.position);
            if(point.z<=0 || point.x<0 || point.x>1 || point.y<0 || point.y>1) return;
            Vector3 line=camera.transform.position-ball.position;
            float length2=line.x*line.x+line.z*line.z;
            if(length2<.001f) return;
            for(int j=0;j<Order.Length;j++)
            {
                if(match.cards[Order[j]]>=2) continue;
                Vector3 offset=players[j].position-ball.position;
                float t=(offset.x*line.x+offset.z*line.z)/length2;
                if(t<0 || t>1 || ball.position.y+t*line.y>1.9f) continue;
                float dx=offset.x-t*line.x,dz=offset.z-t*line.z;
                // Allow the ball to peek out beside the carrier’s forward boot.
                float width=Order[j]==FullMatch.User ? .21f : .36f;
                if(dx*dx+dz*dz>width*width) continue;
                float radius=Mathf.Clamp(field.contentRect.height*.15f/(point.z*Mathf.Tan(camera.fieldOfView*Mathf.Deg2Rad*.5f)*2),10,24);
                ballCue.style.width=ballCue.style.height=radius*2;
                ballCue.style.left=point.x*field.contentRect.width-radius;
                ballCue.style.top=(1-point.y)*field.contentRect.height-radius;
                ballCue.style.display=DisplayStyle.Flex;
                break;
            }
        }

        public void ShowFixture(FullMatch match,bool broadcast,float windup=0,ShotMethod style=ShotMethod.Normal,int power=75,float goalSeconds=0,int move=0,bool reduced=false,float leadTicks=0,int recoveryTicks=0)
        {
            var team=match.squad;
            Chase=true;
            Show(new BreakState { ClockTicks=match.tick,Ball=match.Ball,BallHeight=match.height,
                Carrier=team[7],Defender=team[14],Keeper=team[11],Winger=team[6] },fixture:true);
            int goalTick=reduced ? 40 : match.finished ? Mathf.RoundToInt(goalSeconds*FullMatch.Hz) : 2*FullMatch.Hz-match.hold;
            if(match.celebrate)
                AnimateFace(match.tick/(float)FullMatch.Hz,match.team==0 ? Expression.Smile : Expression.Frustration,
                    Mathf.SmoothStep(0,1,goalTick/12f));
            else if(match.pending || match.owner==FullMatch.User || match.Challenging)
                AnimateFace(match.tick/(float)FullMatch.Hz,Expression.Focus);
            for(int slot=0;slot<Order.Length;slot++)
            {
                int i=Order[slot];
                if (!players[slot]) Footballer(slot);
                if(i==FullMatch.User)
                    looks[slot].SetFloat("_CyanTrim",match.OnPitch && match.cyanBoots ? 1 : 0);
                int actorId=team[i].id;
                rigs[slot].BindNumber(HeroStyle.ShirtFor(actorId));
                int incumbent=match.legacyFaces?.Length==32 ? match.legacyFaces[actorId-1] : 0;
                if(incumbent>0 && incumbent!=7) faces[slot]?.Bind(incumbent);
                else faces[slot]?.Bind(actorId,match.footballers?.Length==32 ? match.footballers[actorId-1] : null,HeroLook,HeroAge);
                if(i==FullMatch.User) faces[slot]?.Dress(actorId==7 ? HeroStyle : new MatchStyle {shirtNumber=HeroStyle.ShirtFor(actorId)});
                if(slot!=3)
                {
                    var reaction=match.celebrate ? ((i<11)==(match.team==0) ? Expression.Smile : Expression.Frustration)
                        : match.owner==i ? Expression.Focus : Expression.Neutral;
                    AnimateFace((match.tick+team[i].id*19)/(float)FullMatch.Hz,reaction,1,slot);
                }
                players[slot].gameObject.SetActive(match.cards[i]<2);
                if (slot>=4) Pose(slot,team[i],match.tick);
                float speed=Mathf.Sqrt((float)team[i].vx*team[i].vx+(float)team[i].vy*team[i].vy);
                if(speed>5 && i%11!=0 && !(match.pending && i==match.owner) && !match.celebrate)
                    RunCycle(slot,speed,match.tick,match.stridePhase!=null && i<match.stridePhase.Length
                        ? match.stridePhase[i]/(float)FullMatch.StrideUnits : -1,new Vector3(team[i].vx,0,team[i].vy));
                if(!match.celebrate && match.owner!=i && i!=match.lastKicker && match.cards[i]<2)
                {
                    // Follow nearby play without swivelling a runner's entire body.
                    var rig=rigs[slot];
                    var toward=rig.torso.InverseTransformDirection(ball.position-rig.head.position);
                    float interest=1-Mathf.SmoothStep(0,1,(toward.magnitude-7)/17);
                    if(interest>0)
                    {
                        float yaw=Mathf.Atan2(toward.x,Mathf.Max(.32f,toward.z))*Mathf.Rad2Deg;
                        float dip=Mathf.Atan2(-toward.y,Mathf.Max(1,toward.magnitude))*Mathf.Rad2Deg;
                        rig.head.localRotation=Quaternion.Slerp(rig.head.localRotation,
                            Quaternion.Euler(Mathf.Clamp(dip-8,-15,19),Mathf.Clamp(yaw,-54,54),0),interest*.78f);
                    }
                }
                if(match.owner<0 && match.lastKicker==i && !match.celebrate && !match.loose)
                {
                    int foot=match.strikeFoot==Boot.Auto ? (team[i].foot=="R" ? 1 : 0) :
                        match.strikeFoot==Boot.Right ? 1 : 0;
                    float side=foot*2-1;
                    float age=match.flight-leadTicks;
                    float settle=Mathf.SmoothStep(0,1,(age-18)/16f);
                    var line=new Vector3(match.targetX-match.originX,0,match.targetY-match.originY);
                    if(i==FullMatch.User && match.shot && age<0)
                    {
                        var centre=new Vector3(-match.originX,0,match.Direction(0)*52111-match.originY);
                        line=Vector3.Lerp(centre,line,Mathf.SmoothStep(0,1,(age+23)/16));
                    }
                    if(line.sqrMagnitude>0 && age<34)
                        players[slot].rotation=Quaternion.Slerp(Quaternion.LookRotation(line),players[slot].rotation,settle);
                    if(match.lastMove==MatchAction.Head) HeaderPose(slot,age);
                    else
                    {
                        // Keep the launch point fixed while the boot travels through it.
                        var plant=new Vector3(match.originX*.001f,0,match.originY*.001f)-
                            players[slot].rotation*new Vector3(side*.15f,0,.47f);
                        players[slot].position=Vector3.Lerp(plant,players[slot].position,settle);
                        StrikePose(slot,foot,age,match.shot,i==FullMatch.User ? match.method : ShotMethod.Normal,
                            i==FullMatch.User ? match.shotPower : 75,match.launchRestart==Restart.Penalty,
                            !match.shot && match.lastMove==MatchAction.Pass);
                        if(i==FullMatch.User && (match.shot || match.launchRestart==Restart.FreeKick))
                            ApproachPose(slot,foot,age,match.launchRestart);
                    }
                }
                if(match.celebrate && i==match.lastKicker)
                {
                    players[slot].rotation=Quaternion.Euler(0,match.Direction(match.team)>0 ? 166 : -14,0);
                    Celebrate(slot,goalTick,move);
                    AnimateFace((match.tick+goalTick)/(float)FullMatch.Hz,Expression.Smile,1,slot);
                }
            }
            if(match.celebrate && !reduced && !match.Practice && match.lastKicker>=0)
            {
                int scorer=System.Array.IndexOf(Order,match.lastKicker);
                for(int slot=0;slot<Order.Length;slot++)
                {
                    int i=Order[slot];
                    if(i==match.lastKicker || match.cards[i]>=2 || i%11==0 ||
                        (players[slot].position-players[scorer].position).sqrMagnitude>18*18) continue;
                    bool celebrating=i/11==match.team;
                    TeamGesture(slot,scorer,goalTick/(float)FullMatch.Hz-.035f*(i%5),!celebrating,celebrating);
                }
            }
            ChallengePose(match,recoveryTicks);
            if(match.feintUntil>match.tick && match.owner==FullMatch.User && !match.ShowingFeint)
                rigs[3].torso.localRotation=Quaternion.Euler(12,0,-match.shownLean*match.Direction(0)*22);
            if(match.owner>=0)
            {
                int slot=System.Array.IndexOf(Order,match.owner);
                var pivot=players[slot];
                if (match.owner==FullMatch.User && match.pending)
                {
                    var facing=new Vector3(-pivot.position.x,0,match.Direction(0)*52.111f-pivot.position.z);
                    if (facing.sqrMagnitude>.1f) pivot.rotation=Quaternion.LookRotation(facing);
                }
                int foot=match.owner==FullMatch.User ? (match.ContactFoot==Boot.Right ? 1 : 0) :
                    team[match.owner].foot=="R" ? 1 : 0;
                if(match.pending && match.owner==FullMatch.User && !match.inAir && windup>0)
                    StrikePose(slot,foot,-15+windup,true,style,power,match.restart==Restart.Penalty);
                var offset=pivot.rotation*new Vector3((2*foot-1)*.15f,0,.47f);
                if(match.ControllingTouch)
                {
                    var contact=match.TouchPoint;
                    ball.position=new Vector3(contact.X*.001f,.11f,contact.Y*.001f);
                    if(match.ShowingFeint && match.dribbleMove==DribbleMove.BodyFeint)
                        foot=match.shownLean*match.Direction(0)>0 ? 1 : 0;
                    if(match.ActiveTurn!=CarryTurn.None && match.ActiveTurn!=CarryTurn.Pullback)
                        foot=(match.turnSideV3>0)==(match.ActiveTurn==CarryTurn.BodyFeint) ? 1 : 0;
                    ControlPose(match,slot,foot);
                    DuelFootwork(match,slot,foot);
                }
                else if (match.restart!=Restart.None || match.pending) pivot.position-=offset;
                else ball.position+=offset;
                if(match.pending && match.owner==FullMatch.User && !match.inAir)
                {
                    bool set=match.restart==Restart.Penalty || match.restart==Restart.FreeKick;
                    ApproachPose(slot,foot,-ApproachTicks(match.restart),match.restart,set ? 1 : windup);
                }
            }
            // The head tracks only the displayed ball. Never turn the player's root to look.
            for(int slot=0;slot<Order.Length;slot++)
            {
                int i=Order[slot];
                if(i==match.owner || i==match.lastKicker && (match.owner<0 || match.celebrate)) continue;
                var delta=players[slot].InverseTransformDirection(ball.position-players[slot].position);
                float yaw=Mathf.Clamp(Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg,-45,45);
                rigs[slot].head.localRotation=Quaternion.Euler(-6,yaw,0);
            }
            bool holding=match.owner==match.keeperIndex && match.keeperOutcome==KeeperOutcome.Caught &&
                match.restart==Restart.None && match.age<180;
            bool parrying=match.keeperOutcome==KeeperOutcome.Parried && match.recovery[match.keeperIndex]>match.tick;
            if(!match.celebrate && (match.shot || parrying || holding))
            {
                int keeper=match.shot ? (match.team==0 ? 2 : 4) : (match.keeperIndex==11 ? 2 : 4);
                KeeperReach(keeper,match);
            }
            else if(!match.celebrate && !match.interval && match.owner<0 && match.keeperOutcome==KeeperOutcome.Parried)
                KeeperReach(match.keeperIndex==11 ? 2 : 4,match,true);
            else if(!match.celebrate && !match.interval && match.owner>=0 && match.owner%11!=0)
            {
                int keeper=match.team==0 ? 2 : 4;
                if((players[keeper].position-ball.position).sqrMagnitude<32*32)
                    KeeperReach(keeper,match,true);
            }
            if(holding)
            {
                int keeper=match.keeperIndex==11 ? 2 : 4;
                var root=players[keeper];
                float held=1-Mathf.SmoothStep(0,1,(match.age-144)/36f);
                Vector3 chest=rigs[keeper].torso.position+Vector3.up*.22f+root.forward*.32f;
                // Gather at the save height before tucking the ball to the chest.
                var contact=root.position+new Vector3(match.saveOffset*.001f,match.saveHeight*.001f,0)+root.forward*.38f;
                var gather=Vector3.Lerp(contact,chest,Mathf.SmoothStep(0,1,SaveAge(match)/16f));
                ball.position=Vector3.Lerp(ball.position,gather,held);
                for(int j=0;j<2;j++)
                    Glove(keeper,j,ball.position+root.right*((2*j-1)*.11f),held);
            }
            RollBall(match);
            PlaceBallShade();
            if(match.blockTick>0 && match.tick-match.blockTick<18 && !match.celebrate)
            {
                int slot=System.Array.IndexOf(Order,match.blocker);
                BraceBlock(slot,match,match.blockSide,match.blockHeight,
                    1-Mathf.SmoothStep(0,1,(match.tick-match.blockTick)/18f));
            }
            bearing.style.display=DisplayStyle.None;
            int d=match.Direction(0);
            if(match.celebrate && !broadcast && match.lastKicker>=0)
            {
                var scorer=players[System.Array.IndexOf(Order,match.lastKicker)];
                int dGoal=match.Direction(match.team);
                GoalCamera(scorer.position,-dGoal,move);
                if(!reduced && !match.Practice) CelebrationShot(match,scorer,dGoal,goalTick);
                return;
            }
            if(!broadcast && (match.FollowingShot || match.shot && match.lastKicker==FullMatch.User && match.lastMove!=MatchAction.Head))
            {
                FrameGoal(match,!reduced);
                return;
            }
            Vector3 focus=players[3].position;
            // Keep the same side of the contest through the first decision after a regain.
            if(match.DefensiveView && !broadcast)
            {
                var centre=focus+Vector3.ClampMagnitude(ball.position-focus,5)*.45f;
                var offset=new Vector3(-4.2f*d,5.6f,-5.4f*d);
                camera.fieldOfView=58;
                var sweep=Quaternion.Euler(0,Shoulder*ScanAngle*.55f,0);
                camera.transform.SetPositionAndRotation(centre+offset,sweep*Quaternion.LookRotation(-offset));
                return;
            }
            if (match.scenario==Situation.Rebound && !broadcast && (match.loose || match.shot && match.lastKicker!=FullMatch.User))
            {
                camera.fieldOfView=66;
                camera.transform.SetPositionAndRotation(new Vector3(3.3f,5.4f,33.5f),Quaternion.Euler(19,-4,0));
                return;
            }
            if (broadcast)
            {
                focus=new Vector3(ball.position.x*.65f,0,ball.position.z*.83f);
                camera.fieldOfView=62;
                camera.transform.SetPositionAndRotation(focus+new Vector3(0,22,-17*d),
                    Quaternion.Euler(52,d>0 ? 0 : 180,0));
            }
            else
            {
                // Spatial easing makes crossing either wing reversible on a replay seek.
                float wing=Mathf.SmoothStep(0,1,(Mathf.Abs(focus.x)-18)/8);
                var goal=new Vector3(0,0,Mathf.Lerp(52,42,wing)*d);
                float angle=Mathf.Atan2(goal.x-focus.x,goal.z-focus.z)*Mathf.Rad2Deg+(Shoulder==0 ? manualYaw : Shoulder*ScanAngle);
                var forward=Quaternion.Euler(0,angle,0);
                camera.fieldOfView=Mathf.Lerp(62,68,wing);
                var position=focus+Vector3.up*Mathf.Lerp(2.6f,3.25f,wing)
                    -forward*new Vector3(-.62f,0,Mathf.Lerp(4.65f,5.2f,wing));
                bool duel=Shoulder==0 && match.owner==FullMatch.User && match.restart==Restart.None &&
                    (match.ControllingTouch || match.pending && !match.inAir && windup<=0);
                float lift=0;
                if(duel && !reduced)
                {
                    float nearest=2.6f;
                    for(int j=0;j<Order.Length;j++)
                        if(Order[j]>=11 && match.cards[Order[j]]<2)
                            nearest=Mathf.Min(nearest,Vector3.Distance(focus,players[j].position));
                    lift=Mathf.SmoothStep(0,1,(2.6f-nearest)/1.85f);
                    position+=Vector3.up*(1.25f*lift)+forward*Vector3.right*(1.35f*lift);
                    angle-=15*lift;
                    position+=Vector3.ClampMagnitude(ball.position-focus,1.4f)*(.24f*lift);
                }
                if(duel && match.SlideVisible && match.slideV1.victim==FullMatch.User)
                {
                    // Track the ball across the body without rotating the joystick basis.
                    float ease=reduced ? 1 : Mathf.SmoothStep(0,1,(match.tick-match.slideV1.start)/10f);
                    var offset=Vector3.ClampMagnitude(ball.position-focus,1.6f);
                    offset.y=0;
                    position+=(offset*.62f-forward*Vector3.forward*1.1f)*ease;
                    camera.fieldOfView+=5*ease;
                }
                position.x=Mathf.Clamp(position.x,-37.7f,37.7f);
                position.z=Mathf.Clamp(position.z,-54.6f,54.6f);
                camera.transform.SetPositionAndRotation(position,Quaternion.Euler(20+wing+8*lift,angle,0));
                if(duel && recoveryTicks==0) MarkScreenedBall(match);
            }
        }

        void BindTexture()
        {
            float ratio=field.contentRect.width/field.contentRect.height;
            // Before the first layout pass UI Toolkit can report NaN dimensions.
            if(!(ratio>0) || float.IsInfinity(ratio)) return;
            if (!texture || camera.targetTexture!=texture || Mathf.Abs(camera.aspect-ratio)>.001f)
            {
                FreeTexture();
                // Keep a fixed pixel budget on tall phones. Use more horizontal samples
                // for short, wide team shots where faces otherwise lose fine features.
                int width=ratio>1 ? 1080 : 864;
                texture=new RenderTexture(width,Mathf.Clamp(Mathf.RoundToInt(width/ratio),240,1728),24);
                texture.Create();
                camera.targetTexture=texture;
                image.image=texture;
                camera.aspect=ratio;
            }
        }

        Transform backdrop;
        Material paper;
        public void ShowReplay(FullMatch frame,float progress,float leadTicks)
        {
            ShowFixture(frame,true,leadTicks:leadTicks);
            int d=frame.Direction(frame.team);
            float sweep=Mathf.SmoothStep(0,1,progress);
            float side=frame.originX>0 ? -1 : 1;
            var goal=new Vector3(0,1.15f,d*52.11f);
            // Keep the finish in the same portrait frame as the ball, including angled shots.
            var path=goal-new Vector3(frame.originX*.001f,goal.y,frame.originY*.001f);
            var forward=path.sqrMagnitude>1 ? path.normalized : Vector3.forward*d;
            var lateral=Vector3.Cross(Vector3.up,forward);
            // Ease from a low tracking shot to a wider finish. Hold back as the
            // ball reaches the box so the keeper stays visible at either post.
            float arrival=1-Mathf.SmoothStep(0,1,Mathf.Abs(ball.position.z-goal.z)/13);
            float arc=4*sweep*(1-sweep);
            var rail=ball.position-forward*(9.6f-1.5f*sweep+3.7f*arrival)
                +lateral*(side*d*(3.3f+1.25f*arc-2.6f*arrival));
            rail.y=2.25f+1.65f*arc+.65f*arrival;
            var target=Vector3.Lerp(ball.position,goal,.16f+.33f*arrival);
            camera.fieldOfView=Mathf.Lerp(57,49,sweep)+9*arrival;
            camera.transform.SetPositionAndRotation(rail,Quaternion.LookRotation(target-rail));
        }

        void CelebrationShot(FullMatch match,Transform scorer,int direction,int tick)
        {
            var centre=scorer.position;
            float nearest=5.5f;
            int partner=-1;
            for(int slot=0;slot<Order.Length;slot++)
            {
                int i=Order[slot];
                if(i/11!=match.team || i==match.lastKicker || match.cards[i]>=2 || i%11==0) continue;
                float gap=Vector3.Distance(centre,players[slot].position);
                if(gap<nearest) { nearest=gap; partner=slot; }
            }
            float pull=Mathf.SmoothStep(0,1,tick/54f);
            float close=Mathf.SmoothStep(0,1,(tick-74)/40f);
            var aim=centre+Vector3.up*(1.1f+.26f*close);
            float distance=Vector3.Distance(camera.transform.position,aim);
            if(partner>=0)
            {
                float share=pull*(1-close);
                aim+=(players[partner].position-centre)*(.5f*share);
                distance=Mathf.Lerp(distance,Mathf.Max(distance,(nearest+2.3f)/(camera.aspect*.55f)),share);
            }
            // Hold a shared frame for the first reaction, then ease down
            // to eye level as the scorer takes over the frame.
            float arc=direction*(pull-.5f)*.38f;
            aim.y+=.09f*pull*(1-close);
            var from=aim+new Vector3(arc,.04f+.105f*pull*(1-close),-direction).normalized*(distance*(1-.27f*close));
            camera.transform.SetPositionAndRotation(from,Quaternion.LookRotation(aim-from));
        }

        void GoalCamera(Vector3 origin,int direction,int move)
        {
            camera.fieldOfView=32;
            float distance=Mathf.Max((move==4 || move==10) ? 5.4f : 4.65f,(move==1 ? 3.65f : 3.15f)/camera.aspect);
            var look=Vector3.forward*(-direction);
            camera.transform.SetPositionAndRotation(origin+Vector3.up*((move==4 || move==10) ? 1.28f : 1.07f)-look*distance,
                Quaternion.LookRotation(look));
        }

        public void Portrait(int slot,float turn,bool close,float seconds,bool running,Expression expression,float strength,int move=-1)
        {
            if(!(field.contentRect.width>0 && field.contentRect.height>0)) return;
            if(!ball) Build();
            if(!players[slot]) Footballer(slot);
            if(!backdrop)
            {
                backdrop=Shape(stadium.transform,new Vector3(0,41,-2),new Vector3(14,12,.1f),ink);
                paper=new Material(shader);
                paper.SetFloat("_Player",2);
                backdrop.GetComponent<Renderer>().sharedMaterial=paper;
            }
            backdrop.gameObject.SetActive(true);
            stadium.SetActive(true);
            image.style.display=DisplayStyle.Flex;
            ClearTags();
            ballCue.style.display=bearing.style.display=memory.style.display=strip.style.display=DisplayStyle.None;
            BindTexture();
            for(int i=0;i<players.Length;i++) if(players[i]) players[i].gameObject.SetActive(i==slot);
            Pose(slot,new BreakActor { faceY=1, vy=running ? 84 : 0 },(int)(seconds*60),true);
            if(running) RunCycle(slot,84,(int)(seconds*60));
            rigs[slot].BindNumber(Order[slot]%11+1);
            faces[slot]?.Bind(Order[slot]+1);
            AnimateFace(seconds,expression,strength,slot);
            var actor=players[slot];
            actor.SetPositionAndRotation(new Vector3(0,40,0),Quaternion.Euler(0,turn,0));
            var rig=rigs[slot];
            if(!running)
            {
                rig.torso.localRotation=Quaternion.Euler(1.8f+Mathf.Sin(seconds*2)*.8f,9,-1.5f);
                rig.head.localRotation=Quaternion.Euler(1,-9+Mathf.Sin(seconds)*3,1);
                // Keep the studio stance balanced at every viewing angle.
                if(slot==3)
                {
                    for(int j=0;j<2;j++)
                    {
                        int k=2*slot+j,side=2*j-1;
                        legs[k].localPosition=new Vector3(side*.104f,.901f,0);
                        legs[k].localRotation=Quaternion.Euler(-7,side*7,side*4);
                        knees[k].localRotation=Quaternion.Euler(13,0,0);
                        rig.boots[j].localRotation=Quaternion.Euler(-6,0,-side*4);
                        arms[k].localRotation=Quaternion.Euler(8,0,side*7);
                        rig.forearms[j].localRotation=Quaternion.Euler(-14,0,-side*4);
                    }
                }
            }
            camera.orthographic=false;
            camera.nearClipPlane=.03f;
            if(move>=0)
            {
                Celebrate(slot,Mathf.RoundToInt(seconds*FullMatch.Hz),move);
                AnimateFace(seconds,Expression.Smile,1,slot);
                GoalCamera(actor.position,1,move);
                return;
            }
            camera.fieldOfView=close ? 30 : 32;
            float distance=close ? Mathf.Max(1.26f,.755f/camera.aspect) : Mathf.Max(3.85f,(running ? 2.49f : 1.98f)/camera.aspect);
            camera.transform.SetPositionAndRotation(new Vector3(0,close ? 41.598f : 41.25f,distance),Quaternion.Euler(close ? 0 : 4.2f,180,0));
        }

        public Vector3 PitchPoint(Point point) =>
            camera.WorldToViewportPoint(new Vector3(point.X*.001f,.12f,point.Y*.001f));

        public Vector3 PlayerPoint(int index)
        {
            return camera.WorldToViewportPoint(players[System.Array.IndexOf(Order,index)].position+Vector3.up*1.85f);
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
            if(backdrop) backdrop.gameObject.SetActive(false);
            stadium.SetActive(false);
            camera.targetTexture=null;
            camera.orthographic=true;
            camera.transform.rotation=Quaternion.Euler(90,0,0);
        }

        public void Dispose()
        {
            if (camera) FreeTexture();
            else if (texture) Object.Destroy(texture);
            foreach(var mesh in kitMeshes) Object.Destroy(mesh);
            if(paper) Object.Destroy(paper);
            foreach(var look in looks) if(look) Object.Destroy(look);
            if(terrace) Object.Destroy(terrace);
            if(kitMaterial) Object.Destroy(kitMaterial);
            foreach(var material in materials.Values) Object.Destroy(material);
            if (stadium) Object.Destroy(stadium);
        }
    }
}
