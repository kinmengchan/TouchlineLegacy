using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    internal sealed partial class EyeView
    {
        // Solve the two links in the sagittal plane. The shin pivot is 8 mm forward.
        static Vector2 LegAngles(float forward,float down)
        {
            const float upper=.379f,lower=.41f;
            float reach=Mathf.Clamp(Mathf.Sqrt(forward*forward+down*down),.14f,upper+lower-.001f);
            float thigh=Mathf.Acos(Mathf.Clamp((upper*upper+reach*reach-lower*lower)/(2*upper*reach),-1,1));
            float knee=Mathf.Acos(Mathf.Clamp((reach*reach-upper*upper-lower*lower)/(2*upper*lower),-1,1));
            float offset=Mathf.Atan2(.008f,upper);
            return new Vector2(offset-thigh-Mathf.Atan2(forward,down),knee-offset)*Mathf.Rad2Deg;
        }

        // A support interval followed by heel recovery, knee drive and extension.
        // The ground foot travels backward at the footballer's forward speed.
        void RunCycle(int slot,float speed,int tick,float phase=-1,Vector3 velocity=default)
        {
            var rig=rigs[slot];
            float pace=Mathf.Clamp01(speed/128);
            float blend=Mathf.SmoothStep(0,1,(speed-5)/42);
            float cycle=Mathf.Repeat((phase<0 ? tick/Mathf.Lerp(37,26,pace) : phase)+slot*.317f,1);
            // Facing can stay on the ball during a retreat or a lateral press.
            Vector3 travel=velocity.sqrMagnitude>0
                ? players[slot].InverseTransformDirection(velocity.normalized) : Vector3.forward;
            float lateral=Mathf.Abs(travel.x);
            float lean=7+pace*(11*travel.z+4*lateral);
            float drive=pace*Mathf.Abs(travel.z);
            float hip=.835f-.029f*Mathf.Sin(4*Mathf.PI*cycle-.6f);
            float sway=Mathf.Cos(cycle*2*Mathf.PI);
            // The hands trail shoulder rotation slightly. Keep the support
            // foot and heel recovery on the existing distance-based phase.
            float pump=Mathf.Cos(cycle*2*Mathf.PI-.19f)*travel.z;
            rig.torso.localPosition=Vector3.Lerp(rig.torso.localPosition,new Vector3(.018f*sway,hip+.064f,0),blend);
            rig.torso.localRotation=Quaternion.Slerp(rig.torso.localRotation,Quaternion.Euler(lean,-(6+7*pace)*sway*travel.z,3*sway-6*travel.x),blend);
            rig.head.localRotation=Quaternion.Slerp(rig.head.localRotation,Quaternion.Euler(-lean*.78f,(5+6*pace)*sway*travel.z,-2*sway+4*travel.x),blend);
            for(int j=0;j<2;j++)
            {
                int k=2*slot+j,side=2*j-1;
                float t=Mathf.Repeat(cycle+j*.5f,1);
                float span=Mathf.Lerp(37,26,pace);
                float support=Mathf.Clamp(530/(speed*span),.14f,.39f);
                float reach=Mathf.Min(.265f,speed*.0005f*support*span);
                float u=Mathf.Clamp01((t-support)/(1-support));
                float lift=Mathf.Sin(u*Mathf.PI);
                float recover=lift*(1-u)*2;
                float stride=t<support ? reach*(1-2*t/support) :
                    Mathf.Lerp(-reach,reach,Mathf.SmoothStep(0,1,u))-.23f*drive*Mathf.Sin(2*Mathf.PI*u);
                // Limit the inside step to keep a defender's boots apart.
                float x=side*Mathf.Max(-.05f,.024f+.055f*lateral+side*stride*travel.x);
                float down=hip-.117f-lift*.09f-recover*.27f*drive;
                var angles=LegAngles(stride*travel.z,Mathf.Sqrt(down*down+x*x));
                var thigh=Quaternion.Euler(0,0,Mathf.Atan2(x,down)*Mathf.Rad2Deg)*Quaternion.Euler(angles.x,0,0);
                var knee=Quaternion.Euler(angles.y,0,0);
                // Roll off the toes during recovery, then flatten the sole on landing.
                var shoe=Quaternion.Euler(recover*(18+38*drive),side*(4+13*lateral),0);
                legs[k].localPosition=Vector3.Lerp(legs[k].localPosition,new Vector3(side*.101f,hip,0),blend);
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,thigh,blend);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,knee,blend);
                rig.boots[j].localRotation=Quaternion.Slerp(rig.boots[j].localRotation,Quaternion.Inverse(thigh*knee)*shoe,blend);
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,Quaternion.Euler(11-side*pump*(19+23*pace),-side*6-pump*9,side*(10+5*pace+18*lateral)),blend);
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,Quaternion.Euler(-48-27*pace-side*14*pump,0,-side*(5+5*pace)),blend);
            }
        }

        // Local directions and hip displacement measured from the strike frame.
        [System.Serializable]
        sealed class KickMotion
        {
            public int version=0;
            public float[] axes=null,approaches=null;

            public Vector3 Approach(bool penalty,float tick,int bone,int mirror)
            {
                float frame=Mathf.Clamp(tick+90,0,90);
                int index=Mathf.Min(89,(int)frame);
                int first=(((penalty ? 91 : 0)+index)*13+bone)*3;
                Vector3 Read(int n) => new Vector3(approaches[n]*mirror,approaches[n+1],approaches[n+2]);
                return Vector3.Lerp(Read(first),Read(first+39),frame-index);
            }

            public Vector3 Sample(int take,float tick,int bone,int mirror)
            {
                float frame=Mathf.Clamp(tick+14,0,44);
                int index=Mathf.Min(43,(int)frame);
                int first=((take*45+index)*8+bone)*3;
                Vector3 Axis(int n) => new Vector3(axes[n]*mirror,axes[n+1],axes[n+2]);
                return Vector3.Lerp(Axis(first),Axis(first+24),frame-index).normalized;
            }
        }
        readonly KickMotion kicks=JsonUtility.FromJson<KickMotion>(Resources.Load<TextAsset>("Match/KickMotion").text);

        public static int ApproachTicks(Restart restart) =>
            restart==Restart.Penalty ? 84 : restart==Restart.FreeKick ? 78 : 24;

        void ApproachPose(int slot,int foot,float tick,Restart restart,float amount=1)
        {
            if(tick>=-5 || amount<=0) return;
            int side=2*foot-1;
            bool penalty=restart==Restart.Penalty;
            Vector3 Axis(int bone) => kicks.Approach(penalty,tick,bone,side);
            var rig=rigs[slot];
            float blend=amount*Mathf.SmoothStep(0,1,(-tick-5)/8);
            var delta=Axis(12);
            // Translate the actor on the ground, leaving the shadow at grass height.
            players[slot].position+=players[slot].rotation*new Vector3(delta.x,0,delta.z)*blend;
            // Open play begins mid-stride in the source. Set both boots down while
            // the player aims, then join that stride over the first six frames.
            if(restart==Restart.None)
            {
                float ready=1-Mathf.SmoothStep(0,1,(tick+24)/6);
                for(int j=0;j<2 && ready>0;j++)
                {
                    int k=slot*2+j;
                    float z=j==foot ? -.18f : .15f;
                    var stance=LegAngles(z,.736f);
                    legs[k].localPosition=new Vector3((2*j-1)*.104f,.85f,0);
                    legs[k].localRotation=Quaternion.Euler(stance.x,0,(2*j-1)*5);
                    knees[k].localRotation=Quaternion.Euler(stance.y,0,0);
                    rig.boots[j].localRotation=Quaternion.Euler(-stance.x-stance.y,0,0);
                }
                blend*=1-ready;
            }
            var up=Axis(0);
            var chest=Quaternion.LookRotation(Vector3.Cross(Axis(1)*side,up),up);
            void Apply(Transform joint,Quaternion rotation) =>
                joint.localRotation=Quaternion.Slerp(joint.localRotation,rotation,blend);
            Apply(rig.torso,chest);
            Apply(rig.head,Quaternion.Inverse(chest)*Quaternion.Euler(13,0,0));
            float hip=.84f+delta.y*.9f;
            rig.torso.localPosition=Vector3.Lerp(rig.torso.localPosition,Vector3.up*(hip+.064f),blend);
            for(int j=0;j<2;j++)
            {
                int limb=j==0 ? 1-foot : foot;
                int k=slot*2+limb;
                var upper=Quaternion.FromToRotation(Vector3.down,Axis(2+j*2));
                var fore=Quaternion.FromToRotation(Vector3.down,Axis(3+j*2));
                Apply(arms[k],Quaternion.Inverse(chest)*upper);
                Apply(rig.forearms[limb],Quaternion.Inverse(upper)*fore);
                int link=j==0 ? 8 : 6;
                var thigh=Quaternion.FromToRotation(Vector3.down,Axis(link));
                var shin=Quaternion.FromToRotation(Vector3.down,Axis(link+1));
                var toe=Axis(10+j);
                // Source toe markers are below the ankle even with a flat boot.
                var shoe=Quaternion.LookRotation(toe,Vector3.up)*Quaternion.Euler(-20,0,0);
                float ankle=(thigh*new Vector3(0,-.379f,.008f)+shin*Vector3.down*.41f).y;
                float sole=Mathf.Min((shoe*new Vector3(0,-.099f,.2f)).y,
                    (shoe*new Vector3(0,-.099f,-.072f)).y);
                float y=Mathf.Max(hip,.012f-ankle-sole);
                legs[k].localPosition=Vector3.Lerp(legs[k].localPosition,new Vector3((limb*2-1)*.104f,y,0),blend);
                Apply(legs[k],thigh);
                Apply(knees[k],Quaternion.Inverse(thigh)*shin);
                Apply(rig.boots[limb],Quaternion.Inverse(shin)*shoe);
            }
        }

        void StrikePose(int slot,int foot,float tick,bool shot,ShotMethod style,int power,bool penalty=false)
        {
            int k=2*slot+foot,other=2*slot+1-foot,side=2*foot-1;
            var rig=rigs[slot];
            float force=shot ? Mathf.Lerp(.57f,1,power*.01f) : .49f;
            float open=!shot ? 34 : style==ShotMethod.Finesse ? 40 : style==ShotMethod.Trivela ? -24 : 0;
            float load=Mathf.SmoothStep(0,1,(tick+15)/8)*(1-Mathf.SmoothStep(0,1,(tick+7)/7));
            float swing=1-Mathf.Pow(1-Mathf.Clamp01(tick/10),2);
            float weight=1-Mathf.SmoothStep(0,1,(tick-9)/(shot ? 21 : 14));
            if(weight<=0) return;
            void Rotate(Transform joint,float pitch,float yaw,float roll) =>
                joint.localRotation=Quaternion.Slerp(joint.localRotation,Quaternion.Euler(pitch,yaw,roll),weight);
            float arc=force*(style==ShotMethod.Power && shot ? 1.08f : 1);
            float shift=Mathf.SmoothStep(0,1,(tick+14)/19);
            float hips=.85f-.038f*load+.027f*swing;
            float forward=.125f*shift;
            rig.torso.localPosition=Vector3.Lerp(rig.torso.localPosition,
                new Vector3(-side*.046f,hips+.064f,forward),weight);
            for(int j=0;j<2;j++)
            {
                var joint=legs[2*slot+j];
                joint.localPosition=Vector3.Lerp(joint.localPosition,
                    new Vector3((2*j-1)*.104f,hips,forward),weight);
            }
            // The plant ankle stays next to the ball while the hips move past it.
            var support=LegAngles(.215f-forward,hips-.115f);
            Rotate(legs[other],support.x,0,-side*3);
            Rotate(knees[other],support.y,0,0);
            Rotate(rig.boots[1-foot],-support.x-support.y,0,0);
            float gather=1-Mathf.SmoothStep(0,1,(tick+14)/8);
            Rotate(legs[k],-23+gather*15+load*45*arc-swing*57*arc,side*open*.3f,side*(4+swing*7));
            Rotate(knees[k],20+load*78*arc+swing*15,0,0);
            Rotate(rig.boots[foot],4+load*24+swing*17,side*open,side*open*.22f);
            // Side-foot delivery, open-play drive and two distinct penalty takes.
            int take=!shot ? 0 : penalty ? (style==ShotMethod.Power ? 3 : 2) : 1;
            Vector3 Axis(int bone) => kicks.Sample(take,tick,bone,side);
            var up=Axis(0);
            var right=Axis(1)*side;
            var chest=Quaternion.LookRotation(Vector3.Cross(right,up),up);
            float blend=weight*Mathf.SmoothStep(0,1,(tick+15)/(shot ? 6 : 5));
            void Apply(Transform joint,Quaternion rotation,float strength) =>
                joint.localRotation=Quaternion.Slerp(joint.localRotation,rotation,strength);
            Apply(rig.torso,chest,blend);
            // Eyes stay over the ball through contact and follow the strike after
            // the boot clears it. Preserve the recorded arm and plant trajectories.
            float follow=Mathf.SmoothStep(0,1,(tick-2)/(shot ? 10 : 7));
            Apply(rig.head,Quaternion.Inverse(chest)*Quaternion.Euler(
                14+4*load-15*follow,side*(open*.28f*follow-4*load),-side*3*load),blend);
            for(int j=0;j<2;j++)
            {
                int arm=j==0 ? 1-foot : foot;
                var upper=Quaternion.FromToRotation(Vector3.down,Axis(2+j*2));
                var fore=Quaternion.FromToRotation(Vector3.down,Axis(3+j*2));
                Apply(arms[2*slot+arm],Quaternion.Inverse(chest)*upper,blend);
                Apply(rig.forearms[arm],Quaternion.Inverse(upper)*fore,blend);
            }
            // Pin the instep to the gameplay ball at impact. Use the captured knee
            // and shin paths either side, keeping the support-foot solve above.
            float swingBlend=blend*Mathf.SmoothStep(0,1,Mathf.Abs(tick)/5f);
            var thigh=Quaternion.FromToRotation(Vector3.down,Axis(6));
            var shin=Quaternion.FromToRotation(Vector3.down,Axis(7));
            Apply(legs[k],thigh,swingBlend);
            Apply(knees[k],Quaternion.Inverse(thigh)*shin,swingBlend);

        }

        // Two bone reach. Keep the sleeve and forearm lengths fixed as the gloves converge.
        void Glove(int slot,int j,Vector3 point,float weight)
        {
            var arm=arms[slot*2+j];
            var elbow=rigs[slot].forearms[j];
            const float upper=.29f, lower=.33f;
            var line=point-arm.position;
            float span=Mathf.Clamp(line.magnitude,.08f,upper+lower-.001f);
            if(line.sqrMagnitude<.0001f || weight<=0) return;
            var axis=line.normalized;
            var bend=Vector3.ProjectOnPlane(Vector3.down+players[slot].right*(j==0 ? -.45f : .45f),axis).normalized;
            float along=(span*span+upper*upper-lower*lower)/(2*span);
            var joint=axis*along+bend*Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));
            arm.rotation=Quaternion.Slerp(arm.rotation,Quaternion.FromToRotation(-arm.up,joint)*arm.rotation,weight);
            elbow.rotation=Quaternion.Slerp(elbow.rotation,
                Quaternion.FromToRotation(-elbow.up,axis*span-joint)*elbow.rotation,weight);
        }

        void KeeperReach(int slot,FullMatch match)
        {
            var root=players[slot];
            var rig=rigs[slot];
            int index=Order[slot],facing=match.Direction(index/11);
            root.rotation=Quaternion.Euler(0,facing>0 ? 0 : 180,0);
            var local=root.InverseTransformPoint(ball.position);
            bool down=match.saveTick>0 && index==match.keeperIndex && match.recovery[index]>match.tick;
            float age=match.tick-match.saveTick;
            float ready=Mathf.SmoothStep(0,1,(match.flight-PassDrill.Reaction)/10f);
            float reach=down ? Mathf.SmoothStep(0,1,(match.recovery[index]-match.tick)/21f) :
                ready*Mathf.SmoothStep(0,1,(8-Mathf.Abs(local.z))/6.7f);
            float lateral=down ? match.saveOffset*.001f*facing : local.x;
            float high=Mathf.InverseLerp(.35f,2.1f,down ? match.saveHeight*.001f : local.y);
            float landing=down ? Mathf.SmoothStep(0,1,age/16f) : 0;
            float dive=reach*Mathf.SmoothStep(0,1,(Mathf.Abs(lateral)-.28f)/.76f);
            float side=Mathf.Sign(lateral);
            float lean=side*dive*Mathf.Lerp(72-38*high,83,landing);
            float hip=Mathf.Lerp(.8f,Mathf.Lerp(.43f+.69f*high,.215f,landing),dive);
            hip+=reach*(1-dive)*(.24f*high-.14f)*(1-landing);
            var pelvis=new Vector3(side*dive*.34f,hip,.08f*reach);
            var tilt=Quaternion.Euler(12-9*reach,0,-lean);
            rig.torso.localPosition=pelvis+tilt*Vector3.up*.06f;
            rig.torso.localRotation=tilt;
            rig.head.localRotation=Quaternion.Euler(-8-high*reach*14,12*reach*Mathf.Clamp(lateral,-1,1),lean*.35f);
            for(int j=0;j<2;j++)
            {
                int sign=j*2-1,k=slot*2+j;
                arms[k].localRotation=Quaternion.Euler(-27,0,sign*(32+reach*26));
                rig.forearms[j].localRotation=Quaternion.Euler(-38,0,0);
                var hand=new Vector3(lateral+sign*.105f,down ? match.saveHeight*.001f : local.y,.42f);
                if(down) hand=Vector3.Lerp(hand,new Vector3(side*1.19f,.28f,.23f+sign*.19f),landing*dive);
                Glove(slot,j,root.TransformPoint(hand),reach);
                legs[k].localPosition=pelvis+tilt*Vector3.right*(sign*.104f);
                var angles=LegAngles(-.04f,Mathf.Clamp(hip-.11f,.35f,.78f));
                float trail=side*dive*(84+(sign==side ? 8 : -9));
                legs[k].localRotation=Quaternion.Euler(Mathf.Lerp(angles.x,-12,dive),0,sign*13*(1-dive)-trail);
                knees[k].localRotation=Quaternion.Euler(Mathf.Lerp(angles.y,24,dive),0,0);
                rig.boots[j].localRotation=Quaternion.Euler((-angles.x-angles.y)*(1-dive),0,0);
            }
        }

        void BraceBlock(int slot,FullMatch match,int side,int height,float weight)
        {
            var root=players[slot];
            var rig=rigs[slot];
            int d=match.Direction(Order[slot]/11);
            root.rotation=Quaternion.Slerp(root.rotation,Quaternion.Euler(0,d>0 ? 0 : 180,0),weight);
            int foot=side*d>=0 ? 1 : 0;
            float low=1-Mathf.InverseLerp(450,1050,height);
            rig.torso.localRotation*=Quaternion.Euler(weight*(9-20*(1-low)),side*d*weight*24,side*d*weight*9);
            for(int j=0;j<2;j++)
            {
                int k=slot*2+j;
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,Quaternion.Euler(22,0,(j*2-1)*8),weight);
                if(j!=foot) continue;
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,
                    Quaternion.Euler(-15-40*low,0,(2*j-1)*(10+21*low)),weight);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(20,0,0),weight);
            }
        }

        void HeaderPose(int slot,float tick)
        {
            float fall=Mathf.Clamp01(tick/21);
            float hit=1-Mathf.SmoothStep(0,1,tick/17);
            var rig=rigs[slot];
            // The actor root and shadow remain on the pitch.
            float lift=.27f*(1-fall*fall);
            rig.torso.localPosition+=Vector3.up*lift;
            rig.head.localRotation=Quaternion.Euler(26*hit,0,0);
            rig.torso.localRotation*=Quaternion.Euler(18*hit,0,0);
            for(int j=0;j<2;j++)
            {
                int k=2*slot+j;
                legs[k].localPosition+=Vector3.up*lift;
                knees[k].localRotation*=Quaternion.Euler(hit*(j==0 ? 28 : 51),0,0);
                arms[k].localRotation*=Quaternion.Euler(14*hit,0,(2*j-1)*55*hit);
            }
        }

        Vector3 contactCamera;
        Quaternion contactRotation;
        float contactFov;
        public void RememberCamera()
        {
            contactCamera=camera.transform.position;
            contactRotation=camera.transform.rotation;
            contactFov=camera.fieldOfView;
        }

        public void ShowDrillOutcome(BreakState state,PlayResult result,float elapsed,bool reduced)
        {
            Show(state);
            bool shot=Contact?.Shot==ShotStage.Struck;
            bool stolen=result==PlayResult.Tackled || result==PlayResult.Intercepted;
            bearing.text=result switch {
                PlayResult.Saved=>"SAVED",
                PlayResult.Tackled=>"TACKLED",
                PlayResult.Intercepted=>shot ? "SHOT BLOCKED" : "PASS INTERCEPTED",
                _=>shot ? "OFF TARGET" : "OUT OF REACH"
            };
            if(Chase) Reaction(elapsed,stolen,1,shot);
            float ease=Mathf.SmoothStep(0,1,elapsed/.6f);
            if(stolen)
            {
                var winner=players[1];
                winner.position+=winner.forward*elapsed;
                RunCycle(1,63,state.ClockTicks+Mathf.RoundToInt(elapsed*18));
                ball.position=Vector3.Lerp(ball.position,winner.position+winner.forward*.48f+Vector3.up*.11f,ease);
            }
            if(result==PlayResult.Saved)
            {
                ball.position=Vector3.Lerp(ball.position,rigs[2].torso.position+players[2].forward*.32f,ease);
                for(int j=0;j<2;j++)
                    arms[4+j].localRotation=Quaternion.Slerp(arms[4+j].localRotation,Quaternion.Euler(-61,0,(2*j-1)*25),ease);
            }
            var line=ball.position+Vector3.up*.45f-contactCamera;
            if(!reduced && line.sqrMagnitude>.01f)
                camera.transform.rotation=Quaternion.Slerp(contactRotation,Quaternion.LookRotation(line),ease);
        }

        public static bool NearMiss(FullMatch frame,Setback kind)
        {
            if(Mathf.Abs(frame.y)<=52110) return false;
            int side=Mathf.Abs(frame.x);
            return kind==Setback.Wide && side>=3550 && side<=4050 && frame.height<2330 ||
                kind==Setback.Over && side<3550 && frame.height>=2330 && frame.height<=2830;
        }

        public void ShowSetback(FullMatch frame,Setback kind,int rival,float elapsed,bool reduced)
        {
            float t=reduced ? .34f : Mathf.Clamp01(elapsed);
            ShowFixture(frame,false,recoveryTicks:Mathf.RoundToInt(t*FullMatch.Hz));
            ballCue.style.display=UnityEngine.UIElements.DisplayStyle.None;
            float ease=Mathf.SmoothStep(0,1,t/.64f);
            float reach=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.72f));
            float settle=1-Mathf.SmoothStep(0,1,(t-.55f)/.45f);
            int slot=rival<0 ? -1 : System.Array.IndexOf(Order,rival);
            var origin=ball.position;
            var user=players[3];
            bool slipped=kind==Setback.MissedTackle || kind==Setback.Dispossessed || kind==Setback.HeavyTouch;
            bool missed=kind==Setback.Wide || kind==Setback.Over || kind==Setback.PassOut;
            bool save=kind==Setback.Save;
            bool clearance=kind==Setback.ReboundCleared;
            float side=slot<0 || user.InverseTransformPoint(players[slot].position).x>=0 ? 1 : -1;

            // Resolve the contact first, then let the player recover their balance.
            if(slot>=0 && kind!=Setback.Offside)
            {
                var opponent=players[slot];
                if(save)
                {
                    var chest=rigs[slot].torso.position+Vector3.up*.22f+opponent.forward*.28f;
                    ball.position=Vector3.Lerp(origin,chest,Mathf.SmoothStep(0,1,t/.42f));
                    for(int j=0;j<2;j++)
                    {
                        Glove(slot,j,ball.position+opponent.right*((2*j-1)*.11f),1);
                    }
                }
                else if(kind==Setback.Block)
                {
                    BraceBlock(slot,frame,origin.x>=opponent.position.x ? 1 : -1,frame.height,1-ease);
                    ball.position=Vector3.Lerp(origin,opponent.position+opponent.forward*.38f+Vector3.up*.11f,ease);
                }
                else
                {
                    bool beaten=kind==Setback.MissedTackle;
                    var a=frame.squad[rival];
                    var travel=new Vector3(a.vx,0,a.vy);
                    if(travel.sqrMagnitude<100) travel=opponent.forward*45;
                    if(!beaten)
                        travel=Vector3.Lerp(travel,(opponent.position-user.position).normalized*85,.7f);
                    var forward=travel.normalized;
                    if(beaten)
                    {
                        // Step across the trailing leg rather than running through the tackler.
                        float lane=Vector3.Dot(opponent.position-user.position,user.right)>=0 ? 1 : -1;
                        forward=(forward+user.right*lane*.82f).normalized;
                    }
                    // Let the defender secure the second ball before the camera returns overhead.
                    float stride=clearance ? Mathf.Max(0,t-.18f)*1.3f : t*(1.9f-.52f*t);
                    opponent.position+=forward*stride;
                    if(forward.sqrMagnitude>.1f)
                        opponent.rotation=Quaternion.Slerp(opponent.rotation,Quaternion.LookRotation(forward),ease);
                    RunCycle(slot,80,frame.tick+Mathf.RoundToInt(stride*12));
                    int foot=opponent.InverseTransformPoint(origin).x>0 ? 1 : 0;
                    int k=2*slot+foot;
                    if(!beaten)
                    {
                        legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,Quaternion.Euler(-37,0,(foot*2-1)*14),reach);
                        knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(19,0,0),reach);
                    }
                    var control=opponent.position+forward*.56f+Vector3.up*.11f;
                    control+=opponent.right*(foot==0 ? -.21f : .21f);
                    ball.position=Vector3.Lerp(origin,control,Mathf.SmoothStep(0,1,t/.31f))+
                        Vector3.up*.08f*Mathf.Abs(Mathf.Sin(t*8));
                }
            }
            else if(missed)
            {
                var line=new Vector3(frame.x-frame.originX,0,frame.y-frame.originY).normalized;
                ball.position+=line*(t*(3.8f-t));
                var p=ball.position;
                p.y=Mathf.Max(.11f,p.y-2.4f*t*t);
                ball.position=p;
            }
            ball.localRotation*=Quaternion.Euler(370*t,0,0);
            PlaceBallShade();
            Reaction(t,slipped,side,frame.shot);
            int partner=MatchSoundscape.Partner(frame);
            if(!reduced && !frame.Practice && partner>=0 && MatchSoundscape.Reply(frame,kind)!=null)
            {
                bool frustrated=MatchSoundscape.Rival(frame,partner) || kind==Setback.PassOut || kind==Setback.Interception;
                TeamGesture(System.Array.IndexOf(Order,partner),3,t,frustrated,false);
            }
            var focus=ball.position+Vector3.up*.55f;
            if(slipped) focus=Vector3.Lerp(focus,user.position+Vector3.up*.87f,.45f);
            float follow=reduced ? 0 : Mathf.SmoothStep(0,1,t/.46f);
            var from=contactCamera;
            if(save)
            {
                // See past the shooter's shoulders, even on a straight penalty.
                from+=(contactRotation*Vector3.right*2.2f+Vector3.up*.85f)*follow;
                focus=ball.position;
            }
            if(!reduced && NearMiss(frame,kind))
            {
                // Keep the recorded miss and the closest post or bar together in frame.
                var rim=new Vector3(Mathf.Clamp(frame.x,-3550,3550)*.001f,
                    Mathf.Clamp(frame.height*.001f,.11f,2.33f),Mathf.Sign(frame.y)*52.11f);
                float push=Mathf.SmoothStep(0,1,(t-.12f)/.6f);
                focus=Vector3.Lerp(focus,Vector3.Lerp(rim,ball.position,.35f),push);
                from=Vector3.Lerp(from,rim+new Vector3(-Mathf.Sign(frame.x)*3,1.45f,-Mathf.Sign(frame.y)*6),push);
            }
            var direction=focus-from;
            camera.fieldOfView=contactFov*(1-(save || clearance ? .25f : .09f)*follow*settle);
            camera.transform.SetPositionAndRotation(from,direction.sqrMagnitude<.01f ? contactRotation :
                Quaternion.Slerp(contactRotation,Quaternion.LookRotation(direction),follow));
        }

        void Reaction(float t,bool stumble,float side,bool shot)
        {
            float hit=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.84f));
            float drop=Mathf.SmoothStep(0,1,t/.55f);
            var rig=rigs[3];
            rig.torso.localRotation*=Quaternion.Euler((stumble ? 18 : 6)*hit,side*18*hit,side*(stumble ? 17 : 5)*hit);
            rig.torso.localPosition-=Vector3.up*(stumble ? .12f : .025f)*hit;
            rig.head.localRotation*=Quaternion.Euler(18*drop,-side*22*hit,0);
            for(int j=0;j<2;j++)
            {
                int k=6+j;
                float hand=2*j-1;
                var raise=Quaternion.Euler(shot ? -117 : stumble ? hand*side*36 : -32,0,hand*(stumble ? 72 : 42));
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,raise,hit);
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,
                    Quaternion.Euler(shot ? -95 : -48,0,-hand*12),hit);
                if(stumble && hand==side)
                {
                    legs[k].localRotation*=Quaternion.Euler(-26*hit,0,hand*12*hit);
                    knees[k].localRotation*=Quaternion.Euler(35*hit,0,0);
                }
            }
            AnimateFace(t,Expression.Frustration,drop);
        }

        // Correct the lower sole after the contact pose. Leave the swing leg free.
        void PlantSupport(int slot,int support)
        {
            var boot=rigs[slot].boots[support];
            float heel=boot.TransformPoint(new Vector3(0,-.099f,-.072f)).y;
            float toe=boot.TransformPoint(new Vector3(0,-.099f,.2f)).y;
            float shift=players[slot].position.y+.018f-Mathf.Min(heel,toe);
            legs[slot*2+support].localPosition+=Vector3.up*Mathf.Clamp(shift,-.105f,.08f);
        }

        void DuelFootwork(FullMatch match,int slot,int foot)
        {
            var runner=players[slot];
            var boots=rigs[slot].boots;
            int support=boots[0].position.y<boots[1].position.y ? 0 : 1;
            if(match.lastMove==MatchAction.Cushion) support=1-foot;
            PlantSupport(slot,support);
            for(int j=0;j<Order.Length;j++)
            {
                int index=Order[j];
                if(index<=11 || match.cards[index]>=2 || match.recovery[index]>match.tick) continue;
                var marker=players[j];
                var gap=runner.position-marker.position;
                if(match.MarkerCommitted && match.feintMarker==index)
                {
                    float response=Mathf.SmoothStep(0,1,(match.tick-match.controlStart-5)/5f)*
                        (1-Mathf.SmoothStep(0,1,(match.tick-match.feintUntil-5)/7f));
                    var body=rigs[j].torso;
                    float shift=match.feintRead==MarkerRead.Shift ?
                        marker.InverseTransformDirection(Vector3.right*match.shownLean).x*response : 0;
                    float step=match.feintRead==MarkerRead.Step ? response : 0;
                    body.localPosition+=new Vector3(.082f*shift,-.045f*response,.07f*step);
                    body.localRotation*=Quaternion.Euler(15*step,10*shift,-16*shift);
                    for(int leg=0;leg<2;leg++)
                    {
                        int k=2*j+leg;
                        float limbSide=leg*2-1;
                        arms[k].localRotation*=Quaternion.Euler(-14*step,0,limbSide*16*response-14*shift);
                        legs[k].localRotation*=Quaternion.Euler(-8*response,0,limbSide*5*response+7*shift);
                        knees[k].localRotation*=Quaternion.Euler(15*response,0,0);
                    }
                }
                if(gap.sqrMagnitude>2.1f*2.1f) continue;
                float weight=Mathf.SmoothStep(0,1,(2.1f-gap.magnitude)/1.45f);
                var line=marker.InverseTransformDirection(ball.position-marker.position);
                float reach=weight*Mathf.InverseLerp(1.18f,.58f,line.magnitude)*Mathf.InverseLerp(-.1f,.28f,line.z);
                int side=line.x>=0 ? 1 : -1;
                int lead=side>0 ? 1 : 0;
                var rig=rigs[j];
                rig.torso.localPosition-=Vector3.up*(.058f*weight);
                rig.torso.localRotation*=Quaternion.Euler(7*weight,side*15*reach,side*8*reach);
                for(int k=0;k<2;k++)
                {
                    int limb=j*2+k;
                    float poke=k==lead ? reach : 0;
                    legs[limb].localRotation*=Quaternion.Euler(-12*weight-21*poke,0,(2*k-1)*8*weight);
                    knees[limb].localRotation*=Quaternion.Euler(23*(weight-poke),0,0);
                    arms[limb].localRotation*=Quaternion.Euler(0,0,(2*k-1)*18*weight);
                }
                int plant=rig.boots[0].position.y<rig.boots[1].position.y ? 0 : 1;
                PlantSupport(j,reach>.35f ? 1-lead : plant);
            }
        }

        void TechniquePose(FullMatch match,int slot,int foot)
        {
            float phase=Mathf.Clamp01((match.tick-match.controlStart)/(float)Mathf.Max(1,match.feintUntil-match.controlStart));
            bool step=match.dribbleMove==DribbleMove.Stepover;
            bool stop=match.dribbleMove==DribbleMove.StopGo;
            float lift=Mathf.Sin(phase*Mathf.PI);
            float weight=stop ? Mathf.SmoothStep(0,1,phase*4)*(1-Mathf.SmoothStep(0,1,(phase-.72f)*4)) : lift;
            int side=2*foot-1;
            int k=slot*2+foot;
            var rig=rigs[slot];
            float sweep=step ? -Mathf.Cos(phase*Mathf.PI)*side : 0;
            float reach=step ? .38f : stop ? .21f : .27f;
            var angles=LegAngles(reach,.73f-(step ? .26f : stop ? .22f : .09f)*weight);
            legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,
                Quaternion.Euler(angles.x,0,22*sweep),weight);
            knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(angles.y,0,0),weight);
            rig.boots[foot].localRotation=Quaternion.Slerp(rig.boots[foot].localRotation,
                Quaternion.Euler(-angles.x-angles.y,step ? 24*sweep : stop ? 0 : side*48,0),weight);
            rig.torso.localPosition+=new Vector3(-side*.065f,-.055f,0)*weight;
            rig.torso.localRotation*=Quaternion.Euler((stop ? -12 : 8)*weight,sweep*18*weight,0);
            arms[2*slot+1-foot].localRotation*=Quaternion.Euler(0,0,-side*30*weight);
        }

        void BraceShoulder(int slot,Vector3 normal,float weight)
        {
            var rig=rigs[slot];
            var local=players[slot].InverseTransformDirection(normal);
            // Compress the shoulder on the contact side, bend the elbow and
            // counterbalance with the free arm. Leave the planted legs alone.
            float load=weight*Mathf.Abs(local.x);
            int near=local.x>0 ? 1 : 0;
            float sign=2*near-1;
            rig.torso.localPosition-=new Vector3(.024f*local.x,.022f,.018f*local.z)*weight;
            rig.torso.localRotation*=Quaternion.Euler((6-4*local.z)*weight,sign*9*load,-sign*7*load);
            arms[2*slot+near].localRotation*=Quaternion.Euler(14*load,0,-sign*11*load);
            rig.forearms[near].localRotation*=Quaternion.Euler(-20*load,-sign*12*load,0);
            arms[2*slot+1-near].localRotation*=Quaternion.Euler(-9*load,0,-sign*22*load);
        }

        void ControlPose(FullMatch match,int slot,int foot)
        {
            int age=match.tick-match.controlStart;
            var rig=rigs[slot];
            var runner=match.squad[FullMatch.User];
            var root=players[slot];
            var travel=root.InverseTransformDirection(new Vector3(runner.vx,0,runner.vy));
            float lean=Mathf.Clamp(travel.x/90f,-1,1);
            rig.torso.localRotation*=Quaternion.Euler(0,lean*16,-lean*13);
            rig.head.localRotation*=Quaternion.Euler(0,lean*10,0);
            // Only the nearest active marker can load the carrier's shoulder.
            // Calculate both responses in local space, even for opposite facings.
            int marker=-1;
            float distance=2.4f;
            for(int j=0;j<Order.Length;j++)
            {
                int index=Order[j];
                if(index<=11 || match.cards[index]>=2 || match.recovery[index]>match.tick) continue;
                float gap=Vector3.Distance(players[j].position,root.position);
                if(gap<distance) { distance=gap; marker=j; }
            }
            if(marker>=0 && distance<.85f)
            {
                var normal=(players[marker].position-root.position).normalized;
                float contact=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.85f,.53f,distance));
                BraceShoulder(slot,normal,contact);
                BraceShoulder(marker,-normal,contact);
            }
            if(match.ShowingFeint && match.dribbleMove!=DribbleMove.BodyFeint)
            {
                TechniquePose(match,slot,foot);
                return;
            }
            if(match.shield)
            {
                float brace=Mathf.SmoothStep(0,1,age/7f);
                float pressure=brace*Mathf.InverseLerp(2.4f,.65f,distance);
                int arm=marker>=0 && players[slot].InverseTransformPoint(players[marker].position).x>0 ? 1 : 0;
                int side=2*arm-1;
                rig.torso.localRotation*=Quaternion.Euler(9*brace,side*28*pressure,-side*10*pressure);
                rig.torso.localPosition-=Vector3.up*.055f*brace;
                arms[2*slot+arm].localRotation*=Quaternion.Euler(27*pressure,0,side*49*pressure);
                rig.forearms[arm].localRotation*=Quaternion.Euler(-24*pressure,0,0);
                for(int j=0;j<2;j++)
                {
                    int limb=slot*2+j;
                    legs[limb].localRotation*=Quaternion.Euler(-11*brace,0,(2*j-1)*9*brace);
                    knees[limb].localRotation*=Quaternion.Euler(21*brace,0,0);
                }
                if(marker>=0) rigs[marker].torso.localRotation*=Quaternion.Euler(12*pressure,0,side*6*pressure);
                return;
            }
            bool trap=match.lastMove==MatchAction.Cushion;
            if(!trap && match.lastMove!=MatchAction.Carry) return;
            float weight=trap ? Mathf.Sin(Mathf.PI*Mathf.Clamp01(age/15f))
                : Mathf.SmoothStep(0,1,1-Mathf.Min(age%20,20-age%20)/5f);
            int k=2*slot+foot;
            legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,Quaternion.Euler(-32,0,0),weight);
            knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(trap ? 38 : 16,0,0),weight);
            rig.boots[foot].localRotation=Quaternion.Slerp(rig.boots[foot].localRotation,
                Quaternion.Euler(trap ? -12 : 16,(2*foot-1)*(trap ? 38 : 9),0),weight);
        }

        void SlidePose(FullMatch match,int recoveryTicks)
        {
            var s=match.slideV1;
            int slot=System.Array.IndexOf(Order,s.slot);
            if(slot<0) return;
            var rig=rigs[slot];
            float age=match.tick+recoveryTicks-s.plant;
            float restore=match.Sliding ? 1 : 1-Mathf.SmoothStep(0,1,(match.tick+recoveryTicks-s.finish-6)/19f);
            float plant=Mathf.SmoothStep(0,1,(age+14)/12f)*restore;
            float slide=Mathf.SmoothStep(0,1,(age+4)/9f)*restore;
            float load=plant*(1-slide);
            int lead=s.slot==FullMatch.User ? match.challengeFoot : match.squad[s.slot].foot=="L" ? 0 : 1;
            float side=lead*2-1;
            var root=players[slot];
            var line=new Vector3(s.dx,0,s.dy);
            if(line.sqrMagnitude>1)
                root.rotation=Quaternion.Slerp(root.rotation,Quaternion.LookRotation(line),restore);
            root.position-=Vector3.up*(.135f*load+.61f*slide);
            rig.torso.localRotation=Quaternion.Slerp(rig.torso.localRotation,
                Quaternion.Euler(25-59*slide,side*24,side*28*slide),plant);
            rig.head.localRotation*=Quaternion.Euler(16*slide,-side*12*plant,0);
            for(int j=0;j<2;j++)
            {
                bool extend=j==lead;
                float sign=j*2-1;
                int k=2*slot+j;
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,
                    Quaternion.Euler(-36-(extend ? 47 : 79)*slide,sign*11,sign*(7+13*slide)),plant);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,
                    Quaternion.Euler(Mathf.Lerp(64,extend ? 6 : 97,slide),0,0),plant);
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,
                    Quaternion.Euler(extend ? -45 : 37,0,sign*(extend ? 62 : 31)),plant);
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,
                    Quaternion.Euler(extend ? -45 : -17,0,0),plant);
            }
            if(match.CuttingAcross)
            {
                float sweep=Mathf.Sin(Mathf.PI*(match.tick-s.chop+1)/14f);
                int boot=s.side>0 ? 0 : 1;
                int k=6+boot;
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,
                    Quaternion.Euler(-38,0,(boot==0 ? 1 : -1)*34),sweep);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(52,0,0),sweep);
                rigs[3].torso.localRotation*=Quaternion.Euler(15*sweep,0,(boot==0 ? -1 : 1)*24*sweep);
                arms[7-boot].localRotation*=Quaternion.Euler(0,0,(boot==0 ? 1 : -1)*54*sweep);
            }
        }

        void ChallengePose(FullMatch match,int recoveryTicks)
        {
            if(match.SlideVisible) { SlidePose(match,recoveryTicks); return; }
            int tick=match.tick-match.challengeStart+recoveryTicks;
            if(match.lastMove!=MatchAction.Tackle || tick<0 || tick>=32 || !match.OnPitch) return;
            // Extend first, then fold the trailing knee under the hips while
            // the shoulders finish their turn. Both envelopes settle by tick 31.
            float reach=Mathf.SmoothStep(0,1,(tick+1)/7f)*(1-Mathf.SmoothStep(0,1,(tick-8)/16f));
            float gather=Mathf.SmoothStep(0,1,(tick-8)/8f)*(1-Mathf.SmoothStep(0,1,(tick-16)/15f));
            int foot=match.challengeFoot;
            int side=2*foot-1;
            int k=6+foot;
            legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,Quaternion.Euler(-46,0,side*15),reach);
            knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(8,0,0),reach);
            rigs[3].torso.localRotation*=Quaternion.Euler(19*reach,side*15*reach,side*9*reach);
            rigs[3].torso.localPosition-=Vector3.up*.09f*reach;
            arms[7-foot].localRotation*=Quaternion.Euler(-18*reach,0,-side*49*reach);
            rigs[3].torso.localPosition-=Vector3.right*(side*.068f*reach);
            legs[7-foot].localRotation=Quaternion.Slerp(legs[7-foot].localRotation,Quaternion.Euler(-31,0,-side*8),reach);
            knees[7-foot].localRotation=Quaternion.Slerp(knees[7-foot].localRotation,Quaternion.Euler(59,0,0),reach);
            knees[k].localRotation*=Quaternion.Euler(32*gather,0,0);
            legs[k].localRotation*=Quaternion.Euler(-17*gather,0,0);
            rigs[3].boots[foot].localRotation*=Quaternion.Euler(-13*reach+9*gather,side*16*reach,0);
            rigs[3].torso.localRotation*=Quaternion.Euler(6*gather,-side*13*gather,-side*5*gather);
            arms[k].localRotation*=Quaternion.Euler(25*reach-21*gather,0,side*19*gather);
            rigs[3].forearms[foot].localRotation*=Quaternion.Euler(-26*gather,0,0);
            int victim=System.Array.IndexOf(Order,match.challengeVictim);
            if(victim<0 || !match.poked || match.recovery[match.challengeVictim]<=match.tick) return;
            float remaining=match.recovery[match.challengeVictim]-match.tick-recoveryTicks;
            float stumble=Mathf.SmoothStep(0,1,tick/10f)*Mathf.SmoothStep(0,1,remaining/9f)
                *(1-Mathf.SmoothStep(0,1,(tick-13)/18f));
            rigs[victim].torso.localPosition-=Vector3.up*(.054f*stumble);
            rigs[victim].head.localRotation*=Quaternion.Euler(-11*stumble,-side*12*stumble,0);
            rigs[victim].torso.localRotation*=Quaternion.Euler(23*stumble,0,side*14*stumble);
            arms[2*victim].localRotation*=Quaternion.Euler(0,0,-43*stumble);
            arms[2*victim+1].localRotation*=Quaternion.Euler(0,0,54*stumble);
        }

        internal static readonly string[] Celebrations={
            "Double pump","Wings","Knee slide","Skyward","Jump punch","Salute","Side shuffle","Take a bow"
        };

        // Blend over the running pose, keeping the feet and the ball where the simulation put them.
        void TeamGesture(int slot,int focus,float time,bool frustrated,bool goal)
        {
            if(slot<0 || focus<0) return;
            float blend=Mathf.SmoothStep(0,1,(time-.12f)/.32f)*
                (1-Mathf.SmoothStep(0,1,(time-(goal ? 1.48f : .73f))/.3f));
            if(blend<=0) return;
            var rig=rigs[slot];
            var local=players[slot].InverseTransformPoint(players[focus].position);
            float turn=Mathf.Clamp(Mathf.Atan2(local.x,local.z)*Mathf.Rad2Deg,-48,48);
            float beat=Mathf.Sin(time*15+slot);
            rig.head.localRotation*=Quaternion.Euler((frustrated ? 12 : beat*5)*blend,turn*blend,0);
            rig.torso.localRotation*=Quaternion.Euler((goal ? -9 : 5)*blend,turn*.4f*blend,0);
            for(int j=0;j<2;j++)
            {
                float sign=2*j-1;
                float lift=goal ? -148+beat*11 : frustrated ? -42 : -74;
                float spread=frustrated ? 65 : goal ? 32 : 16;
                int k=slot*2+j;
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,Quaternion.Euler(lift,0,sign*spread),blend);
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,
                    Quaternion.Euler(goal ? -40 : -55,0,sign*(frustrated ? 12 : -20)),blend);
            }
            AnimateFace(time,frustrated ? Expression.Frustration : goal ? Expression.Smile : Expression.Focus,blend,slot);
        }

        void Celebrate(int slot,int tick,int move)
        {
            float Ease(float start,float length) => Mathf.SmoothStep(0,1,(tick-start)/length);
            float rise=Ease(0,20);
            float beat=Mathf.Sin(tick*.19f)*rise;
            float wave=Mathf.Sin(tick*.1f)*rise;
            var rig=rigs[slot];
            float pitch=0,yaw=0,bank=0,nod=0,height=0,shift=0,step=0,bend=0;
            float jump=0,slide=0;
            switch(move)
            {
                case 0: pitch=-9*rise; yaw=14*beat; nod=-9*rise; break;
                case 1: bank=16*wave; pitch=14*rise; nod=-pitch; step=beat; break;
                case 2:
                    slide=Ease(5,24);
                    height=-.425f*slide;
                    pitch=(-30+12*Ease(36,42))*slide;
                    nod=8*slide;
                    players[slot].position+=players[slot].forward*(1.25f*Ease(0,64));
                    break;
                case 3: pitch=-9*rise; nod=-27*rise; yaw=7*wave; break;
                case 4:
                    float u=Mathf.Clamp01((tick-16)/36f);
                    jump=4*u*(1-u);
                    bend=Ease(0,12)-Ease(12,6)+Ease(47,8)-Ease(55,14);
                    height=.38f*jump-.115f*bend;
                    pitch=24*bend-14*jump; yaw=22*jump; break;
                case 5: yaw=-16*rise; nod=9*Ease(36,10)-9*Ease(46,12); break;
                case 6:
                    shift=.15f*wave; step=wave; bank=-12*wave; yaw=23*wave;
                    bend=Mathf.Abs(wave)*.6f; height=-.05f*bend; break;
                case 7:
                    pitch=65*(Ease(20,26)-Ease(78,30)); nod=pitch*.24f; break;
            }
            rig.torso.localPosition=new Vector3(shift,.951f+height,0);
            rig.torso.localRotation=Quaternion.Euler(pitch,yaw,bank);
            rig.head.localRotation=Quaternion.Euler(nod,-yaw*.5f,-bank*.55f);
            for(int j=0;j<2;j++)
            {
                int side=j*2-1,k=slot*2+j;
                float stride=step*side;
                legs[k].localPosition=new Vector3(side*.104f+shift,.9f+height,0);
                float thigh=-8*(1-slide)-31*bend-31*stride-jump*(j==0 ? 52 : 10);
                float knee=16+76*slide+62*bend+34*Mathf.Abs(stride)+jump*66;
                legs[k].localRotation=Quaternion.Euler(thigh,0,side*6-shift*60);
                knees[k].localRotation=Quaternion.Euler(knee,0,0);
                rig.boots[j].localRotation=Quaternion.Euler(Mathf.Clamp(-thigh-knee,-25,25)*(1-slide),0,0);
                float reach=0,spread=15,elbow=-18,fold=0;
                switch(move)
                {
                    case 0: spread=133+side*beat*20; elbow=-40-21*beat*side; break;
                    case 1: spread=94+wave*4; reach=16; elbow=-6; break;
                    case 2: spread=72+slide*47; reach=-18; elbow=-24; break;
                    case 3: spread=163; reach=-17; elbow=-12; break;
                    case 4: spread=j==1 ? 85+jump*86 : 39; elbow=j==1 ? -64+55*jump : -63; break;
                    case 5:
                        if(j==1)
                        {
                            // Aim the elbow out and up, then reach back towards the brow in chest space.
                            var upper=Quaternion.FromToRotation(Vector3.down,new Vector3(.21f,.15f,.125f));
                            var lower=Quaternion.FromToRotation(Vector3.down,new Vector3(-.29f,.145f,.035f));
                            arms[k].localRotation=Quaternion.Slerp(Quaternion.Euler(0,0,15),upper,rise);
                            rig.forearms[j].localRotation=Quaternion.Slerp(Quaternion.Euler(-18,0,0),
                                Quaternion.Inverse(upper)*lower,rise);
                            continue;
                        }
                        break;
                    case 6: spread=62+side*wave*44; reach=-43; elbow=-63; break;
                    case 7: reach=j==0 ? -36 : 36; spread=j==0 ? 21 : 47;
                        if(j==0) { fold=-89; elbow=-22; } break;
                }
                arms[k].localRotation=Quaternion.Euler(reach*rise,0,side*Mathf.Lerp(15,spread,rise));
                rig.forearms[j].localRotation=Quaternion.Euler(Mathf.Lerp(-18,elbow,rise),0,fold*rise);
            }
        }
    }
}
