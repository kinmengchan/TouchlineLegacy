using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class MatchScreen
    {
        bool walkout;
        float presentationTime;
        bool CareerFixture=>academy!=null && revisit==null && game!=null && !game.Practice;
        int Margin=>game.penalties ? game.penGoals[0]-game.penGoals[1] :
            game.goals[0]-game.goals[1]+(game.returnLeg ? game.aggregateLead : 0);

        void EndWalkout()
        {
            if(!walkout) return;
            walkout=false;
            if(game.restart==Restart.Kickoff && !game.delegated && revisit==null)
                audio.Play(PitchSound.Whistle,.23f);
            presentationTime=0;
            eye.EndPresentation();
            BuildControls();
            Render();
        }

        string HalfTalk()
        {
            if(!game.Manual) return game.cards[FullMatch.User]>=2 ? "Sent off   /   Watch the second half" :
                $"Off at {game.offMinute}′   /   Watch the second half";
            if(game.requestChange) return "Change requested   /   Your replacement will take the right wing.";
            string cue=game.losses>game.wonTouches ? "Shield first. Turn away from pressure." :
                Margin<0 ? "Run beyond your full-back for a cutback." :
                Margin>0 ? "Track their full-back when we lose it." : "Scan inside before receiving wide.";
            return $"Plan   {game.minuteLimit} min   /   {cue}";
        }

        void RenderPresentation(string time)
        {
            angle.SetEnabled(false);
            Show(hud,walkout); Show(skipGoal,false); Show(sight,false);
            foreach(var target in targets) Show(target,false);
            string arrival=string.IsNullOrEmpty(eye.Ground) ? $"IN THE TUNNEL    /    {eye.HeroStyle.Number:00}" :
                (game.awayFixture ? "AWAY   /   " : "HOME   /   ")+eye.Ground;
            clock.text=walkout ? arrival : time+(game.finished ? "    /    FULL TIME" : "    /    BREAK");
            report.text=walkout ? "Walk out with the team" : game.interval ? "Half-time team talk" :
                Margin>0 ? "Celebrate with the team" : Margin<0 ? "The final whistle" : "Honours even";
            if(game.testimonialV1 && game.finished) report.text=$"One last wave   /   Thank you, No. {eye.HeroStyle.Number}";
            if(walkout && crowd!=null)
            {
                var fans=crowd.Profile;
                string label=fans.derby ? "DERBY" : fans.hostile ? "HOSTILE RETURN" : "CROWD";
                string support=game.homeSupportV1.receiveMillimetres==0 ? "" :
                    game.awayFixture ? "   /   Hosts have the edge" : "   /   Home passing boost";
                report.text=$"{label}  {fans.attendance:N0}"+support;
            }
            eye.Matchday(game,walkout,reduced ? 2.15f : presentationTime,Margin);
        }
    }

    internal sealed partial class EyeView
    {
        GameObject tunnel;
        bool presenting;

        void BuildTunnel()
        {
            tunnel=new GameObject("Players tunnel");
            var root=tunnel.transform;
            root.SetParent(stadium.transform,false);
            root.localPosition=new Vector3(0,0,-27);
            void Beam(float x,float y,float z,float w,float h,float d,Color tint) =>
                Shape(root,new Vector3(x,y,z),new Vector3(w,h,d),tint);
            var stripe=host.Active ? host.trim : teal;
            Color wall=host.Active ? Color.Lerp(ink,host.shirt,.66f) : new Color32(27,68,102,255);
            Beam(0,0,-5,5,.02f,10,ink);
            Beam(0,3.2f,-5,5,.1f,10,ink);
            Beam(0,1.6f,-10,5,3.2f,.1f,ink);
            for(int i=0;i<5;i++)
            {
                Beam(0,3.04f,-2*i,4.7f,.16f,.21f,wall);
                Beam(0,2.79f,-2*i,4.68f,.26f,.16f,ink);
                Beam(0,2.68f,.1f-2*i,4.68f,.045f,.04f,stripe);
                Beam(0,2.79f,.1f-2*i,2.45f,.071f,.047f,Color.white);
                Beam(0,.012f,-2*i,4.65f,.004f,.045f,new Color32(47,75,90,255));
            }
            foreach(int side in new[]{-1,1})
            {
                Beam(2.5f*side,1.6f,-5,.1f,3.2f,10,wall);
                Beam(2.41f*side,1.1f,-5,.1f,.13f,10,stripe);
                Beam(2.4f*side,.16f,-5,.12f,.05f,10,Color.white);
                for(int i=0;i<5;i++)
                {
                    Beam(2.34f*side,1.6f,-2*i,.14f,3.2f,.16f,ink);
                    Beam(1.81f*side,3.11f,-2*i-.95f,.18f,.06f,1.65f,Color.white);
                }
            }
        }

        public void EndPresentation()
        {
            if(!presenting) return;
            presenting=false;
            if(tunnel) tunnel.SetActive(false);
            ball.gameObject.SetActive(true);
            ballShade.gameObject.SetActive(true);
            foreach(var actor in players) if(actor) actor.gameObject.SetActive(true);
            Hide();
        }

        public void Matchday(FullMatch match,bool entering,float seconds,int margin)
        {
            if(!(field.contentRect.width>0 && field.contentRect.height>0)) return;
            if(!presenting)
            {
                // Resolve shirts, faces, kit and registration exactly as in live play.
                ShowFixture(match,true);
                presenting=true;
                if(entering && !tunnel) BuildTunnel();
                if(tunnel) tunnel.SetActive(entering);
                ball.gameObject.SetActive(false);
                ballShade.gameObject.SetActive(false);
                ClearTags();
                ballCue.style.display=bearing.style.display=memory.style.display=strip.style.display=DisplayStyle.None;
                foreach(var actor in players) if(actor) actor.gameObject.SetActive(false);
            }
            BindTexture();
            camera.orthographic=false;
            camera.nearClipPlane=.04f;
            bool win=match.finished && margin>0;
            float z=entering ? -30.4f+1.56f*seconds : 8;
            float t=Mathf.SmoothStep(0,1,seconds/3.4f);
            void Actor(int slot,float x,float behind,float turn)
            {
                if(match.cards[Order[slot]]>=2) return;
                var actor=players[slot];
                actor.gameObject.SetActive(true);
                Pose(slot,default,0);
                actor.SetPositionAndRotation(new Vector3(x,0,z-behind),Quaternion.Euler(0,turn,0));
                var rig=rigs[slot];
                if(entering)
                {
                    float phase=seconds*6.45f+slot*1.7f;
                    float swing=Mathf.Sin(phase);
                    rig.torso.localRotation=Quaternion.Euler(3,7*swing,2*swing);
                    rig.torso.localPosition=new Vector3(.026f*swing,.955f+.023f*swing*swing,0);
                    rig.head.localRotation=Quaternion.Euler(-3+2*Mathf.Cos(phase),-7*swing+12*Mathf.Sin(seconds*1.5f+slot),2*swing);
                    for(int j=0;j<2;j++)
                    {
                        float side=j*2-1,stride=side*swing;
                        int k=slot*2+j;
                        float lift=Mathf.Max(0,side*Mathf.Cos(phase));
                        legs[k].localPosition=new Vector3(side*.104f,.908f-.034f*stride*stride,0);
                        legs[k].localRotation=Quaternion.Euler(-19*stride-5,0,side*2);
                        knees[k].localRotation=Quaternion.Euler(8+34*lift,0,0);
                        rig.boots[j].localRotation=Quaternion.Euler(19*stride-3-14*lift,0,0);
                        arms[k].localRotation=Quaternion.Euler(18*stride,0,side*9);
                        rig.forearms[j].localRotation=Quaternion.Euler(-22,0,0);
                    }
                }
                else if(win)
                    Celebrate(slot,Mathf.RoundToInt(seconds*45),slot==3 ? (match.scored>0 ? 4 : 0) : slot==0 ? 3 : 1);
                else
                {
                    float breath=Mathf.Sin(3.1f*seconds+slot*1.7f);
                    float lean=slot==3 ? -1 : slot==0 ? 1 : -.65f;
                    rig.torso.localPosition=new Vector3(.026f*lean,.95f+.006f*breath,0);
                    rig.torso.localRotation=Quaternion.Euler((margin<0 ? 10 : 5)+1.4f*breath,-5*lean,3*lean);
                    for(int j=0;j<2;j++)
                    {
                        float side=j*2-1;
                        bool braced=side*lean<0;
                        if(match.interval && slot==0)
                        {
                            // Rest hands at the hips with elbows behind the body.
                            arms[slot*2+j].localRotation=Quaternion.Euler(27+breath,side*8,side*32);
                            rig.forearms[j].localRotation=Quaternion.Euler(-61,-side*14,-side*64);
                            continue;
                        }
                        arms[slot*2+j].localRotation=Quaternion.Euler(braced ? 24 : 5+breath,side*7,side*(braced ? 19 : 10));
                        rig.forearms[j].localRotation=Quaternion.Euler(braced ? -61 : -19,0,braced ? -side*19 : 0);
                    }
                    float listen=match.interval ? Mathf.Sin(Mathf.PI*Mathf.Clamp01(seconds/2.8f)) : 0;
                    float nod=match.interval ? Mathf.Sin(Mathf.PI*Mathf.Clamp01((seconds-1.3f)/.57f)) : 0;
                    rig.head.localRotation=Quaternion.Euler((margin<0 ? 4 : 1)-7*t+breath+nod*6,
                        -9+15*t+(slot==3 ? -25 : slot==0 ? 16 : -12)*listen,lean*3);
                }
                AnimateFace(seconds+slot*.05f,entering ? Expression.Focus : win ? Expression.Smile :
                    margin<0 ? Expression.Frustration : match.interval ? Expression.Focus : Expression.Neutral,1,slot);
            }
            if(entering)
            {
                Actor(3,-.46f,0,0); Actor(1,.48f,.35f,0);
                Actor(0,-.54f,1.38f,0); Actor(13,.65f,1.73f,0);
                Actor(10,-.54f,2.76f,0); Actor(14,.65f,3.11f,0);
            }
            else
            {
                bool sentOff=match.cards[FullMatch.User]>=2;
                int centre=3;
                if(sentOff)
                {
                    for(int i=0;i<Order.Length;i++)
                        if(Order[i]<11 && match.cards[Order[i]]<2 && i!=0 && i!=11) { centre=i; break; }
                }
                Actor(centre,0,0,-11);
                if(centre!=0) Actor(0,win ? -1.02f : -.59f,.49f,31);
                if(centre!=11) Actor(11,win ? 1.04f : .61f,.61f,-28);
            }
            camera.fieldOfView=entering ? 46 : win ? 40 : 30;
            float distance=entering ? Mathf.Lerp(3.6f,2.7f,t) : win ? 3.7f : 2.04f;
            distance=Mathf.Max(distance,(entering ? 2.16f : win ? 1.2f : 1.09f)/camera.aspect);
            var focus=new Vector3(0,entering ? 1.06f : win ? 1.18f : 1.46f,z);
            camera.transform.position=focus+new Vector3((entering ? .27f : .14f)-.28f*t,entering ? .07f : win ? -.24f : .21f,distance);
            camera.transform.LookAt(focus);
        }
    }
}
