using System;

namespace Touchline.Domain
{
    public sealed partial class FullMatch
    {
        public bool careerLoadout,cyanBoots;
        public int equippedMoves,successfulMoves,duelRival=-1,duelStartX,duelStartY;
        public int lessonSession,lessonSkill=-1,lessonAttempt,lessonWins,lessonSlot;
        public bool Lesson => Practice && lessonSession>0;
        public bool Allows(Technique id) => !careerLoadout || (equippedMoves&TechniqueBook.Bit(id))!=0;
        public bool AllowsShot(ShotMethod style) => style==ShotMethod.Chip ? Allows(Technique.Chip) :
            style!=ShotMethod.Finesse || Allows(Technique.Curl);
        public bool HasVariants => Allows(Technique.Stepover) || Allows(Technique.StopGo) || Allows(Technique.Cut);
        public string LessonCue => EntranceTrial ? EntranceCue : lessonSkill>=0 ? TechniqueBook.Hint[lessonSkill] :
            lessonSession==2 ? "Score past the keeper" : lessonSession==5 ? "Scan and complete a pass" :
            lessonSession==9 ? "Shield away from the marker" : "Carry into the open lane";
        public bool LessonPassed => EntranceTrial ? EntrancePassed : lessonSkill>=0 ? (successfulMoves&(1<<lessonSkill))!=0 :
            lessonSession==2 ? scored>0 : lessonSession==5 ? completed>0 && lessonScanned :
            owner==User && (lessonSession==9 ? lastMove==MatchAction.Shield && tick-controlStart>=12 :
                lastMove==MatchAction.Carry && y>36600+350);
        public bool lessonScanned,mentorAttempt,recordLesson;
        public TechniqueFilm footage=new();

        void RecordBreak()
        {
            if(lastMove!=MatchAction.Feint || duelRival<12 || duelRival>=22 || owner!=User || delegated) return;
            // Cross the marker's plane along the actual exit, including a lateral cut.
            var marker=squad[duelRival];
            int dx=x-duelStartX,dy=y-duelStartY;
            if(dy*Direction(0)<120 || GapTo(duelRival)<720 ||
                (long)dx*(x-marker.x)+(long)dy*(y-marker.y)<=0) return;
            successfulMoves|=1<<(int)dribbleMove;
        }

        public void Step()
        {
            int before=tick;
            StepPlay();
            if(reviewingCarryV1 && (owner!=User && !touchRace || pending || finished || interval || restart!=Restart.None))
            {
                if(owner==User && restart==Restart.None && pending) carryKeepsV1++;
                reviewingCarryV1=false;
            }
            if(EntranceTrial) { StepEntrance(); return; }
            if(recordLesson && tick!=before && (tick%2==0 || pending || finished)) footage.Record(this);
            if(!Lesson || decisions==0 || finished) return;
            if(pending || restart!=Restart.None || owner>=11 || completed>0 || tick>=6*Hz)
            {
                pending=false;
                finished=true;
            }
        }
    }
}
