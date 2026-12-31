using System;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal enum PitchSound { None, BootPass, BootDrive, FirstTouch, Glove, Challenge, Whistle, FinalWhistle, Pulse }

    // Observe each simulation step, even when several steps are presented in one frame.
    internal sealed class MatchSoundscape
    {
        int owner,save,block,tackles,team,goals,lastTap;
        SlideResult slide;
        bool chopping;
        bool pending,ended,danger,shot;
        Restart restart;
        KeeperOutcome outcome;
        float nextAttack,nextContact,nextPulse;
        public CrowdCue Stand { get; private set; }
        public bool Clutch { get; private set; }

        public static int Partner(FullMatch g)
        {
            int partner=-1;
            long nearest=18000L*18000;
            var user=g.squad[FullMatch.User];
            for(int i=1;i<11;i++)
            {
                if(i==FullMatch.User || g.cards[i]>=2) continue;
                long dx=g.squad[i].x-user.x,dy=g.squad[i].y-user.y;
                long gap=dx*dx+dy*dy;
                if(gap<nearest) { nearest=gap; partner=i; }
            }
            return partner;
        }

        public static bool Rival(FullMatch g,int i) =>
            i>=0 && (g.rivalShirtsV1&(1<<FullMatch.ShirtNumber(g.squad[i].id)))!=0;

        public static string Reply(FullMatch g,Setback kind)
        {
            int i=Partner(g);
            if(i<0) return null;
            int shirt=FullMatch.ShirtNumber(g.squad[i].id);
            if(Rival(g,i)) return $"#{shirt}   /   Give me the next one!";
            if(kind==Setback.Interception || kind==Setback.PassOut) return $"#{shirt}   /   To feet next time!";
            if(kind==Setback.MissedTackle || kind==Setback.Dispossessed) return $"#{shirt}   /   Get back with me!";
            if(kind==Setback.Save || kind==Setback.Wide || kind==Setback.Over) return $"#{shirt}   /   Keep going, seven!";
            return null;
        }

        public MatchSoundscape(FullMatch g) => Remember(g);

        void Remember(FullMatch g)
        {
            lastTap=g.rollContactV1;
            owner=g.owner; team=g.team; shot=g.shot;
            slide=g.slideV1.result; chopping=g.CuttingAcross;
            save=g.saveTick; block=g.blockTick; tackles=g.tackles;
            goals=g.goals[0]+g.goals[1];
            restart=g.restart; outcome=g.keeperOutcome;
            ended=g.interval || g.finished;
            pending=g.pending;
            danger=g.owner>=0 && g.restart==Restart.None && g.y*g.Direction(g.team)>33500 &&
                Math.Abs(g.x)<22000;
            Clutch=g.penalties || g.restart==Restart.Penalty ||
                !g.Practice && g.Minute>=82 && Math.Abs(g.goals[0]-g.goals[1])<=1;
        }

        public void Advance(float dt)
        {
            nextAttack-=dt; nextContact-=dt; nextPulse-=dt;
        }

        public PitchSound Observe(FullMatch g,bool silent)
        {
            Stand=CrowdCue.Quiet;
            bool arrival=owner<0 && g.owner>=0;
            bool strike=owner>=0 && g.owner<0 && !g.loose && g.duration>0 && g.lastKicker==owner;
            bool saved=g.saveTick!=save || shot && arrival && g.restart==Restart.None &&
                g.owner%11==0 && g.team!=team;
            bool wide=outcome!=KeeperOutcome.Wide && g.keeperOutcome==KeeperOutcome.Wide;
            bool end=!ended && (g.interval || g.finished);
            bool foul=restart!=g.restart && (g.restart==Restart.Kickoff || g.restart==Restart.FreeKick || g.restart==Restart.Indirect ||
                g.restart==Restart.Penalty);
            bool tap=g.DribbleContact && lastTap!=g.rollContactV1;
            bool chopped=!chopping && g.CuttingAcross;
            bool slideBall=g.slideV1.result==SlideResult.Ball && slide!=SlideResult.Ball;
            bool impact=g.blockTick!=block || tackles!=g.tackles ||
                owner>=0 && g.owner>=0 && team!=g.team && g.restart==Restart.None;
            bool decision=!pending && g.pending;
            bool entered=!danger || team!=g.team;
            bool scored=g.goals[0]+g.goals[1]>goals;
            int attacking=team; // The keeper may already own the ball in the new state.
            Remember(g);
            if(silent || g.delegated || scored) return PitchSound.None;
            if(!g.Practice)
            {
                bool hosts=attacking==(g.awayFixture ? 1 : 0);
                if(saved || wide)
                {
                    Stand=hosts ? CrowdCue.Groan : saved ? CrowdCue.HomeSave : CrowdCue.Relief;
                    nextAttack=2;
                }
                else if(nextAttack<=0 && (entered && danger || strike && g.shot))
                {
                    Stand=g.team==(g.awayFixture ? 1 : 0) ? CrowdCue.HomeAttack : CrowdCue.AwayAttack;
                    nextAttack=4;
                }
            }
            if(end && !g.Practice) return PitchSound.FinalWhistle;
            if(foul) return PitchSound.Whistle;
            if(saved) return PitchSound.Glove;
            if(slideBall) return PitchSound.Challenge;
            if(chopped) return PitchSound.FirstTouch;
            if(impact && nextContact<=0) { nextContact=.16f; return PitchSound.Challenge; }
            if(tap && nextContact<=0) { nextContact=.1f; return PitchSound.FirstTouch; }
            if(decision && Clutch && nextPulse<=0) { nextPulse=4; return PitchSound.Pulse; }
            if(!strike && !(arrival && !shot && restart==Restart.None && !g.loose && !wide)) return PitchSound.None;
            bool featured=strike ? g.lastKicker==FullMatch.User || g.shot : g.owner==FullMatch.User;
            if(!featured && nextContact>0) return PitchSound.None;
            nextContact=.24f;
            return !strike ? PitchSound.FirstTouch : g.shot ? PitchSound.BootDrive : PitchSound.BootPass;
        }
    }
}
