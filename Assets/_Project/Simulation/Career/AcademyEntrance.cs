using System;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
        // Zero denotes an existing career without an intake. Each bit records one episode.
        public int intakeVersion,intakeRound,intakeStep,intakeMask,intakeSlot,nextIntake;
        public bool Assessing => intakeVersion==1 && intakeStep>0;
        public int IntakeScore => (intakeMask&1)+((intakeMask>>1)&1)+((intakeMask>>2)&1);
        public bool IntakeOpen => intakeVersion==1 && Signed && !PassingShirt && !Assessing &&
            IntakeScore<2 && played<4 && slot>=nextIntake && !Matchday && !Resting && !ReturnDue &&
            skillBook.activeSlot<0;
        public int IntakeFocus => (intakeMask&1)==0 ? 4 : (intakeMask&2)==0 ? 8 : 5;

        public bool JoinIntake()
        {
            if(!Signed || slot!=0 || played!=0 || intakeVersion!=0) return false;
            intakeVersion=1;
            reviewed=true;
            selectionMinutes=30;
            return true;
        }

        public FullMatch StartIntake(int expected)
        {
            if(!IntakeOpen || slot!=expected) return null;
            intakeRound++;
            intakeSlot=slot;
            intakeMask=0;
            intakeStep=1;
            return Episode();
        }

        int EpisodeSeed => unchecked(Seed+intakeRound*101+intakeStep);
        FullMatch Episode()
        {
            var g=FullMatch.Entrance(EpisodeSeed,intakeStep,intakeRound);
            g.lessonSlot=intakeSlot;
            g.lessonWins=IntakeScore;
            g.SetRunner(FullMatch.User+1,ratings[9],ratings[10]);
            g.dribbling=ratings[5]; g.agility=ratings[11]; g.balance=ratings[12];
            return g;
        }

        public bool CurrentEpisode(FullMatch g) => Assessing && g!=null && g.EntranceTrial &&
            g.lessonSlot==slot && slot==intakeSlot && g.seed==EpisodeSeed && g.lessonAttempt==intakeStep-1;

        public bool GradeEpisode(FullMatch g,out FullMatch next)
        {
            next=null;
            if(!CurrentEpisode(g) || !g.finished) return false;
            if(g.LessonPassed) intakeMask|=1<<(intakeStep-1);
            if(++intakeStep<=3) next=Episode();
            else
            {
                intakeStep=0;
                selectionMinutes=IntakeScore==3 ? 90 : IntakeScore==2 ? 60 : 30;
                nextIntake=slot+21;
                last=IntakeScore>=2 ? $"Squad trial earned   /   {IntakeScore} of 3   ·   Up to {selectionMinutes} min" :
                    $"Development group   /   {IntakeScore} of 3   ·   Work on "+Sessions[IntakeFocus].name;
            }
            return true;
        }
    }

    public sealed partial class FullMatch
    {
        public bool entrance,entranceExpired;
        public int entranceStart;
        public bool EntranceTrial => Lesson && entrance;
        public string EntranceStage => lessonAttempt==0 ? "RECEIVE" : lessonAttempt==1 ? "MOVE" : "RECOVER";
        public string EntranceCue => lessonAttempt==0 ? "Receive   /   Tap Touch to settle" :
            lessonAttempt==1 ? "Movement   /   Slide Touch forward" : "Recovery   /   Get goal-side";
        public bool EntrancePassed => finished && decisions>0 && !entranceExpired &&
            (lessonAttempt==0 ? owner==User && (lastMove==MatchAction.Cushion || lastMove==MatchAction.Shield) :
             lessonAttempt==1 ? owner==User && squad[User].y-entranceStart>=1000 :
             owner==User || owner==18 && squad[User].y+500<squad[18].y &&
                Math.Abs(squad[User].x-squad[18].x)<2300 && squad[User].y<entranceStart-500);

        internal static FullMatch Entrance(int seed,int step,int round)
        {
            var g=Start(seed,step==3 ? Situation.Press : Situation.Escape);
            g.entrance=true;
            g.lessonAttempt=step-1;
            g.lessonSession=step==1 ? 4 : step==2 ? 8 : 5;
            g.careerLoadout=true;
            int side=round%2==1 ? 1 : -1;
            int start=side*(8000+(round-1)*450);
            if(step==3)
            {
                g.Place(User,start,11500);
                g.Place(18,start+side*800,11100);
                g.Claim(18);
            }
            else
            {
                g.Place(User,start,36600);
                g.Place(14,start+side*2500,38000);
                if(step==1)
                {
                    g.pending=false;
                    g.Place(7,start-side*4500,33900);
                    g.Claim(7);
                    g.Launch(MatchAction.Pass,User);
                }
                else g.Claim(User);
            }
            g.entranceStart=g.squad[User].y;
            return g;
        }

        void StepEntrance()
        {
            if(finished) return;
            if(decisions==0 && tick<3*Hz && restart==Restart.None && owner<11) return;
            if(decisions>0 && !pending && restart==Restart.None && tick<4*Hz &&
                (lessonAttempt==2 ? tick-challengeStart<30 : owner==User && tick-controlStart<40)) return;
            finished=true;
            defending=pending=false;
        }
    }
}
