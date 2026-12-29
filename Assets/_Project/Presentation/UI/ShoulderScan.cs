using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class EyeView
    {
        readonly ScanMemory[] sightings=new ScanMemory[22];
        readonly Label runnerTag=new Label { name="ScanRunner",pickingMode=PickingMode.Ignore };
        readonly Label dangerTag=new Label { name="ScanPressure",pickingMode=PickingMode.Ignore };
        int highlighted=-1;
        public string ReadLane { get; private set; }
        public float ScanAngle=74;

        void SetupScan()
        {
            foreach(var tag in new[]{runnerTag,dangerTag})
            {
                tag.AddToClassList("scan-tag");
                image.Add(tag);
            }
            ClearTags();
        }

        void ClearTags() => runnerTag.style.display=dangerTag.style.display=DisplayStyle.None;

        bool InSight(BreakActor viewer,BreakActor actor,out Vector3 point)
        {
            var world=new Vector3(actor.x*.001f,1.1f,actor.y*.001f);
            point=camera.WorldToViewportPoint(world);
            // A chase camera behind the winger must not give eyes in the back of his head.
            var delta=world-new Vector3(viewer.x*.001f,1.1f,viewer.y*.001f);
            return point.z>0 && point.x>0 && point.x<1 && point.y>0 && point.y<1 &&
                Vector3.Dot(camera.transform.forward,delta.normalized)>.55f;
        }

        void Tag(Label tag,Vector3 point,string title)
        {
            tag.text=title;
            tag.style.display=DisplayStyle.Flex;
            tag.style.left=Mathf.Clamp(point.x*field.contentRect.width-54,4,field.contentRect.width-112);
            tag.style.top=Mathf.Clamp((1-point.y)*field.contentRect.height-56,98,field.contentRect.height-215);
        }

        public int ScannedRunner(FullMatch match)
        {
            if(highlighted<0 || match.team!=0 || match.restart!=Restart.None || match.cards[highlighted]>=2)
                return -1;
            var sample=sightings[highlighted];
            return match.Remembers(sample) && sample.Last.id==match.squad[highlighted].id ? highlighted : -1;
        }
        public ScanMemory RunnerMemory(int slot) => sightings[slot];
        int markerSlot=-1;
        string pressureRead;
        float markerDistance;
        public void BeginScan() => markerSlot=-1;
        public void ForgetRunner()
        {
            highlighted=markerSlot=-1;
            pressureRead=null;
        }

        public string LastPressure(FullMatch match)
        {
            if(markerSlot<0 || match.team!=0 || match.restart!=Restart.None ||
                match.cards[markerSlot]>=2) return null;
            var snapshot=sightings[markerSlot];
            return match.Remembers(snapshot) && snapshot.Last.id==match.squad[markerSlot].id ?
                pressureRead : null;
        }

        int threatSlot=-1,threatOwner=-1;
        string threatRead;
        FullMatch threatMatch;
        ScanMemory threatMemory;
        public string Threat(FullMatch match) => match==threatMatch && match.team==1 && match.owner==threatOwner &&
            threatSlot>=12 && match.cards[threatSlot]<2 && match.Remembers(threatMemory) &&
            threatMemory.Last.id==match.squad[threatSlot].id ? threatRead : null;

        public void ReadThreat(FullMatch match)
        {
            var viewer=match.squad[FullMatch.User];
            int best=24000;
            Vector3 spot=default;
            for(int i=12;i<22;i++)
            {
                var actor=match.squad[i];
                if(i==match.owner || match.cards[i]>=2 || !InSight(viewer,actor,out var point)) continue;
                int gap=Meeting.Distance(Meeting.At(viewer),Meeting.At(actor));
                if(gap>=best) continue;
                var memory=new ScanMemory();
                memory.ObserveSquad(match,i,true);
                if(!memory.Visible) continue;
                threatMemory=memory; threatMatch=match;
                best=gap; spot=point; threatSlot=i; threatOwner=match.owner;
                string side=(actor.x-viewer.x)*match.Direction(0)<0 ? "LEFT" : "RIGHT";
                string run=actor.vy*match.Direction(1)>30 ? "RUN" : "OUTLET";
                threatRead=$"#{FullMatch.ShirtNumber(actor.id)}   {side} {run}   {gap/1000f:0.0}m";
            }
            if(best<24000) Tag(dangerTag,spot,"#"+FullMatch.ShirtNumber(match.squad[threatSlot].id));
        }

        public void ReadShoulder(FullMatch match)
        {
            var viewer=match.squad[FullMatch.User];
            int danger=-1,runner=-1;
            float best=999,nearest=14;
            Vector3 pressurePoint=default,runnerPoint=default;
            for(int i=0;i<22;i++)
            {
                if(i==FullMatch.User || match.cards[i]>=2) continue;
                var actor=match.squad[i];
                bool seen=InSight(viewer,actor,out var point);
                sightings[i].ObserveSquad(match,i,seen);
                if(!sightings[i].Visible) continue;
                float metres=Meeting.Distance(Meeting.At(viewer),Meeting.At(actor))*.001f;
                if(i>=11)
                {
                    if(metres<nearest) { danger=i; nearest=metres; pressurePoint=point; }
                    continue;
                }
                if(metres<1 || metres>40) continue;
                float score=Mathf.Abs(.5f-point.x)+metres*.013f;
                if(score<best) { best=score; runner=i; runnerPoint=point; }
            }
            if(danger>=0)
            {
                var marker=sightings[danger].Last;
                string cue=nearest<2 ? "TIGHT" : Closing(viewer,marker) ? "CLOSING" : "MARKER";
                // Retain the observed side. Never follow a marker through occlusion.
                int across=(marker.x-viewer.x)*match.Direction(0);
                string side=Mathf.Abs(across)<600 ? "CENTRE" : across<0 ? "LEFT" : "RIGHT";
                // A longer sweep may reveal a distant player after the close
                // challenger leaves the frame. Keep the near threat until it expires.
                if(markerSlot==danger || nearest<markerDistance || LastPressure(match)==null)
                {
                    markerSlot=danger;
                    markerDistance=nearest;
                    pressureRead=$"{side} {cue}  {nearest:0.0}m";
                }
                Tag(dangerTag,pressurePoint,$"{cue}   {nearest:0.0}m");
            }
            if(runner<0) return;
            highlighted=runner;
            var target=sightings[runner].Last;
            bool risk=false;
            for(int i=11;i<22;i++)
                if(match.cards[i]<2 && sightings[i].Visible && ScanMemory.Blocks(viewer,target,sightings[i].Last,1150))
                    risk=true;
            string run=risk ? "SCREENED" : Closing(viewer,target) ? "SHORT" :
                target.vy*match.Direction(0)>30 ? "RUNNING" : "SUPPORT";
            if(danger>=0 && Mathf.Abs(runnerPoint.x-pressurePoint.x)*field.layout.width<110 &&
                Mathf.Abs(runnerPoint.y-pressurePoint.y)*field.layout.height<38)
                runnerPoint.y-=40/field.layout.height;
            ReadLane=run;
            Tag(runnerTag,runnerPoint,$"#{FullMatch.ShirtNumber(target.id)}   {run}");
        }

        static bool Closing(BreakActor user,BreakActor actor)
        {
            int now=Meeting.Distance(Meeting.At(user),Meeting.At(actor));
            return Meeting.Distance(Meeting.At(user,12),Meeting.At(actor,12))+200<now;
        }

        void ReadDrill(BreakState state)
        {
            var viewer=state.Winger;
            var rival=state.Defender;
            bool seen=InSight(viewer,rival,out var danger) &&
                !ScanMemory.Blocks(viewer,rival,state.Carrier) && !ScanMemory.Blocks(viewer,rival,state.Keeper);
            if(seen)
            {
                float metres=Meeting.Distance(Meeting.At(viewer),Meeting.At(rival))*.001f;
                Tag(dangerTag,danger,(Closing(viewer,rival) ? "CLOSING" : "MARKER")+$"   {metres:0.0}m");
            }
            if(scan.Visible && InSight(viewer,state.Carrier,out var point))
                Tag(runnerTag,point,seen && ScanMemory.Blocks(viewer,state.Carrier,rival,1150) ? "#8   SCREENED" : "#8   RETURN");
        }
    }
}
