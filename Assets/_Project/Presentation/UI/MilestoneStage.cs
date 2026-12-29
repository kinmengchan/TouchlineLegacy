using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        // Serialized in the family album. Keep these values stable.
        internal enum Milestone { League=0, ClubCup=1, International=2, Meridian=3, RisingStar=4, Transfer=5, Retirement=6 }

        void FamilyCeremony(int index)
        {
            LegacyHeader("My family",Family);
            var album=save.familyPrizesV1;
            var memory=album[index];
            MilestoneStage(memory.kind,memory.caption,memory.look.age,memory.look);
            Text($"GEN {memory.generation}    /    {index+1} of {album.Count}","city-meta");
            if(index>0) Option("OlderPrize","‹   "+PrizeName(album[index-1].kind),()=>FamilyCeremony(index-1));
            if(index+1<album.Count) Option("NewerPrize",PrizeName(album[index+1].kind)+"   ›",()=>FamilyCeremony(index+1));
        }

        static string PrizeName(Milestone kind) => kind switch {
            Milestone.Meridian=>"Golden Meridian", Milestone.RisingStar=>"Rising Star",
            Milestone.League=>"League champions", Milestone.International=>"International champions",
            Milestone.ClubCup=>"Cup winners", Milestone.Transfer=>"One last lap", _=>"Pass the shirt"
        };

        void MilestoneStage(Milestone kind,string caption,int age,MilestoneLook history,string recordedClub=null)
        {
            var colours=kind==Milestone.International ? default : ClubStrip.Home(history.club??recordedClub);
            bool farewell=kind==Milestone.Transfer || kind==Milestone.Retirement;
            bool gala=kind==Milestone.Meridian || kind==Milestone.RisingStar;
            var stage=new VisualElement {name="Milestone",pickingMode=PickingMode.Ignore};
            stage.AddToClassList(kind.ToString());
            body.Add(stage);
            var lights=new VisualElement {pickingMode=PickingMode.Ignore};
            lights.StretchToParentSize(); stage.Add(lights);
            float phase=0;
            lights.generateVisualContent+=ctx=>{
                var pen=ctx.painter2D;
                float width=lights.contentRect.width,height=lights.contentRect.height;
                void Line(float x,float y,float a,float b,float size,Color color)
                {
                    pen.lineWidth=size; pen.strokeColor=color;
                    pen.BeginPath(); pen.MoveTo(new Vector2(x*width,y*height));
                    pen.LineTo(new Vector2(a*width,b*height)); pen.Stroke();
                }
                Color gold=new Color32(255,208,93,255);
                Color mint=colours.Active ? colours.trim : new Color32(49,242,209,255);
                var accent=gala ? gold : mint;
                if(!gala)
                {
                    for(int i=0;i<8;i++)
                    {
                        float y=.36f+i*.058f;
                        Line(0,y,1,y,18,i%2==0 ? new Color32(21,53,80,255) : new Color32(26,65,90,255));
                        for(int n=0;n<43;n++)
                        {
                            float x=(n+.5f+i%2*.4f)/43;
                            Line(x,y-.015f,x,y+.012f,4,(n*17+i*7)%13<3 ? mint : (n+i)%9==0 ? gold : new Color32(9,26,49,255));
                        }
                    }
                    Line(0,.33f,1,.33f,3,accent);
                    Line(0,.8f,1,.8f,6,accent);
                    // Supporters hold scarves up at the rail. Keep the central lift unobstructed.
                    for(int i=0;i<6;i++)
                    {
                        float x=(i<3 ? .065f : .715f)+i%3*.11f;
                        float y=.73f+.014f*Mathf.Sin(phase*5+i)-.028f*(i%2);
                        var navy=new Color32(6,20,42,255);
                        Line(x,.8f,x,y-.01f,19,navy);
                        pen.fillColor=navy; pen.BeginPath();
                        pen.Arc(new Vector2(x*width,(y-.031f)*height),7,0,360); pen.Fill();
                        for(int s=-1;s<=1;s+=2)
                        {
                            Line(x+.016f*s,y,x+.046f*s,y-.092f,6,navy);
                            Line(x+.049f*s,y-.088f,x+.052f*s,y-.048f,4,accent);
                        }
                        Line(x-.054f,y-.092f,x+.054f,y-.092f,8,i%2==0 ? gold : mint);
                        for(int j=-1;j<=1;j++) Line(x+.036f*j,y-.104f,x+.036f*j,y-.08f,3,Color.white);
                    }
                }
                for(int side=0;side<=1;side++)
                {
                    int sign=side==0 ? 1 : -1;
                    float x=side+.12f*sign;
                    if(gala)
                        for(int i=0;i<6;i++) Line(side+i*.038f*sign,0,side+i*.038f*sign,1,2,new Color32(126,91,55,255));
                    Line(x,.1f,side+.55f*sign,1,45,new Color32(205,230,255,25));
                    for(int i=-2;i<=2;i++) Line(x+.04f*i,.085f,x+.04f*i,.12f,9,Color.white);
                }
                if(farewell) return;
                for(int i=0;i<58;i++)
                {
                    float x=Mathf.Repeat(i*.618f+.025f*Mathf.Sin(phase*4+i),1);
                    float y=Mathf.Repeat(i*.413f+phase*(.32f+i%4*.046f),1);
                    Line(x,y,x+.013f*Mathf.Cos(phase*7+i),y+.016f,3,i%3==0 ? Color.white : i%2==0 ? gold : accent);
                }
            };
            var player=new Portrait(stage,conversation:true);
            var image=stage.Q<Image>("Reaction");
            if(image!=null) image.scaleMode=ScaleMode.ScaleToFit;
            var style=history.Valid ? history.style : save.identityV1.style;
            player.Show(history.Valid ? history.face : save.Look,history.Valid ? history.age : age,
                false,style,asset:style.Model(false),tide:history.Valid && history.boots,strip:colours);
            player.MilestonePose(stage,kind,colours,PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0,
                seconds=>{phase=seconds; lights.MarkDirtyRepaint();});
            var strip=new VisualElement {name="MilestoneTitle"};
            stage.Add(strip);
            ProfileText(strip,PrizeName(kind),"medal-title");
            ProfileText(strip,caption,"medal-detail");
        }

        sealed partial class Portrait
        {
            // The prop belongs only to the portrait, never to the player's equipment.
            Transform Trophy(VisualElement stage,Milestone kind,ClubStrip colours)
            {
                var root=new GameObject("Prize "+kind).transform;
                root.SetParent(pivot,false);
                Material Finish(Color color)
                {
                    var mat=new Material(kit.shader);
                    mat.SetColor("_Tint",color);
                    stage.RegisterCallback<DetachFromPanelEvent>(_=>Object.Destroy(mat));
                    return mat;
                }
                var gold=Finish(new Color32(255,183,42,255));
                var shine=Finish(new Color32(255,239,158,255));
                var dark=Finish(new Color32(26,36,68,255));
                var trim=Finish(colours.Active ? colours.shirt : kind==Milestone.International ? new Color32(48,148,218,255) :
                    kind==Milestone.League ? new Color32(205,52,75,255) : new Color32(41,203,183,255));
                void Part(PrimitiveType type,Material mat,float x,float y,float z,float w,float h,float d,float angle=0)
                {
                    var item=GameObject.CreatePrimitive(type);
                    var collision=item.GetComponent<Collider>();
                    collision.enabled=false;
                    Object.Destroy(collision);
                    item.transform.SetParent(root,false);
                    item.transform.localPosition=new Vector3(x,y,z);
                    item.transform.localScale=new Vector3(w,h,d);
                    item.transform.localRotation=Quaternion.Euler(0,0,angle);
                    item.GetComponent<Renderer>().sharedMaterial=mat;
                }
                void Ring(Material mat,float y,float size,float thickness) =>
                    Part(PrimitiveType.Cylinder,mat,0,y,0,size,thickness/2,size);
                Ring(dark,-.173f,.195f,.052f);
                Ring(shine,-.147f,.19f,.012f);
                Ring(gold,-.105f,.07f,.08f);
                Part(PrimitiveType.Cube,gold,0,-.174f,.095f,.092f,.027f,.008f);
                if(kind==Milestone.Meridian || kind==Milestone.International)
                {
                    Part(PrimitiveType.Sphere,gold,0,.045f,0,.238f,.238f,.238f);
                    for(int i=0;i<16;i++)
                    {
                        float angle=2*Mathf.PI*i/16;
                        Part(PrimitiveType.Cube,shine,.148f*Mathf.Cos(angle),.045f+.148f*Mathf.Sin(angle),0,
                            .013f,.062f,.023f,i*22.5f);
                    }
                    Part(PrimitiveType.Cylinder,kind==Milestone.International ? trim : shine,0,.044f,0,.25f,.009f,.25f,23);
                }
                else if(kind==Milestone.RisingStar)
                {
                    for(int i=0;i<5;i++)
                    {
                        float a=i*2*Mathf.PI/5;
                        Part(PrimitiveType.Cube,i%2==0 ? gold : shine,.067f*Mathf.Sin(a),.028f+.067f*Mathf.Cos(a),0,
                            .076f,.169f,.065f,-i*72);
                    }
                }
                else
                {
                    Part(PrimitiveType.Sphere,gold,0,.035f,0,.224f,.235f,.224f);
                    Ring(gold,.08f,.226f,.117f);
                    Ring(shine,.14f,.25f,.02f);
                    Ring(trim,.104f,.23f,.023f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Part(PrimitiveType.Cube,shine,.15f*s,.103f,0,.1f,.023f,.032f);
                        Part(PrimitiveType.Cube,gold,.19f*s,.035f,0,.023f,.15f,.032f);
                        Part(PrimitiveType.Cube,gold,.14f*s,-.049f,0,.138f,.023f,.032f,21*s);
                        Part(PrimitiveType.Cube,trim,.161f*s,-.09f,0,.026f,.2f,.012f,9*s);
                    }
                }
                return root;
            }

            public void MilestonePose(VisualElement stage,Milestone kind,ClubStrip colours,bool still,Action<float> lights)
            {
                if(!camera) return;
                bool leaving=kind==Milestone.Transfer || kind==Milestone.Retirement;
                bool individual=kind==Milestone.Meridian || kind==Milestone.RisingStar;
                var prize=leaving ? null : Trophy(stage,kind,colours);
                var bones=model.GetComponentInChildren<SkinnedMeshRenderer>().bones;
                Transform Bone(string name)=>Array.Find(bones,b=>b.name=="GW_"+name);
                var neck=Bone("Head");
                var neckRest=neck.localRotation;
                pivot.rotation=Quaternion.identity;
                // FBX axis conversion can swap the anatomical labels in portrait space.
                bool leftIsNegative=pivot.InverseTransformPoint(Bone("ArmL").position).x<0;
                Action<Vector3> Arm(int side)
                {
                    string suffix=(side<0)==leftIsNegative ? "L" : "R";
                    var arm=Bone("Arm"+suffix);
                    var elbow=Bone("Elbow"+suffix);
                    var start=arm.localRotation;
                    var forearm=elbow.localRotation;
                    var palm=new Vector3(.04f*side,-.28f,.024f);
                    return point=>{
                        arm.localRotation=start; elbow.localRotation=forearm;
                        Vector3 upper=elbow.position-arm.position;
                        Vector3 lower=pivot.rotation*palm;
                        var aim=pivot.TransformPoint(point)-arm.position;
                        float a=upper.magnitude,b=lower.magnitude;
                        float length=Mathf.Clamp(aim.magnitude,.06f,a+b-.002f);
                        float along=(a*a-b*b+length*length)/(2*length);
                        var bend=Vector3.ProjectOnPlane(pivot.rotation*new Vector3(side,-.85f,-.55f),aim).normalized;
                        var joint=aim.normalized*along+bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
                        var rotate=Quaternion.FromToRotation(upper,joint);
                        arm.rotation=rotate*arm.rotation;
                        elbow.rotation=Quaternion.FromToRotation(rotate*lower,aim-joint)*elbow.rotation;
                    };
                }
                var left=Arm(-1); var right=Arm(1);
                void Pose(float seconds)
                {
                    lights(seconds);
                    float lift=Mathf.SmoothStep(0,1,(seconds-.33f)/1.14f);
                    float wave=Mathf.Sin((seconds-1.5f)*7)*lift;
                    float settle=Mathf.SmoothStep(0,1,(seconds-2.25f)/.85f);
                    pivot.rotation=Quaternion.Euler(0,Mathf.Lerp(-13,11,seconds/3.2f),0);
                    neck.localRotation=neckRest;
                    neck.rotation=Quaternion.Euler(14*(1-lift)-(leaving ? 0 : 10)*lift+5*settle,7*wave,0)*neck.rotation;
                    float blink=Mathf.Clamp01(1-Mathf.Abs(seconds-.56f)/.1f);
                    rig.Set("BlinkL",blink); rig.Set("BlinkR",blink);
                    rig.Set("Smile",lift*(leaving ? .38f : .93f));
                    rig.Set("Raise",leaving ? .46f : lift*.3f);
                    rig.Set("Open",leaving || individual ? 0 : .53f*lift*(1-settle));
                    if(leaving)
                    {
                        float goodbye=kind==Milestone.Retirement ? lift-.68f*settle : lift;
                        left(Vector3.Lerp(new Vector3(-.32f,1.01f,.19f),new Vector3(-.42f+.1f*wave,1.87f,.13f),goodbye));
                        if(kind==Milestone.Retirement)
                            neck.rotation=Quaternion.Euler(16*settle,0,0)*neck.rotation;
                        right(new Vector3(-.05f,1.31f,.16f));
                    }
                    else
                    {
                        float y=1.17f+.81f*lift+.013f*wave;
                        float reach=.34f+.11f*Mathf.Sin(lift*Mathf.PI)-.23f*lift;
                        prize.localPosition=new Vector3(0,y,reach);
                        float grip=individual || kind==Milestone.International ? .147f : .194f;
                        left(new Vector3(-grip,y+.025f,reach)); right(new Vector3(grip,y+.025f,reach));
                    }
                    camera.orthographicSize=leaving ? .81f : .9f;
                    camera.transform.position=pivot.position+new Vector3(0,leaving ? 1.29f : 1.35f,4);
                }
                Pose(still ? 1.85f : 0);
                if(!still)
                {
                    float start=Time.unscaledTime;
                    stage.schedule.Execute(()=>{ if(camera) Pose(Time.unscaledTime-start); }).Every(33).ForDuration(3200);
                }
                stage.schedule.Execute(()=>{
                    if(!camera) return;
                    Pose(still ? 1.85f : 3.2f);
                    stage.schedule.Execute(()=>{ if(camera) camera.enabled=false; }).StartingIn(120);
                }).StartingIn(still ? 100 : 3200);
            }
        }
    }
}
