using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        enum Reaction { Listening, Reflective, Warm, Determined, Troubled, Proud }

        // Keep dialogue and decisions outside the moving image. No tap or timer gates a reply.
        void Conversation(string title,string context,District place,Attire outfit,Reaction mood,CityPerson person=null,Speaker guest=default,FootballScene scene=FootballScene.None)
        {
            var stage=new VisualElement {name="Conversation",pickingMode=PickingMode.Ignore};
            body.Add(stage);
            VisualElement setting=scene==FootballScene.None ? HomeArt(place) : FootballBackdrop(scene);
            setting.StretchToParentSize(); stage.Add(setting);
            var shade=new VisualElement {name="SceneShade",pickingMode=PickingMode.Ignore};
            shade.StretchToParentSize(); stage.Add(shade);

            if(person!=null) guest=new Speaker("Story_"+person.id);
            bool pair=guest.asset!=null;
            stage.EnableInClassList("two-shot",pair);
            var portrait=new Portrait(stage,conversation:true,pair:pair);
            var player=save.identityV1;
            // A legacy save has no deliberate off-duty selection. Leave the saved kit untouched.
            if(outfit==Attire.OffDuty && !player.created && !save.wardrobeV1) player.casual=1;
            ShowOutfit(portrait,outfit,false,player,Week.lifestyle.Wears(LifestyleItem.Jacket),
                fixture:outfit==Attire.Match && Week.Matchday);
            bool still=PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)!=0;
            stage.EnableInClassList("still",still);
            stage.EnableInClassList("reaction-"+mood,true);
            portrait.React(stage,mood,still,guest,scene);

            var copy=new VisualElement {name="SceneCaption",pickingMode=PickingMode.Ignore};
            stage.Add(copy);
            if(person!=null)
            {
                copy.AddToClassList("with-face");
                var face=CityScreen.Portrait(person);
                face.name="SpeakerArt";
                copy.Add(face);
            }
            var name=ProfileText(copy,title,"academy-title");
            name.AddToClassList("scene-name");
            ProfileText(copy,context,"scene-role");
            ProfileText(stage,save.identityV1.created ? save.identityV1.display : "No. 7","scene-player");
        }

        sealed partial class Portrait
        {
            // Pose from the imported rest transforms every frame. The animation reads no match clock or RNG.
            public void React(VisualElement stage,Reaction mood,bool still,Speaker guest,FootballScene scene)
            {
                if(!camera) return;
                var speak=Cast(stage,guest,mood,scene);
                var mic=scene==FootballScene.Interview ? Microphone(stage) : null;
                var bones=model.GetComponentInChildren<SkinnedMeshRenderer>(true).bones;
                Transform Bone(string id)=>Array.Find(bones,b=>b && b.name=="GW_"+id);
                var head=Bone("Head");
                var spine=Bone("Spine");
                var arm=Bone("ArmL");
                var neckRest=head.localRotation;
                var bodyRest=spine.localRotation;
                var armRest=arm.localRotation;
                bool down=mood==Reaction.Troubled || mood==Reaction.Reflective;
                bool happy=mood==Reaction.Warm || mood==Reaction.Proud;
                float pitch=mood switch {
                    Reaction.Troubled=>12, Reaction.Reflective=>8, Reaction.Proud=>-6,
                    Reaction.Determined=>4, _=>0
                };
                float tilt=mood switch {
                    Reaction.Warm=>-7, Reaction.Listening=>5, Reaction.Troubled=>-4, _=>0
                };
                float turn=down ? 34 : mood==Reaction.Determined ? 22 : 30;
                var start=Time.unscaledTime;
                void Pose(float seconds)
                {
                    speak?.Invoke(seconds);
                    mic?.Invoke(seconds);
                    float ready=Mathf.SmoothStep(0,1,(seconds-2.15f)/.6f);
                    float follow=scene switch {
                        FootballScene.Interview=>-19*ready,
                        FootballScene.Training=>-25*Mathf.Sin(Mathf.PI*Mathf.Clamp01((seconds-.55f)/1.5f)),
                        FootballScene.Lockers=>6*ready, _=>0
                    };
                    float ease=Mathf.SmoothStep(0,1,seconds/.85f);
                    float nod=Mathf.Sin(Mathf.PI*Mathf.Clamp01((seconds-.88f)/.62f));
                    float breath=Mathf.Sin(Mathf.PI*Mathf.Clamp01(seconds/2.6f));
                    float blink=Mathf.SmoothStep(0,1,1-Mathf.Abs(seconds-1.74f)/.11f);
                    // Answer the speaker's first phrase, then settle into eye contact.
                    float answer=Mathf.Sin(Mathf.PI*Mathf.Clamp01((seconds-1.12f)/1.32f));
                    float strength=.6f+.4f*ease;
                    rig.Set("BlinkL",blink);
                    rig.Set("BlinkR",blink);
                    rig.Set("Smile",happy ? strength*(mood==Reaction.Proud ? .58f : .86f) : 0);
                    rig.Set("Raise",mood==Reaction.Listening ? .4f+.45f*answer : happy ? .22f+.32f*answer : 0);
                    rig.Set("Knit",mood==Reaction.Determined ? .86f*strength : down ? .48f*strength : 0);
                    rig.Set("Frown",mood==Reaction.Troubled ? .84f*strength : mood==Reaction.Determined ? .36f : 0);
                    pivot.rotation=Quaternion.Euler(0,turn-8+ease*8+(speak!=null ? 8 : 0),0);
                    spine.localRotation=bodyRest;
                    head.localRotation=neckRest;
                    arm.localRotation=armRest;
                    spine.rotation=Quaternion.Euler(down ? 5 : -1, -9, happy ? 3 : -2)*spine.rotation;
                    head.rotation=Quaternion.Euler(pitch+guest.EyeDrop*76+nod*(down ? 3 : 7),
                        8*ease+follow+(down ? -16 : 5)*answer,tilt+(happy ? -5 : 3)*answer)*head.rotation;
                    arm.rotation=Quaternion.Euler(happy ? -14-13*answer : 7,0,-6-breath*3)*arm.rotation;
                    camera.orthographicSize=Mathf.Lerp(.42f,.372f,ease)+(speak==null ? 0 : .023f);
                    camera.transform.position=pivot.position+new Vector3(speak==null ? 0 : .30f,focus-(speak==null ? .095f : .113f)+.006f*breath,4);
                }
                Pose(still ? 3 : 0);
                if(!still)
                    stage.schedule.Execute(()=>{
                        if(camera) Pose(Time.unscaledTime-start);
                    }).Every(33).ForDuration(2800);
                // Hold the last rendered pose without rendering an extra camera while the player reads.
                stage.schedule.Execute(()=>{
                    if(!camera) return;
                    Pose(3);
                    stage.schedule.Execute(()=>{ if(camera) camera.enabled=false; }).StartingIn(120);
                }).StartingIn(still ? 100 : 2800);
            }
        }
    }
}
