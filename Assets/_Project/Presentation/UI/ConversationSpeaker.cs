using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        // Named contacts use authored busts. Club roles follow the current registration.
        readonly struct Speaker
        {
            public readonly string asset,look;
            public readonly int age;
            public readonly bool family,preSchool;
            public float EyeDrop=>!family ? 0 : age<2 ? .158f : age<13 ? Mathf.Lerp(.135f,.062f,(age-2)/10f) : age<18 ? .032f : 0;
            public Speaker(string asset,string look=null,int age=16,bool family=false,bool preSchool=false)
            {
                this.asset=asset; this.look=look; this.age=age; this.family=family; this.preSchool=preSchool;
            }
        }

        Speaker FamilySpeaker(string contact,FamilyRules rules)
        {
            var w=Week;
            if(contact!=AcademyWeek.ChildContact || w.childYear<=0) return default;
            int age=Math.Max(0,w.Year-w.childYear);
            var stage=rules.Stage(age);
            // Birth order survives switching the chosen successor back and forth.
            bool younger=w.homeLife.otherYear>0 && w.childYear>w.homeLife.otherYear;
            return new Speaker("Story_"+stage+(younger ? "Sibling" : ""),age:age,family:true,preSchool:age<rules.schoolAge);
        }

        static Speaker Neighbour(District area,bool apartment)
        {
            string id=area switch {
                District.Cafe=>"bea", District.Market=>"kit", District.Pier=>"sol",
                District.Ground=>"len", District.Home when apartment=>"nell",
                District.Stadium=>"jo", District.Station=>"val", _=>null
            };
            return id==null ? default : new Speaker("Story_"+id);
        }

        Speaker ManagerSpeaker()
        {
            var w=Week;
            string club=w.Team(0);
            return new Speaker("Varsity07",FootballerLook.CareerLook(
                $"coach/{w.ClubCountry}/{club}/{w.ManagerSince(club,w.Year)}"),46);
        }

        Speaker SquadSpeaker(int shirt)
        {
            var w=Week;
            var squads=w.ActiveSquads;
            if(squads==null) return new Speaker("Drill07",FootballerLook.ForPlayer(shirt));
            var member=squads.Player(w.Team(0),shirt);
            string look=FootballerLook.CareerLook(member.id);
            if(!string.IsNullOrEmpty(w.originalSquad) && member.intake<w.firstSummer)
            {
                int side=member.origin==w.originalSquad ? 0 : 1;
                int old=LeagueHistory.Shirt(member.origin,member.intake);
                int id=old<=11 ? side*11+old : 23+side*5+old-12;
                if(id!=7) look=FootballerLook.ForPlayer(id);
            }
            return new Speaker("Drill07",look);
        }

        sealed partial class Portrait
        {
            // Share the player's camera and render target. The guest has an independent rig and material.
            public Action<float> Cast(VisualElement stage,Speaker speaker,Reaction mood,FootballScene scene)
            {
                if(!camera || speaker.asset==null) return null;
                var prefab=Resources.Load<GameObject>("Match/"+speaker.asset);
                if(!prefab) return null;
                var guest=new GameObject("Conversation guest");
                var actor=Object.Instantiate(prefab,guest.transform,false);
                var skin=actor.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var bones=skin.bones;
                Transform Bone(string id)=>Array.Find(bones,b=>b && b.name=="GW_"+id);
                var head=Bone("Head");
                var spine=Bone("Spine");
                var arm=Bone("ArmR");
                var forward=speaker.look==null ? head.position-spine.position :
                    Bone("ShinL").position-Bone("HipL").position;
                actor.transform.rotation=Quaternion.FromToRotation(
                    Vector3.ProjectOnPlane(forward,Vector3.up),Vector3.forward)*actor.transform.rotation;
                var anchor=pivot.position+Vector3.right*.60f-Vector3.up*speaker.EyeDrop;
                bool little=speaker.preSchool;
                if(speaker.family && speaker.age<13)
                    head.localScale=Vector3.Scale(head.localScale,new Vector3(1,little ? .78f : .92f,1));
                var paint=new Material(Resources.Load<Shader>("Stadium"));
                paint.SetFloat("_Player",1);
                var face=new FaceRig(skin,paint);
                if(speaker.look!=null) face.Apply(speaker.look,speaker.age);
                var neckRest=head.localRotation;
                var torsoRest=spine.localRotation;
                var shoulderRest=arm.localRotation;
                stage.RegisterCallback<DetachFromPanelEvent>(_=>{
                    if(guest) guest.SetActive(false);
                    Object.Destroy(guest);
                    Object.Destroy(paint);
                });

                bool friendly=mood==Reaction.Warm || mood==Reaction.Proud;
                bool serious=mood==Reaction.Troubled || mood==Reaction.Determined;
                // Two short phrases, a pause for the listener's nod, then a held expression.
                return seconds=>{
                    float Pulse(float centre,float width) =>
                        Mathf.SmoothStep(0,1,1-Mathf.Abs(seconds-centre)/width);
                    float first=Pulse(.55f,.55f),second=Pulse(1.88f,.74f);
                    float voice=Mathf.Max(first,second);
                    float accent=mood switch {
                        Reaction.Proud=>first+.8f*second, Reaction.Determined=>Pulse(1.7f,.3f),
                        Reaction.Warm=>Pulse(.82f,.73f), Reaction.Troubled=>Pulse(1.16f,.85f),
                        Reaction.Reflective=>Pulse(1.5f,1f), _=>second
                    };
                    bool quiet=mood==Reaction.Troubled || mood==Reaction.Reflective;
                    float lean=quiet ? -3 : friendly ? 5 : 7;
                    float dip=quiet ? 12 : mood==Reaction.Proud ? -9 : 5;
                    float glance=quiet ? 18 : -6;
                    // Demonstrate the run, lean in for a private word or yield the microphone.
                    float point=scene==FootballScene.Training ? Pulse(.96f,.78f) : 0;
                    float aside=scene==FootballScene.Lockers ? Pulse(1.5f,1.25f) : 0;
                    float handoff=scene==FootballScene.Interview ? Mathf.SmoothStep(0,1,(seconds-2.1f)/.46f) : 0;
                    voice*=1-handoff;
                    guest.transform.position=anchor+Vector3.up*(little ? .019f*(first+second) : 0);
                    float blink=Pulse(1.14f,.115f);
                    face.Set("BlinkL",blink); face.Set("BlinkR",blink);
                    face.Set("Open",little ? 0 : voice*(.19f+.68f*Mathf.Abs(Mathf.Sin(seconds*13))));
                    face.Set("Smile",friendly ? .54f+.36f*accent-.21f*voice : 0);
                    face.Set("Frown",serious ? .42f+.34f*accent : 0);
                    face.Set("Raise",serious ? 0 : .21f+first*.54f);
                    face.Set("Knit",serious ? .55f+second*.35f : 0);
                    guest.transform.rotation=Quaternion.Euler(0,-36-5*second,0);
                    spine.localRotation=torsoRest;
                    head.localRotation=neckRest;
                    arm.localRotation=shoulderRest;
                    spine.rotation=Quaternion.Euler(2+lean*accent+5*aside-5*handoff,8-5*accent+17*point,-3*aside)*spine.rotation;
                    head.rotation=Quaternion.Euler(dip*accent-4*second-speaker.EyeDrop*72,
                        -6+glance*accent+18*point,friendly ? 5+6*accent : -2)*head.rotation;
                    arm.rotation=Quaternion.Euler(-9-(quiet ? 4 : 26)*accent-18*point,0,5+(friendly ? 14 : 6)*accent+9*point)*arm.rotation;
                };
            }
        }
    }
}
