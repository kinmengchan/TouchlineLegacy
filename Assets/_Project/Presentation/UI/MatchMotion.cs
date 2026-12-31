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
            // Lowest pelvis at mid-support, highest between contacts. Match
            // the integer cadence used by FullMatch.AdvanceStride.
            float span=37-11*Mathf.Min(128,(int)speed)/128;
            float support=Mathf.Clamp(530/(Mathf.Max(speed,32)*span),.14f,.39f);
            float hip=.847f-(.016f+.019f*pace)*Mathf.Cos(4*Mathf.PI*(cycle-support*.5f));
            float sway=Mathf.Cos(cycle*2*Mathf.PI);
            // The hands trail shoulder rotation slightly. Keep the support
            // foot and heel recovery on the existing distance-based phase.
            float pump=Mathf.Cos(cycle*2*Mathf.PI+.22f)*travel.z;
            float elbowBeat=Mathf.Cos(cycle*2*Mathf.PI-.23f)*travel.z;
            rig.torso.localPosition=Vector3.Lerp(rig.torso.localPosition,new Vector3(.018f*sway,hip+.064f,0),blend);
            rig.torso.localRotation=Quaternion.Slerp(rig.torso.localRotation,Quaternion.Euler(lean,-(6+7*pace)*sway*travel.z,3*sway-6*travel.x),blend);
            rig.head.localRotation=Quaternion.Slerp(rig.head.localRotation,Quaternion.Euler(-lean*.78f,(5+6*pace)*sway*travel.z,-2*sway+4*travel.x),blend);
            for(int j=0;j<2;j++)
            {
                int k=2*slot+j,side=2*j-1;
                float t=Mathf.Repeat(cycle+j*.5f,1);
                float reach=Mathf.Min(.265f,speed*.0005f*support*span);
                float u=Mathf.Clamp01((t-support)/(1-support));
                float lift=Mathf.Sin(u*Mathf.PI);
                // Fold the heel early, then carry the knee through before
                // extending for touchdown. Match horizontal velocity at both ends.
                float recover=lift*(1-u)*2;
                float sweep=reach*(1-support)/support;
                float braking=u*(1-u)*(2*u-1);
                float swing=reach*(2*Mathf.SmoothStep(0,1,u)-1)+2*sweep*braking;
                float stride=t<support ? reach*(1-2*t/support) :
                    swing-.14f*drive*lift*lift*(1-u);
                // Pivot the ankle around the toe before the leg starts to recover.
                // Backpedalling and shuffling retain their flat-footed contact.
                float toeOff=Mathf.SmoothStep(0,1,(t/support-.42f)/.58f)*
                    (1-Mathf.SmoothStep(0,1,u/.32f))*Mathf.Max(0,travel.z);
                float roll=toeOff*(11+15*pace);
                float sin=Mathf.Sin(roll*Mathf.Deg2Rad),arc=1-Mathf.Cos(roll*Mathf.Deg2Rad);
                stride+=(.099f*sin+.2f*arc)*travel.z;
                // Limit the inside step to keep a defender's boots apart.
                float x=side*Mathf.Max(-.05f,.024f+.055f*lateral+side*stride*travel.x);
                float down=hip-.117f-lift*(.06f+.06f*pace)-recover*.245f*drive-(.2f*sin-.099f*arc);
                // Prevent a nearly straight leg from popping at full extension.
                down=Mathf.Min(down,Mathf.Sqrt(Mathf.Max(.01f,.775f*.775f-x*x-stride*stride*travel.z*travel.z)));
                var angles=LegAngles(stride*travel.z,Mathf.Sqrt(down*down+x*x));
                var thigh=Quaternion.Euler(0,0,Mathf.Atan2(x,down)*Mathf.Rad2Deg)*Quaternion.Euler(angles.x,0,0);
                var knee=Quaternion.Euler(angles.y,0,0);
                // Roll off the toes during recovery, then flatten the sole on landing.
                var shoe=Quaternion.Euler(roll+recover*(18+38*drive),side*(4+13*lateral),0);
                legs[k].localPosition=Vector3.Lerp(legs[k].localPosition,new Vector3(side*.101f,hip,0),blend);
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,thigh,blend);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,knee,blend);
                rig.boots[j].localRotation=Quaternion.Slerp(rig.boots[j].localRotation,Quaternion.Inverse(thigh*knee)*shoe,blend);
                // Turn the shoulder inward on the forward drive. Keep elbow
                // flexion on its hinge even at the rear of the swing.
                float lead=side*pump;
                var shoulder=Quaternion.Euler(8-lead*(21+25*pace),-side*(8+9*lead),side*(8+4*pace+18*lateral));
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,shoulder,blend);
                float bend=57+22*pace+side*15*elbowBeat;
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,Quaternion.Euler(-bend,0,0),blend);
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

        // Share the same shot-space targets across the approach/strike blend.
        static Quaternion ShotChest(Quaternion recorded,int side,float tick)
        {
            float load=Mathf.SmoothStep(0,1,(tick+22)/10)*(1-Mathf.SmoothStep(0,1,(tick+5)/15));
            float turn=Mathf.SmoothStep(0,1,(tick+10)/13);
            return Quaternion.Slerp(recorded,Quaternion.Euler(16+5*turn,side*(-17+37*turn),side*11),load);
        }

        static void Backswing(int side,float tick,ref Quaternion thigh,ref Quaternion shin)
        {
            float lift=Mathf.SmoothStep(0,1,(tick+15)/8)*(1-Mathf.SmoothStep(0,1,(tick+7)/6));
            if(lift<=0) return;
            // Carry the shin behind the knee in the same tilted plane.
            var raised=Quaternion.Euler(0,-side*21,side*29)*Quaternion.Euler(21,0,0);
            thigh=Quaternion.Slerp(thigh,raised,lift);
            shin=Quaternion.Slerp(shin,raised*Quaternion.Euler(89,0,0),lift);
        }

        // Open the arm opposite the kicking leg before the support boot
        // lands. The other elbow trails the hip, then drives through contact.
        static void LoadArms(int side,bool support,bool penalty,float tick,ref Quaternion upper,ref Quaternion fore)
        {
            // Roll the shoulder to orient the elbow crease. Flex only around
            // local X so the forearm cannot swivel while the sleeve opens.
            float active=Mathf.SmoothStep(0,1,(tick+53)/12)*(1-Mathf.SmoothStep(0,1,(tick-6)/12));
            if(active<=0) return;
            float pump=Mathf.SmoothStep(0,1,(tick+47)/16);
            float open=Mathf.SmoothStep(0,1,(tick+26)/16);
            float lane=support ? -side : side;
            float drive=support ? 2*pump-1 : 1-2*pump;
            float across=Mathf.SmoothStep(0,1,(tick+7)/15);
            float trail=Mathf.SmoothStep(0,1,(tick+5)/15);
            // On the final bound the kicking-side hand is still in front.
            // Sweep it back as the opposite arm extends over the plant.
            float wind=Mathf.SmoothStep(0,1,(tick+16)/10);
            var reach=support
                ? new Vector3(lane*(1-.89f*across),.38f-1.03f*across,-.38f+1.32f*across)
                : new Vector3(lane*(.39f+.47f*wind-.5f*trail),-.64f+.17f*wind-.33f*trail,
                    .38f-.97f*wind+1.05f*trail);
            var elbow=Vector3.Lerp(new Vector3(lane*.28f,-.87f,drive*.43f),reach,open);
            float roll=Mathf.Lerp(18,support ? -6+55*across : 10+12*trail,open);
            float flex=support ? (penalty ? 17 : 14)+34*across : 33-14*wind+40*trail;
            // Extend through the plant, then return to the existing contact pose.
            if(support)
                flex-=(penalty ? 5f : 6f)*(1-Mathf.SmoothStep(0,1,(tick+6)/6));
            float bend=Mathf.Lerp(72+8*drive,flex,Mathf.SmoothStep(0,1,(tick+27)/17));
            var shoulder=Quaternion.FromToRotation(Vector3.down,elbow)*Quaternion.Euler(0,-lane*roll,0);
            var local=Quaternion.Inverse(upper)*fore;
            upper=Quaternion.Slerp(upper,shoulder,active);
            fore=upper*Quaternion.Slerp(local,Quaternion.Euler(-bend,0,0),active);
        }

        void ApproachPose(int slot,int foot,float tick,Restart restart,float amount=1)
        {
            if(tick>=-3 || amount<=0) return;
            int side=2*foot-1;
            bool penalty=restart==Restart.Penalty;
            Vector3 Axis(int bone) => kicks.Approach(penalty,tick,bone,side);
            var rig=rigs[slot];
            // Keep the measured travel through the final stride. Fading the
            // translation with the arms made the player lunge then freeze.
            float travel=amount*Mathf.SmoothStep(0,1,(-tick-3)/8);
            float plant=amount*Mathf.SmoothStep(0,1,(tick+13)/7);
            float blend=amount*Mathf.SmoothStep(0,1,(-tick-4)/8);
            var delta=Axis(12);
            // The mocap starts in a confined area. Move the earlier steps
            // back together, then spend the extra distance in one bound.
            // Leave all launch coordinates and the planted interval intact.
            bool set=penalty || restart==Restart.FreeKick;
            float entry=set ? Mathf.SmoothStep(0,1,(tick+48)/10) : 0;
            float loadStep=entry*(1-Mathf.SmoothStep(0,1,(tick+24)/8));
            if(set) delta.z-=.35f*(1-Mathf.SmoothStep(0,1,(tick+46)/21));
            float extra=penalty ? .36f : .47f;
            var footprint=Vector3.zero;
            if(set && tick>-48 && tick<-13)
            {
                var pushRoot=kicks.Approach(penalty,-21,12,side);
                footprint=new Vector3(pushRoot.x+side*.14f,0,pushRoot.z-extra-.14f);
            }
            float push=Mathf.SmoothStep(0,1,(tick+21)/14);
            float bound=4*push*(1-push);
            delta.z-=extra*(1-push);
            // Translate the actor on the ground, leaving the shadow at grass height.
            players[slot].position+=players[slot].rotation*new Vector3(delta.x,0,delta.z)*travel;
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
            chest=Quaternion.Euler(9*loadStep+6*bound,-side*(8*loadStep+14*bound),side*3*bound)*chest;
            chest=ShotChest(chest,side,tick);
            void Apply(Transform joint,Quaternion rotation) =>
                joint.localRotation=Quaternion.Slerp(joint.localRotation,rotation,blend);
            Apply(rig.torso,chest);
            Apply(rig.head,Quaternion.Inverse(chest)*Quaternion.Euler(13,0,0));
            // Lower the pelvis through the last step and let the support
            // knee absorb the landing rather than translating a straight leg.
            float compress=Mathf.SmoothStep(0,1,(tick+15)/8)*(1-Mathf.SmoothStep(0,1,(tick+7)/5));
            float hip=.814f+delta.y*.86f-.062f*compress-.012f*bound;
            hip-=.034f*loadStep*Mathf.SmoothStep(0,1,(tick+35)/9);
            rig.torso.localPosition=Vector3.Lerp(rig.torso.localPosition,Vector3.up*(hip+.064f),blend);
            for(int j=0;j<2;j++)
            {
                int limb=j==0 ? 1-foot : foot;
                int k=slot*2+limb;
                var upper=Quaternion.FromToRotation(Vector3.down,Axis(2+j*2));
                var fore=Quaternion.FromToRotation(Vector3.down,Axis(3+j*2));
                LoadArms(side,j==0,penalty,tick,ref upper,ref fore);
                // Finish the arm pickup before the legs and hold until the
                // strike has full weight. Otherwise idle roll leaks into the hinge.
                float armWeight=amount*Mathf.SmoothStep(0,1,(-tick-4)/5);
                if(restart==Restart.None) armWeight*=Mathf.SmoothStep(0,1,(tick+24)/4);
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,Quaternion.Inverse(chest)*upper,armWeight);
                var elbow=rig.forearms[limb];
                elbow.localRotation=Quaternion.Slerp(elbow.localRotation,Quaternion.Inverse(upper)*fore,armWeight);
                int link=j==0 ? 8 : 6;
                var thigh=Quaternion.FromToRotation(Vector3.down,Axis(link));
                var shin=Quaternion.FromToRotation(Vector3.down,Axis(link+1));
                // Lead with the knee while the heel of the striking leg
                // folds up behind. Lengths stay fixed, even at full stretch.
                thigh=Quaternion.Euler((j==0 ? -10 : 5)*bound,0,0)*thigh;
                shin=Quaternion.Euler((j==0 ? -4 : 8)*bound,0,0)*shin;
                if(j==1) Backswing(side,tick,ref thigh,ref shin);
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
                // Work in the actor's local plane for both foot contacts.
                void PlaceBoot(Vector3 target,Quaternion soleRotation,float strength)
                {
                    var to=target-legs[k].localPosition;
                    var flex=LegAngles(to.z,Mathf.Sqrt(to.x*to.x+to.y*to.y));
                    var bank=Quaternion.Euler(0,0,Mathf.Atan2(to.x,-to.y)*Mathf.Rad2Deg);
                    var lift=bank*Quaternion.Euler(flex.x,0,0);
                    var bend=Quaternion.Euler(flex.y,0,0);
                    legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,lift,strength);
                    knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,bend,strength);
                    var boot=rig.boots[limb];
                    boot.localRotation=Quaternion.Slerp(boot.localRotation,Quaternion.Inverse(lift*bend)*soleRotation,strength);
                }
                if(loadStep>0)
                {
                    var target=players[slot].InverseTransformPoint(rig.boots[limb].position);
                    target.x=(limb*2-1)*.115f;
                    float liftHeel=Mathf.SmoothStep(0,1,(tick+40)/9)*(1-Mathf.SmoothStep(0,1,(tick+29)/10));
                    float pitch=36*liftHeel;
                    if(j==0)
                    {
                        target.y+=.086f*liftHeel;
                        target.z-=.114f*liftHeel;
                    }
                    else
                    {
                        float step=Mathf.SmoothStep(0,1,(tick+45)/17);
                        float arc=Mathf.Sin(Mathf.PI*step);
                        target.z=Mathf.Lerp(-.28f,.12f,step);
                        target.y=.115f+.14f*arc;
                        pitch=23*arc;
                        // Use the same pitch-space footprint until toe-off.
                        var fixedPoint=footprint-new Vector3(delta.x,-.115f,delta.z);
                        target=Vector3.Lerp(target,fixedPoint,Mathf.SmoothStep(0,1,(tick+34)/6));
                    }
                    PlaceBoot(target,Quaternion.Euler(pitch,0,0),loadStep);
                }
                if(j==1 && tick>-25 && tick<-13)
                {
                    // Extend the rear leg through toe-off. Leave the original
                    // heel recovery free once the leading leg comes through.
                    float press=amount*Mathf.SmoothStep(0,1,(tick+25)/4)*
                        (1-Mathf.SmoothStep(0,1,(tick+18)/5));
                    float extension=Mathf.SmoothStep(0,1,(tick+22)/6);
                    float pitch=27*extension;
                    var rollingBoot=Quaternion.Euler(pitch,0,0);
                    float ankleHeight=.013f-(rollingBoot*new Vector3(0,-.099f,.2f)).y;
                    var toeOff=new Vector3(side*.14f,ankleHeight,-.14f-.196f*extension);
                    if(set)
                    {
                        var fixedPoint=footprint-new Vector3(delta.x,-ankleHeight,delta.z);
                        toeOff=Vector3.Lerp(fixedPoint,toeOff,extension);
                    }
                    PlaceBoot(toeOff,rollingBoot,press);
                }
                if(j==0 && plant>0)
                {
                    // Target is in strike space, so subtract the remaining
                    // run-up travel before solving the support knee.
                    var anchor=new Vector3(-side*.142f,.115f,.215f);
                    PlaceBoot(anchor-new Vector3(delta.x,0,delta.z)*travel,Quaternion.identity,plant);
                }
            }
        }

        void StrikePose(int slot,int foot,float tick,bool shot,ShotMethod style,int power,bool penalty=false,bool groundPass=false)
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
            // Carry weight past the plant after impact, with less travel on a pass.
            float release=Mathf.SmoothStep(0,1,(tick-1)/12);
            float forward=.125f*shift+.082f*release*force;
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
            // The penalty take has a short, upright arm action. Open the
            // support shoulder on the last step, then bring it across the body.
            float balance=penalty && shot ? Mathf.SmoothStep(0,1,(tick+13)/8)*
                (1-Mathf.SmoothStep(0,1,(tick-1)/12))*force : 0;
            chest=Quaternion.Euler(9*balance,0,side*6*balance)*chest;
            // Rotate through the planted foot after release. A wrapped
            // finish crosses the body, an outside strike stays open.
            float through=Mathf.SmoothStep(0,1,tick/10f)*(1-Mathf.SmoothStep(0,1,(tick-12)/12f));
            float wrap=style==ShotMethod.Finesse ? 1 : style==ShotMethod.Trivela ? -.7f : .38f;
            if(shot)
            {
                chest=ShotChest(chest,side,tick);
                chest=Quaternion.Euler(7*force*through,-side*wrap*19*through,side*wrap*6*through)*chest;
            }
            if(!shot)
            {
                // Keep the instep open on the floor and carry the shoulder
                // farther over the plant on a lifted delivery.
                float turn=groundPass ? 8 : 18;
                chest=Quaternion.Euler(groundPass ? 3*through : -5*load,
                    -side*turn*through,side*(groundPass ? 3 : 8)*through)*chest;
            }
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
                if(j==0 && balance>0)
                {
                    float across=Mathf.SmoothStep(0,1,(tick+4)/11);
                    var counter=new Vector3(-side*(.94f-.65f*across),.13f-.56f*across,.06f+.56f*across);
                    upper=Quaternion.Slerp(upper,Quaternion.FromToRotation(Vector3.down,counter),balance*.78f);
                    fore=Quaternion.Slerp(fore,Quaternion.FromToRotation(Vector3.down,
                        new Vector3(-side*(.77f-across),.29f,.6f+across*.28f)),balance*.72f);
                }
                if(shot) LoadArms(side,j==0,penalty,tick,ref upper,ref fore);
                Apply(arms[2*slot+arm],Quaternion.Inverse(chest)*upper,blend);
                Apply(rig.forearms[arm],Quaternion.Inverse(upper)*fore,blend);
            }
            // Pin the instep to the gameplay ball at impact. Use the captured knee
            // and shin paths either side, keeping the support-foot solve above.
            float swingBlend=blend*Mathf.SmoothStep(0,1,Mathf.Abs(tick)/(tick<0 ? 3.5f : 6f));
            var thigh=Quaternion.FromToRotation(Vector3.down,Axis(6));
            var shin=Quaternion.FromToRotation(Vector3.down,Axis(7));
            if(shot)
            {
                Backswing(side,tick,ref thigh,ref shin);
                var path=Quaternion.Euler(-7*force*through,-side*wrap*14*through,0);
                thigh=path*thigh;
                shin=path*shin;
            }
            // Carry the inside foot low through a ground pass. Rotate around
            // the hip after contact and preserve the ankle orientation.
            float lower=!groundPass ? 0 : 13*Mathf.SmoothStep(0,1,tick/9)*
                (1-Mathf.SmoothStep(0,1,(tick-10)/7));
            Apply(legs[k],thigh,swingBlend);
            Apply(knees[k],Quaternion.Inverse(thigh)*shin,swingBlend);
            if(lower>0)
            {
                var boot=rig.boots[foot];
                var orientation=boot.rotation;
                legs[k].localRotation=Quaternion.Euler(lower,0,0)*legs[k].localRotation;
                boot.rotation=orientation;
            }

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

        // Face the ball before a shot, then read its actual flight. Never use
        // the intended target or look ahead at the outcome.
        void KeeperReach(int slot,FullMatch match,bool tracking=false)
        {
            var root=players[slot];
            int index=Order[slot],facing=match.Direction(index/11);
            root.rotation=Quaternion.Euler(0,facing>0 ? 0 : 180,0);
            var local=root.InverseTransformPoint(ball.position);
            if(tracking)
            {
                float yaw=Mathf.Clamp(Mathf.Atan2(local.x,Mathf.Max(1,local.z))*Mathf.Rad2Deg,-50,50);
                root.rotation*=Quaternion.Euler(0,yaw,0);
                local=root.InverseTransformPoint(ball.position);
            }
            float age=SaveAge(match);
            bool caught=!tracking && match.keeperOutcome==KeeperOutcome.Caught && match.owner==index;
            bool down=!tracking && !match.shot && index==match.keeperIndex &&
                (caught || match.recovery[index]>match.tick);
            float ready=tracking ? 0 : Mathf.SmoothStep(0,1,(match.flight-PassDrill.Reaction)/8f);
            float reach=down ? (caught ? 1-Mathf.SmoothStep(0,1,age/28f) :
                Mathf.SmoothStep(0,1,(match.recovery[index]-match.tick)/21f)) :
                ready*Mathf.SmoothStep(0,1,(9-Mathf.Abs(local.z))/8.6f);
            float lateral=down ? match.saveOffset*.001f*facing : local.x;
            float targetY=down ? match.saveHeight*.001f : local.y;
            float impact=down && !caught ? age : -1;
            KeeperPose(slot,match.tick,match.squad[index].vx*facing,lateral,targetY,reach,down,impact);
        }

        // A saved-shot cutaway has its own clock. When play resumes, keep
        // the gathered ball instead of repeating the same catch from tick zero.
        int gatheredTick=-1;
        float SaveAge(FullMatch match) => match.tick-match.saveTick+
            (match.saveTick==gatheredTick && match.keeperOutcome==KeeperOutcome.Caught ? 28 : 0);

        void KeeperPose(int slot,int tick,float velocity,float lateral,float targetY,float reach,bool down,float impact)
        {
            var root=players[slot];
            var rig=rigs[slot];
            float high=Mathf.InverseLerp(.35f,2.1f,targetY);
            float width=Mathf.SmoothStep(0,1,(Mathf.Abs(lateral)-.32f)/.8f);
            float landing=Mathf.SmoothStep(0,1,impact/16f);
            float rollThrough=Mathf.SmoothStep(0,1,(impact-9)/24f);
            float rise=landing*(1-reach);
            float drive=down ? reach : reach*reach;
            float dive=drive*width;
            // The pelvis follows the glove through impact. On recovery the
            // lower arm braces first, then the knee folds under the hips.
            float brace=rollThrough*dive;
            float tuck=4*rise*dive;
            float side=Mathf.Sign(lateral);
            // Set wide, compress into the push leg, then lead with the near glove.
            float load=4*reach*(1-reach)*(down ? 0 : 1);
            float shuffle=Mathf.Clamp(velocity/54f,-1,1)*(1-reach);
            float step=Mathf.Sin(tick*.29f)*shuffle;
            float bias=.045f*Mathf.Clamp(lateral,-1,1)*(1-reach)+.032f*step;
            float lean=side*dive*Mathf.Lerp(68-37*high,81,landing)-side*(9*brace+18*tuck);
            float hip=Mathf.Lerp(.775f,Mathf.Lerp(.455f+.75f*high,.22f,landing),dive);
            // A diving save drives up from a loaded leg. Keep central scoops low.
            // High balls need a deeper countermovement before extension.
            hip-=width*(.074f+.068f*high)*load;
            hip+=.08f*high*high*dive*(1-landing);
            float scoop=reach*(1-dive)*(1-Mathf.InverseLerp(.12f,.75f,targetY));
            hip+=reach*(1-dive)*(.48f*high-.18f)*(1-landing)-.067f*load-.172f*scoop;
            hip+=.013f*Mathf.Abs(step)+.006f*Mathf.Sin(tick*.115f)*(1-reach);
            float compression=Mathf.Sin(Mathf.PI*Mathf.Clamp01((impact-7)/17f))*dive;
            hip-=.045f*compression;
            lean+=6*side*compression;
            float carry=.19f*Mathf.SmoothStep(0,1,impact/21f);
            var pelvis=new Vector3(bias+side*dive*(.355f+carry),hip-.045f*tuck,
                .075f*reach-.048f*(1-reach)+.075f*brace);
            float pitch=Mathf.Lerp(21+7*load,34*(1-high)-6*high,reach)*(1-dive)+23*scoop;
            var tilt=Quaternion.Euler(pitch+22*tuck,side*(17*brace+9*tuck),-lean);
            rig.torso.localPosition=pelvis+tilt*Vector3.up*.06f;
            rig.torso.localRotation=tilt;
            rig.head.localRotation=Quaternion.Euler(-pitch*.75f-high*reach*14,
                Mathf.Clamp(root.InverseTransformPoint(ball.position).x*6,-23,23)*(1-landing),lean*.35f);
            for(int j=0;j<2;j++)
            {
                int sign=j*2-1,k=slot*2+j;
                bool lead=sign==side;
                arms[k].localRotation=Quaternion.Euler(-9,0,sign*28);
                rig.forearms[j].localRotation=Quaternion.Euler(-42,0,0);
                var waiting=new Vector3(sign*(.39f+.05f*load)+bias,.796f-.12f*load,.39f);
                var hand=new Vector3(lateral+sign*.105f,targetY,.4f);
                if(landing>0)
                {
                    var absorb=new Vector3(side*(lead ? 1.39f : .97f),lead ? .105f : .33f,lead ? .26f : .49f);
                    var prop=new Vector3(side*(lead ? .82f : .52f),.105f,lead ? .35f : .56f);
                    hand=Vector3.Lerp(hand,Vector3.Lerp(absorb,prop,rollThrough),landing*width);
                }
                // On a lateral save the lower glove takes the weight first.
                // Keep the free hand open until the hips roll over the elbow.
                float cushion=Mathf.Sin(Mathf.PI*Mathf.Clamp01(impact/15f))*dive;
                hand.z-=cushion*(lead ? .085f : .035f);
                if(!lead) hand.y+=.12f*cushion;
                float extension=reach*(lead ? 1 : 1-.29f*dive*(1-landing));
                Glove(slot,j,root.TransformPoint(Vector3.Lerp(waiting,hand,extension)),1);

                legs[k].localPosition=pelvis+tilt*Vector3.right*(sign*.104f);
                // Solve the ankle target in a banked plane. Rotating the
                // entire leg about the hip buries the near foot on landing.
                var planted=new Vector3(sign*.29f+.05f*shuffle,
                    .114f+.063f*Mathf.Max(0,sign*step),-.043f);
                // Release the outside boot first. Keep the take-off boot
                // on the turf until the body has driven over that knee.
                float release=down ? dive : width*Mathf.SmoothStep(0,1,
                    lead ? (drive-.28f)/.72f : (drive-.08f)/.92f);
                var trailing=new Vector3(side*(lead ? -.16f : -.38f),
                    lead ? .145f : .34f+.16f*high,lead ? -.22f : -.11f);
                var folded=new Vector3(side*(lead ? .17f : -.12f),lead ? .125f : .17f,
                    lead ? -.36f : .22f);
                trailing=Vector3.Lerp(trailing,folded,rollThrough);
                var offset=Vector3.Lerp(planted,trailing,release)-legs[k].localPosition;
                float bank=Mathf.Atan2(offset.x,-offset.y)*Mathf.Rad2Deg;
                var angles=LegAngles(offset.z,Mathf.Sqrt(offset.y*offset.y+offset.x*offset.x));
                var thigh=Quaternion.Euler(0,0,bank)*Quaternion.Euler(angles.x,0,0);
                var knee=Quaternion.Euler(angles.y,0,0);
                legs[k].localRotation=thigh;
                knees[k].localRotation=knee;
                var shoe=Quaternion.Euler(release*(lead ? 4 : 19)*(1-rollThrough),sign*12,-side*release*(60-33*rollThrough));
                rig.boots[j].localRotation=Quaternion.Inverse(thigh*knee)*shoe;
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

        void Gather(int slot,int tick,float age)
        {
            var root=players[slot];
            var local=root.InverseTransformPoint(ball.position);
            KeeperPose(slot,tick,0,local.x,local.y,1-Mathf.SmoothStep(0,1,age/28f),true,-1);
            var contact=root.TransformPoint(new Vector3(local.x,local.y,.38f));
            var chest=rigs[slot].torso.position+Vector3.up*.22f+root.forward*.32f;
            ball.position=Vector3.Lerp(contact,chest,Mathf.SmoothStep(0,1,age/16f));
            for(int j=0;j<2;j++)
                Glove(slot,j,ball.position+root.right*((2*j-1)*.11f),1);
            PlaceBallShade();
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
                Gather(2,state.ClockTicks,reduced ? 28 : elapsed*FullMatch.Hz);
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
                    Gather(slot,frame.tick,reduced ? 28 : t*FullMatch.Hz);
                    gatheredTick=frame.saveTick;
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
                if(stumble)
                {
                    // Catch the fall on the contact side, then take a shorter
                    // recovery step with the opposite leg instead of freezing.
                    float phase=Mathf.Clamp01((t-(hand==side ? 0 : .31f))/.45f);
                    float step=Mathf.Sin(Mathf.PI*phase);
                    float reach=hand==side ? 1 : .63f;
                    legs[k].localRotation*=Quaternion.Euler(-33*step*reach,0,hand*12*step);
                    knees[k].localRotation*=Quaternion.Euler(43*step*reach,0,0);
                    rig.boots[j].localRotation*=Quaternion.Euler(-10*step*reach,0,0);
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
            if(match.lastMove==MatchAction.Cushion || match.ShowingFeint ||
                match.lastMove==MatchAction.Carry && match.tick<match.plantUntilV1) support=1-foot;
            if(match.ActiveTurn!=CarryTurn.None) support=1-foot;
            if(match.CuttingAcross) support=match.slideV1.side>0 ? 1 : 0;
            PlantSupport(slot,support);
            for(int j=0;j<Order.Length;j++)
            {
                int index=Order[j];
                if(index<=11 || match.cards[index]>=2 || match.recovery[index]>match.tick) continue;
                var marker=players[j];
                var gap=runner.position-marker.position;
                // A jockey shortens his steps and stays square. A defender
                // already moving away must brake on the outside foot first.
                if(gap.sqrMagnitude<16 && !(match.SlideVisible && index==match.slideV1.slot))
                {
                    var local=marker.InverseTransformDirection(gap);
                    var defender=match.squad[index];
                    var motion=marker.InverseTransformDirection(new Vector3(defender.vx,0,defender.vy));
                    float close=Mathf.InverseLerp(4,1.6f,gap.magnitude);
                    float facing=Mathf.InverseLerp(-.3f,.75f,local.z);
                    float shuffle=close*facing*(1-Mathf.InverseLerp(45,110,Mathf.Abs(motion.z)));
                    float slide=Mathf.Clamp(motion.x/70,-1,1);
                    float brake=close*Mathf.Clamp01(-slide*local.x);
                    float beat=Mathf.Sin(match.tick*.32f+index);
                    float shift=shuffle*(.04f*slide+.016f*beat);
                    var body=rigs[j].torso;
                    body.localPosition+=new Vector3(shift,-.045f*shuffle-.026f*brake,0);
                    body.localRotation*=Quaternion.Euler(6*shuffle,Mathf.Clamp(local.x*8,-12,12)*shuffle,slide*(10*brake-5*shuffle));
                    for(int leg=0;leg<2;leg++)
                    {
                        int limb=j*2+leg,sign=leg*2-1;
                        float brakingLoad=brake*Mathf.Max(0,slide*sign);
                        legs[limb].localRotation*=Quaternion.Euler(-7*shuffle-8*brakingLoad,0,sign*(6*shuffle+5*brakingLoad));
                        knees[limb].localRotation*=Quaternion.Euler(14*shuffle+16*brakingLoad,0,0);
                        arms[limb].localRotation*=Quaternion.Euler(0,0,sign*(12*shuffle+18*brake));
                    }
                }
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

        // Solve in player space. Only the boot follows the possession point,
        // never the other way around. A heavy touch can go beyond reach.
        void ReachTouch(int slot,int foot,Vector3 ankle,float yaw,float weight)
        {
            if(weight<=0) return;
            int k=slot*2+foot;
            var hip=legs[k];
            var shin=knees[k];
            var shoe=rigs[slot].boots[foot];
            var target=ankle-hip.localPosition;
            var bank=Quaternion.Euler(0,0,Mathf.Atan2(target.x,-target.y)*Mathf.Rad2Deg);
            var angles=LegAngles(target.z,Mathf.Sqrt(target.y*target.y+target.x*target.x));
            var thigh=bank*Quaternion.Euler(angles.x,0,0);
            var bend=Quaternion.Euler(angles.y,0,0);
            hip.localRotation=Quaternion.Slerp(hip.localRotation,thigh,weight);
            shin.localRotation=Quaternion.Slerp(shin.localRotation,bend,weight);
            shoe.localRotation=Quaternion.Slerp(shoe.localRotation,
                Quaternion.Inverse(thigh*bend)*Quaternion.Euler(0,yaw,0),weight);
        }

        // Lower the pelvis and both hips together. Flex the support knee
        // over a flat boot rather than tipping the entire player sideways.
        void LoadControlStep(int slot,int support,float load,float shift,float width,float advance=0,float sink=.088f)
        {
            var delta=new Vector3(shift,-sink*load,.025f*load);
            rigs[slot].torso.localPosition+=delta;
            for(int j=0;j<2;j++) legs[2*slot+j].localPosition+=delta;
            ReachTouch(slot,support,new Vector3((2*support-1)*width,.117f,advance),0,load);
        }

        void TechniquePose(FullMatch match,int slot,int foot)
        {
            float phase=Mathf.Clamp01((match.tick-match.controlStart)/(float)Mathf.Max(1,match.feintUntil-match.controlStart));
            bool step=match.dribbleMove==DribbleMove.Stepover;
            bool stop=match.dribbleMove==DribbleMove.StopGo;
            bool cut=match.dribbleMove==DribbleMove.Cut;
            int side=2*foot-1;
            var rig=rigs[slot];
            float fake=match.shownLean*match.Direction(0);
            float load=Mathf.SmoothStep(0,1,phase/.38f);
            float transfer=Mathf.SmoothStep(0,1,(phase-.55f)/.45f);
            float sell=load*(1-.65f*transfer);
            float sweep=Mathf.SmoothStep(0,1,(phase-.12f)/.76f);
            float arc=Mathf.Sin(Mathf.PI*sweep);
            var ballLocal=players[slot].InverseTransformPoint(ball.position);
            var ankle=ballLocal;
            float yaw=0;
            float reach=Mathf.SmoothStep(0,1,phase/.28f);
            float shift=step ? side*(-.045f*arc+.095f*transfer) : fake*.092f*sell;
            LoadControlStep(slot,1-foot,load,shift,.19f);
            if(step)
            {
                // Sweep from inside to outside. Land wide on the false side
                // and leave this boot down while the other takes the ball.
                ankle.x=side*Mathf.Lerp(-.09f,.33f,sweep);
                ankle.y=.117f+.242f*arc;
                ankle.z=.035f+arc*(ballLocal.z-.09f);
                yaw=side*(38*sweep-16);
            }
            else if(stop)
            {
                ankle.y=.324f+.033f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(phase*2));
                ankle.z-=.09f;
            }
            else if(cut)
            {
                float strike=Mathf.SmoothStep(0,1,(phase-.22f)/.38f);
                float wind=Mathf.Sin(Mathf.PI*Mathf.Clamp01(phase/.57f));
                ankle.x+=side*(.09f+.07f*strike);
                ankle.y=.126f+.15f*wind;
                ankle.z=Mathf.Lerp(-.16f,ballLocal.z-.09f,strike);
                yaw=side*44*strike;
            }
            else
            {
                ankle=new Vector3(side*.33f,.117f+.072f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(phase*1.7f)),.045f);
                yaw=side*18;
            }
            ReachTouch(slot,foot,ankle,yaw,reach);
            float dip=step ? load*Mathf.SmoothStep(0,1,(phase-.32f)/.45f) : sell;
            rig.torso.localRotation*=Quaternion.Euler((stop ? -5 : 11)*load,fake*16*dip,-fake*19*dip);
            // Look through the false lane first. The head picks up the exit
            // before the chest and the arms unwind off the standing leg.
            float redirect=Mathf.SmoothStep(0,1,(phase-.58f)/.32f);
            float glance=step ? side : fake;
            rig.head.localRotation*=Quaternion.Euler(5*load,glance*(15*dip-32*redirect),fake*12*dip);
            rig.torso.localRotation*=Quaternion.Euler(6*transfer,-glance*18*transfer,glance*12*transfer);
            for(int j=0;j<2;j++)
            {
                float arm=j*2-1;
                rig.forearms[j].localRotation*=Quaternion.Euler(
                    -12*load-10*arm*glance*(dip-transfer),0,arm*9*transfer);
            }
            for(int j=0;j<2;j++)
            {
                float sign=2*j-1;
                arms[2*slot+j].localRotation*=Quaternion.Euler(sign*fake*24*dip,0,sign*18*load-fake*12*dip);
            }
        }

        void TurnPose(FullMatch match,int slot,int foot,Vector3 local)
        {
            bool backChop=match.CuttingAcross && match.slideV1.backChop;
            var move=backChop ? CarryTurn.ReverseChop : match.ActiveTurn;
            bool fake=move==CarryTurn.BodyFeint;
            bool hook=move==CarryTurn.Cruyff;
            bool reverse=move==CarryTurn.ReverseChop;
            float age=backChop ? match.tick-match.slideV1.chop : match.PullAge;
            float lane=backChop ? match.slideV1.side : match.turnSideV3;
            float load=Mathf.SmoothStep(0,1,(age+1)/3)*(1-Mathf.SmoothStep(0,1,(age-6)/6));
            float sweep=Mathf.SmoothStep(0,1,(age-1)/4);
            float recover=Mathf.SmoothStep(0,1,(age-6)/5);
            // Sit over the outside knee before driving away. The head stays
            // above the planted boot while the shoulders sell the false lane.
            float transfer=Mathf.SmoothStep(0,1,(age-4)/4);
            float lean=lane*(fake ? 2*transfer-1 : 1-sweep*.65f);
            float spring=fake || hook ? 0 : Mathf.Sin(Mathf.PI*Mathf.Clamp01(age/6));
            var rig=rigs[slot];
            float shift=fake ? lane*Mathf.Lerp(-.164f,.088f,transfer) : lean*.038f;
            LoadControlStep(slot,1-foot,load,shift*load,fake ? .39f : .315f,
                fake ? .075f : hook ? .155f : .19f,fake ? .132f : .103f);
            if(spring>0)
            {
                var lift=Vector3.up*(.055f*spring);
                rig.torso.localPosition+=lift;
                legs[slot*2].localPosition+=lift;
                legs[slot*2+1].localPosition+=lift;
            }
            float wind=hook ? Mathf.Sin(Mathf.PI*Mathf.Clamp01((age+1)/5)) : 0;
            rig.torso.localRotation*=Quaternion.Euler((fake ? 14 : 16)*load,
                lean*(fake ? 33 : 24)*load-lane*32*wind,-lean*(fake ? 31 : 14)*load);
            rig.head.localRotation*=Quaternion.Euler(5*load,lane*13*load,lean*(fake ? 18 : 10)*load);
            for(int j=0;j<2;j++)
            {
                float side=2*j-1;
                arms[slot*2+j].localRotation*=Quaternion.Euler(side*(lean*(fake ? 33 : 24)*load+lane*34*wind),0,
                    side*(fake ? 23 : 30)*load-lean*11*load);
            }
            // A turn finishes with a forward drive into the chosen lane.
            float push=4*recover*(1-recover);
            rig.torso.localRotation*=Quaternion.Euler(9*push,lane*8*push,-lane*5*push);
            rig.head.localRotation*=Quaternion.Euler(-6*push,lane*13*sweep*(1-recover),0);
            Vector3 ankle;
            float yaw;
            if(fake)
            {
                ankle=new Vector3(lane*Mathf.Lerp(.135f,.29f,transfer),.13f,.16f);
                yaw=lane*13;
            }
            else
            {
                // Keep the knee on its own side. Finish the hook behind the
                // standing heel, then withdraw on the kicking side before running.
                float draw=Mathf.SmoothStep(0,1,(age-2)/3);
                var ready=new Vector3(-lane*.265f,hook ? .39f : .205f,hook ? -.32f : .205f);
                var show=new Vector3(-lane*.24f,.155f,hook ? .205f : .085f);
                var behind=new Vector3(-lane*.048f,.16f,hook ? -.32f : reverse ? -.27f : -.19f);
                ankle=Vector3.Lerp(ready,show,Mathf.SmoothStep(0,1,age/2));
                ankle=Vector3.Lerp(ankle,behind,draw);
                yaw=-lane*Mathf.Lerp(9,44,draw);
            }
            local.y=.14f;
            local.z=Mathf.Clamp(local.z-.22f,-.12f,.24f);
            float kickingSide=2*foot-1;
            local.x=kickingSide*Mathf.Clamp(local.x*kickingSide,.15f,.29f);
            ReachTouch(slot,foot,Vector3.Lerp(ankle,local,recover),yaw*(1-recover),load);
        }

        void CarryPose(FullMatch match,int slot,int foot,int age)
        {
            var rig=rigs[slot];
            var local=players[slot].InverseTransformPoint(ball.position);
            if(match.ActiveTurn!=CarryTurn.None && match.ActiveTurn!=CarryTurn.Pullback)
            {
                TurnPose(match,slot,foot,local);
                return;
            }
            int pull=match.PullAge;
            float plant=match.lastMove==MatchAction.Carry ?
                Mathf.Clamp01((match.plantUntilV1-match.tick)/8f) : 0;
            float brake=pull>=0 ? Mathf.SmoothStep(0,1,(pull+1)/4f)*(1-Mathf.SmoothStep(0,1,(pull-5)/7f))
                : Mathf.Sin(Mathf.PI*plant);
            bool skill=match.lastMove==MatchAction.Feint;
            bool step=skill && match.dribbleMove==DribbleMove.Stepover;
            float exit=skill ? 1-Mathf.SmoothStep(0,1,age/12f) : 0;
            float drive=Mathf.Max(brake,exit);
            float turn=Mathf.Clamp(local.x/.35f,-1,1);
            float fake=skill ? match.shownLean*match.Direction(0) : 0;
            float push=Mathf.SmoothStep(0,1,age/6f);
            float bank=skill ? Mathf.Lerp(fake,-fake,push) : turn;
            float shift=skill ? Mathf.Lerp(step ? .095f : .032f,-.066f,push)*fake : .055f*turn;
            LoadControlStep(slot,1-foot,drive,shift*drive,step || skill && match.dribbleMove==DribbleMove.BodyFeint ? .33f : .19f);
            rig.torso.localRotation*=Quaternion.Euler(13*drive,bank*16*drive,-bank*17*drive);
            rig.head.localRotation*=Quaternion.Euler(-5*drive,-bank*11*drive,bank*9*drive);
            for(int j=0;j<2;j++)
            {
                float sign=2*j-1;
                arms[2*slot+j].localRotation*=Quaternion.Euler(20*bank*sign*drive,0,(sign*20-bank*10)*drive);
            }
            if(match.RollingCarry)
            {
                int since=match.tick-match.rollContactV1;
                float contact=1-Mathf.SmoothStep(0,1,since/5f);
                int tapFoot=match.rollFootV1==Boot.Left ? 0 : 1;
                local.y=.15f;
                local.z=Mathf.Clamp(local.z-.30f,.04f,.35f);
                ReachTouch(slot,tapFoot,local,0,contact);
                return;
            }
            int beat=age%20;
            float tap=Mathf.SmoothStep(0,1,1-Mathf.Min(beat,20-beat)/5f);
            float weight=Mathf.Max(tap,brake)*Mathf.InverseLerp(1.05f,.52f,local.magnitude);
            float sole=pull>=0 ? Mathf.SmoothStep(0,1,(pull+1)/4f)*(1-Mathf.SmoothStep(0,1,(pull-4)/4f)) : 0;
            if(skill && match.dribbleMove==DribbleMove.StopGo) sole=1-push;
            local.y=Mathf.Lerp(.132f,.324f,sole);
            local.z-=Mathf.Clamp(local.z,-.14f,Mathf.Lerp(.26f,.09f,sole));
            local.x=Mathf.Clamp(local.x,-.38f,.38f);
            ReachTouch(slot,foot,local,(1-sole)*(turn*32+(2*foot-1)*8),weight);
        }

        void BraceShoulder(int slot,Vector3 normal,float weight)
        {
            var rig=rigs[slot];
            var local=players[slot].InverseTransformDirection(normal);
            // Compress the shoulder on the contact side, bend the elbow and
            // counterbalance with the free arm. Leave the planted legs alone.
            float load=weight*Mathf.Abs(local.x);
            // Brace through the outside leg and let the eyes stay level.
            rig.head.localRotation*=Quaternion.Euler(-5*load,0,local.x*8*load);
            int outside=2*slot+(local.x>0 ? 0 : 1);
            legs[outside].localRotation*=Quaternion.Euler(-7*load,0,-local.x*5*load);
            knees[outside].localRotation*=Quaternion.Euler(14*load,0,0);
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
            var slide=match.slideV1;
            int until=slide.chop-match.tick;
            if(match.Sliding && slide.victim==FullMatch.User && until>=1 && until<=4)
            {
                // Meet the rolling ball before the change of direction.
                int cuttingFoot=slide.side>0 ? 0 : 1;
                var ankle=root.InverseTransformPoint(ball.position);
                float load=Mathf.SmoothStep(0,1,(5-until)/4f);
                LoadControlStep(slot,1-cuttingFoot,load,0,.22f,-.09f);
                ankle.y=.155f;
                ankle.z-=.30f;
                ankle.x-=slide.side*.045f;
                ReachTouch(slot,cuttingFoot,ankle,0,load);
                return;
            }
            if(match.CuttingAcross)
            {
                // The slide pose supplies the lean. Guide the inside edge of
                // the crossing boot through the first part of the escape.
                int elapsed=match.tick-match.slideV1.chop;
                int side=match.slideV1.side;
                var cross=root.InverseTransformPoint(ball.position);
                if(match.slideV1.backChop)
                {
                    TurnPose(match,slot,side>0 ? 0 : 1,cross);
                    return;
                }
                cross.x=Mathf.Clamp(cross.x-side*.12f,-.26f,.26f);
                cross.y=.15f+.055f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/7f));
                cross.z=Mathf.Clamp(cross.z-.16f,.08f,.34f);
                float sweep=1-Mathf.SmoothStep(0,1,(elapsed-2)/6f);
                ReachTouch(slot,side>0 ? 0 : 1,cross,-side*42,sweep);
                return;
            }
            if(match.ShowingFeint)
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
            if(match.lastMove==MatchAction.Carry || match.lastMove==MatchAction.Feint)
            {
                CarryPose(match,slot,foot,match.lastMove==MatchAction.Feint ? match.tick-match.feintUntil : age);
                return;
            }
            if(match.lastMove!=MatchAction.Cushion) return;
            float weight=Mathf.Sin(Mathf.PI*Mathf.Clamp01(age/15f));
            float absorb=Mathf.SmoothStep(0,1,age/9f)*weight;
            rig.torso.localRotation*=Quaternion.Euler(9*weight,(foot*2-1)*12*absorb,0);
            rig.head.localRotation*=Quaternion.Euler(8*weight,0,0);
            int k=2*slot+foot;
            legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,Quaternion.Euler(-32,0,0),weight);
            knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,Quaternion.Euler(38,0,0),weight);
            rig.boots[foot].localRotation=Quaternion.Slerp(rig.boots[foot].localRotation,
                Quaternion.Euler(-12,(2*foot-1)*38,0),weight);
            var receive=root.InverseTransformPoint(ball.position);
            receive.y=.145f;
            receive.z-=.16f+.08f*absorb;
            receive.x+=(foot*2-1)*.095f;
            ReachTouch(slot,foot,receive,(2*foot-1)*45,weight);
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
                // Keep the reaching boot on the committed line. Only the
                // folded leg opens out to the side as the hips drop.
                float yaw=extend ? 11*(1-slide) : 11;
                float roll=extend ? 7*(1-slide) : 7+13*slide;
                legs[k].localRotation=Quaternion.Slerp(legs[k].localRotation,
                    Quaternion.Euler(-36-(extend ? 47 : 79)*slide,sign*yaw,sign*roll),plant);
                knees[k].localRotation=Quaternion.Slerp(knees[k].localRotation,
                    Quaternion.Euler(Mathf.Lerp(64,extend ? 6 : 97,slide),0,0),plant);
                arms[k].localRotation=Quaternion.Slerp(arms[k].localRotation,
                    Quaternion.Euler(extend ? -45 : 37,0,sign*(extend ? 62 : 31)),plant);
                rig.forearms[j].localRotation=Quaternion.Slerp(rig.forearms[j].localRotation,
                    Quaternion.Euler(extend ? -45 : -17,0,0),plant);
            }
            if(match.CuttingAcross && !s.backChop)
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
            "Double pump","Wings","Knee slide","Skyward","Jump punch","Salute","Side shuffle","Take a bow",
            "Hear the crowd","Archer","Leap and land","Calm down"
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
            float draw=Ease(16,29)-Ease(53,10);
            float release=Ease(52,11);
            float press=Ease(24,15)-Ease(42,14)+Ease(61,15)-Ease(81,17);
            switch(move)
            {
                case 0:
                    float stamp=4*rise*(1-rise);
                    pitch=-9*rise+12*stamp;
                    height=-.065f*stamp;
                    bend=.24f*stamp;
                    yaw=14*beat;
                    nod=-9*rise+5*beat;
                    break;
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
                case 8: // Turn the ear to the stand and lean in.
                    shift=.066f*rise; bank=-13*rise; yaw=-26*rise;
                    pitch=12*rise; nod=-6*rise+4*wave; break;
                case 9:
                    yaw=rise*(19+26*draw-12*release); bank=6*draw;
                    pitch=-8*release; nod=-8*rise; break;
                case 10:
                    float air=Mathf.Clamp01((tick-24)/32f);
                    jump=4*air*(1-air);
                    bend=Ease(5,12)-Ease(17,7)+Ease(52,9)-Ease(61,18);
                    height=.31f*jump-.125f*bend;
                    pitch=27*bend-13*jump-6*Ease(70,19); yaw=-32*jump; break;
                case 11:
                    pitch=6*rise+11*press; bend=.48f*press; height=-.038f*press;
                    yaw=9*wave; nod=-8*rise; break;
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
                    case 8:
                    case 9:
                        // Chest-space upper arm and forearm directions, so a
                        // shoulder turn carries the whole gesture with it.
                        Vector3 a,b;
                        if(move==8)
                        {
                            a=j==1 ? new Vector3(.27f,.085f,.06f) : new Vector3(-.23f,-.17f,.08f);
                            b=j==1 ? new Vector3(-.30f,.15f,-.035f) : new Vector3(-.22f,-.15f,.12f);
                        }
                        else
                        {
                            a=j==0 ? new Vector3(-.12f,.08f,.27f) : new Vector3(.22f,.05f,.16f-.39f*(draw+release));
                            b=j==0 ? new Vector3(-.12f,.09f,.29f) : Vector3.Lerp(
                                new Vector3(-.28f,.08f,.17f),new Vector3(.19f,-.12f,-.22f),release);
                        }
                        var shoulder=Quaternion.FromToRotation(Vector3.down,a);
                        arms[k].localRotation=Quaternion.Slerp(Quaternion.Euler(0,0,side*15),shoulder,rise);
                        rig.forearms[j].localRotation=Quaternion.Slerp(Quaternion.Euler(-18,0,0),
                            Quaternion.Inverse(shoulder)*Quaternion.FromToRotation(Vector3.down,b),rise);
                        continue;
                    case 10: spread=38+101*jump+18*Ease(57,18); reach=32*bend-22*jump; elbow=-34-28*jump; break;
                    case 11: reach=-64+27*press; spread=23; elbow=-31+19*press; break;
                }
                arms[k].localRotation=Quaternion.Euler(reach*rise,0,side*Mathf.Lerp(15,spread,rise));
                rig.forearms[j].localRotation=Quaternion.Euler(Mathf.Lerp(-18,elbow,rise),0,fold*rise);
            }
        }
    }
}
