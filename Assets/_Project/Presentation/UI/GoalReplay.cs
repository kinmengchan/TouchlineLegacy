using System;
using Touchline.Domain;
using UnityEngine;

namespace Touchline.Presentation
{
    // Only a shot in progress is buffered. No Step, save, input or event callbacks on the image.
    internal sealed class GoalReplay
    {
        const int Frames=3*FullMatch.Hz, Players=22;
        const float FinishHold=.35f;
        struct Sample { public int tick,flight,x,y,height; }
        readonly Sample[] samples=new Sample[Frames];
        readonly BreakActor[] actors=new BreakActor[Frames*Players];
        readonly int[] strides=new int[Frames*Players];
        int next,count;
        float elapsed,length,lead;
        FullMatch image;
        public bool Playing => image!=null;
        public float Progress => Playing ? Mathf.Clamp01((elapsed-lead)/length) : 0;

        public float LeadTicks => Playing ? Mathf.Max(0,lead-elapsed)*FullMatch.Hz : 0;

        public void Clear()
        {
            next=count=0;
            elapsed=lead=0;
            image=null;
        }

        void Store(FullMatch game)
        {
            samples[next]=new Sample { tick=game.tick,flight=game.flight,x=game.x,y=game.y,height=game.height };
            Array.Copy(game.squad,0,actors,next*Players,Players);
            if(game.stridePhase?.Length==Players) Array.Copy(game.stridePhase,0,strides,next*Players,Players);
            else Array.Clear(strides,next*Players,Players);
            next=(next+1)%Frames;
            count=Math.Min(count+1,Frames);
        }

        public void BeforeStep(FullMatch game)
        {
            if(!game.shot || game.loose || game.delegated || game.Practice || game.penalties)
            {
                if(count>0) Clear();
                return;
            }
            if(count>0 && samples[(next+Frames-1)%Frames].tick+1!=game.tick) Clear();
            Store(game);
        }

        public void Confirm(FullMatch game)
        {
            if(!game.celebrate || game.delegated || game.Practice || game.penalties || count<4 ||
                samples[(next+Frames-1)%Frames].tick+1!=game.tick) { Clear(); return; }
            Store(game);
            // One detached render model per confirmed goal, reused across every playback frame.
            image=JsonUtility.FromJson<FullMatch>(JsonUtility.ToJson(game));
            image.celebrate=false;
            image.shot=true;
            image.keeperOutcome=KeeperOutcome.None;
            image.duration=game.flight;
            image.stridePhase=new int[Players];
            // Reuse the strike animation only when the recording includes
            // contact. Never rewind a truncated flight or invent an approach.
            bool contact=samples[(next+Frames-count)%Frames].flight==0;
            lead=contact && game.lastKicker==FullMatch.User && game.lastMove==MatchAction.Shoot
                ? Mathf.Min(36,EyeView.ApproachTicks(game.launchRestart))/(float)FullMatch.Hz : 0;
            length=Mathf.Clamp((count-1)/32f,1.35f,2.65f);
        }

        public void Advance(float dt)
        {
            if(!Playing) return;
            elapsed+=dt;
            if(elapsed>=lead+length+FinishHold) Clear();
        }

        public FullMatch Frame()
        {
            if(!Playing) return null;
            int index=(next+Frames-count+Mathf.RoundToInt(Progress*(count-1)))%Frames;
            var s=samples[index];
            image.tick=s.tick; image.flight=s.flight;
            image.x=s.x; image.y=s.y; image.height=s.height;
            Array.Copy(actors,index*Players,image.squad,0,Players);
            Array.Copy(strides,index*Players,image.stridePhase,0,Players);
            return image;
        }
    }
}
