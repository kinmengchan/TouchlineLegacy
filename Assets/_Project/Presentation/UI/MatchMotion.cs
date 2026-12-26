using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    internal sealed partial class EyeView
    {
        // Sample absolute ticks from contact. Pose() establishes the base on each frame.
        // All adjustments are confined to the presentation rig.
        void StrikePose(int slot,int foot,float tick,bool shot,ShotMethod style,int power)
        {
            int k=2*slot+foot;
            int other=2*slot+1-foot;
            int side=2*foot-1;
            var rig=rigs[slot];
            float strength=shot ? Mathf.Lerp(.62f,1,power*.01f) : .48f;
            float turn=!shot ? 32 : style==ShotMethod.Finesse ? 39 : style==ShotMethod.Trivela ? -24 : 0;
            float drive=style==ShotMethod.Power && shot ? 1.15f : 1;
            float load=Mathf.Clamp01(-tick/12);
            float swing=Mathf.SmoothStep(0,1,tick/8);
            float weight=1-Mathf.SmoothStep(0,1,(tick-8)/(shot ? 21 : 14));
            if(weight<=0) return;
            void Rotate(Transform joint,float pitch,float yaw,float roll)
            {
                joint.localRotation=Quaternion.Slerp(joint.localRotation,Quaternion.Euler(pitch,yaw,roll),weight);
            }
            float arc=strength*drive;
            Rotate(legs[k],-24+load*51*arc-swing*55*arc,side*turn*.38f,side*(6+swing*7));
            Rotate(knees[k],14+load*74*arc+swing*9,0,0);
            Rotate(rig.boots[foot],10+load*18+swing*13,side*turn,side*turn*.24f);
            Rotate(legs[other],-13,0,-side*7);
            Rotate(knees[other],24,0,0);
            Rotate(rig.boots[1-foot],-11,0,0);
            Rotate(arms[other],-18+load*35,-side*18,-side*(43+24*arc));
            Rotate(arms[k],23-swing*50,0,side*32);
            Rotate(rig.forearms[foot],-46,0,0);
            Rotate(rig.torso,9+12*swing*arc,side*(load*22-24*swing*arc),side*(6+6*arc));
            Rotate(rig.head,-6,side*10*swing,0);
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
