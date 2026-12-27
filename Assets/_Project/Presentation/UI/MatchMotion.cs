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
        void RunCycle(int slot,float speed,int tick)
        {
            var rig=rigs[slot];
            float pace=Mathf.Clamp01(speed/128);
            float cycle=Mathf.Repeat(tick/Mathf.Lerp(37,26,pace)+slot*.317f,1);
            float lean=Mathf.Lerp(8,18,pace);
            float hip=.835f-.029f*Mathf.Sin(4*Mathf.PI*cycle-.6f);
            float sway=Mathf.Cos(cycle*2*Mathf.PI);
            rig.torso.localPosition=new Vector3(.018f*sway,hip+.064f,0);
            rig.torso.localRotation=Quaternion.Euler(lean,-13*sway,3*sway);
            rig.head.localRotation=Quaternion.Euler(-lean*.68f,9*sway,-2*sway);
            for(int j=0;j<2;j++)
            {
                int k=2*slot+j,side=2*j-1;
                float t=Mathf.Repeat(cycle+j*.5f,1);
                float span=Mathf.Lerp(37,26,pace);
                float support=Mathf.Clamp(530/(speed*span),.14f,.39f);
                float reach=speed*.0005f*support*span;
                float u=Mathf.Clamp01((t-support)/(1-support));
                float lift=Mathf.Sin(u*Mathf.PI);
                float recover=lift*(1-u)*2;
                float z=t<support ? reach-speed*.001f*span*t :
                    Mathf.Lerp(-reach,reach,Mathf.SmoothStep(0,1,u))-.26f*pace*Mathf.Sin(2*Mathf.PI*u);
                var angles=LegAngles(z,hip-.113f-lift*.09f-recover*.29f*pace);
                legs[k].localPosition=new Vector3(side*.101f,hip,0);
                legs[k].localRotation=Quaternion.Euler(angles.x,0,side*2);
                knees[k].localRotation=Quaternion.Euler(angles.y,0,0);
                rig.boots[j].localRotation=Quaternion.Euler(Mathf.Clamp(56*recover-angles.x-angles.y,-50,32),0,0);
                arms[k].localRotation=Quaternion.Euler(9-side*sway*(25+23*pace),side*8,side*13);
                rig.forearms[j].localRotation=Quaternion.Euler(-68-19*pace+side*12*sway,0,0);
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
            Apply(rig.head,Quaternion.Inverse(chest)*Quaternion.Euler(12-10*swing,0,0),blend);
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

        void KeeperReach(int slot,FullMatch match)
        {
            var root=players[slot];
            var rig=rigs[slot];
            int facing=match.Direction(Order[slot]/11);
            root.rotation=Quaternion.Euler(0,facing>0 ? 0 : 180,0);
            var local=root.InverseTransformPoint(ball.position);
            bool recovering=!match.shot;
            float ready=Mathf.SmoothStep(0,1,(match.flight-PassDrill.Reaction)/8f);
            float reach=recovering ? Mathf.SmoothStep(0,1,(match.recovery[match.keeperIndex]-match.tick)/25f) :
                ready*Mathf.SmoothStep(0,1,(6-Mathf.Abs(local.z))/5);
            float lateral=recovering ? match.keeperSide*facing : Mathf.Clamp(local.x,-1,1);
            float high=recovering ? 0 : Mathf.Clamp01((local.y-.8f)/1.4f);
            float dive=reach*Mathf.Abs(lateral);
            float sink=.09f+(.22f-.32f*high)*dive;
            float offset=lateral*.18f*reach;
            rig.torso.localPosition=new Vector3(offset,.951f-sink,0);
            rig.torso.localRotation=Quaternion.Euler(16-18*reach,0,-lateral*reach*52);
            rig.head.localRotation=Quaternion.Euler(-8-high*14,12*lateral,18*reach*lateral);
            for(int j=0;j<2;j++)
            {
                int side=j*2-1,k=slot*2+j;
                float leading=Mathf.Clamp01(side*lateral);
                float spread=34+reach*(35+high*67+leading*18);
                arms[k].localRotation=Quaternion.Euler(-29-reach*24,0,side*spread);
                rig.forearms[j].localRotation=Quaternion.Euler(-42+38*reach,0,0);
                legs[k].localPosition=new Vector3(side*.104f+offset,.89f-sink,0);
                var angles=LegAngles(-.04f,.75f-sink);
                legs[k].localRotation=Quaternion.Euler(angles.x,0,side*(15+13*dive));
                knees[k].localRotation=Quaternion.Euler(angles.y,0,0);
                rig.boots[j].localRotation=Quaternion.Euler(-angles.x-angles.y,0,0);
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

        void ChallengePose(FullMatch match)
        {
            int tick=match.tick-match.challengeStart;
            if(match.lastMove!=MatchAction.Tackle || tick<0 || tick>=32 || !match.OnPitch) return;
            float reach=Mathf.SmoothStep(0,1,(tick+1)/7f)*(1-Mathf.SmoothStep(0,1,(tick-8)/23f));
            int foot=players[3].InverseTransformPoint(ball.position).x>=0 ? 1 : 0;
            int side=2*foot-1;
            int k=6+foot;
            legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,Quaternion.Euler(-46,0,side*15),reach);
            knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(8,0,0),reach);
            rigs[3].torso.localRotation*=Quaternion.Euler(19*reach,side*15*reach,side*9*reach);
            rigs[3].torso.localPosition-=Vector3.up*.09f*reach;
            arms[7-foot].localRotation*=Quaternion.Euler(0,0,-side*49*reach);
        }

        internal static readonly string[] Celebrations={
            "Double pump","Wings","Knee slide","Skyward","Jump punch","Salute","Side shuffle","Take a bow"
        };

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
