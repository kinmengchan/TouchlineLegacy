using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class TechniqueFilm
    {
        [Serializable]
        public struct Frame
        {
            public int playerX,playerY,markerX,markerY,ballX,ballY,height;
        }
        public int generation,year,seed;
        public Technique move;
        public string cue;
        public List<Frame> frames=new();

        // A family clip follows one marker and faces upfield in either half.
        public int markerSlot,startTick;
        public bool closing;
        public static TechniqueFilm BeginMoment(FullMatch g,int marker=-1)
        {
            var p=g.squad[FullMatch.User];
            if(marker<0) marker=g.Nearest(1,new Point(p.x,p.y),11);
            if(marker<12 || marker>=22) return null;
            var m=g.squad[marker];
            var clip=new TechniqueFilm {seed=g.seed,markerSlot=marker,startTick=g.tick,
                closing=(long)(m.x-p.x)*m.vx+(long)(m.y-p.y)*m.vy<0};
            clip.SampleMoment(g);
            return clip;
        }

        public void SampleMoment(FullMatch g)
        {
            if(markerSlot<12 || markerSlot>=22 || seed!=g.seed || frames==null || frames.Count>=21 ||
                g.tick-startTick!=frames.Count*2) return;
            int d=g.Direction(0);
            var p=g.squad[FullMatch.User];
            var m=g.squad[markerSlot];
            var b=g.TouchPoint;
            frames.Add(new Frame {playerX=p.x*d,playerY=p.y*d,markerX=m.x*d,markerY=m.y*d,
                ballX=b.X*d,ballY=b.Y*d,height=g.height});
        }

        public void Record(FullMatch g)
        {
            if(frames.Count>=182) return;
            var p=g.squad[FullMatch.User];
            var m=g.squad[g.lessonSession==2 ? 11 : 14];
            var ball=g.TouchPoint;
            frames.Add(new Frame { playerX=p.x,playerY=p.y,markerX=m.x,markerY=m.y,
                ballX=ball.X,ballY=ball.Y,height=g.height });
        }
    }

    public sealed partial class AcademyWeek
    {
        public List<TechniqueFilm> films=new();
        public bool CanStudy(TechniqueFilm film) => film!=null && films.Contains(film) &&
            generation>1 && film.generation==generation-1 && Season==1 && skillBook.familyAccess==0 &&
            !skillBook.independent && skillBook.activeSlot<0 && !skillBook.Ready(film.move);

        public bool Study(TechniqueFilm film)
        {
            if(!CanStudy(film)) return false;
            skillBook.familyAccess=TechniqueBook.Bit(film.move);
            skillBook.feedback="Family lesson   /   "+TechniqueBook.Names[(int)film.move]+" trial open";
            return true;
        }

        public bool TrainIndependently()
        {
            if(!films.Exists(CanStudy)) return false;
            skillBook.independent=true;
            return true;
        }

        internal void PassArchive(AcademyWeek child)
        {
            child.films=new List<TechniqueFilm>(films);
            // Older careers have mastery records but no saved movement samples.
            for(int i=0;i<TechniqueBook.Count;i++)
            {
                var id=(Technique)i;
                if(!skillBook.Has(id) || skillBook.Rank(id)!="Mastered" ||
                    films.Exists(f=>f.generation==generation && f.move==id)) continue;
                child.films.Add(new TechniqueFilm { generation=generation,year=Year,move=id,cue=TechniqueBook.Hint[i] });
            }
        }

        public static TechniqueFilm Demonstration(Technique id)
        {
            var demo=new AcademyWeek { slot=1,ratings=new int[24] };
            Array.Fill(demo.ratings,64);
            demo.skillBook.activeSlot=1;
            int index=(int)id;
            var g=demo.Attempt(TechniqueBook.Session[index],index,0);
            g.recordLesson=true;
            g.footage.Record(g);
            if(id==Technique.Feint) g.Choose(MatchAction.Feint,900,600);
            else if(id==Technique.Curl || id==Technique.Chip)
                g.Choose(MatchAction.Shoot,-730,580,66,id==Technique.Curl ? ShotMethod.Finesse : ShotMethod.Chip);
            else g.ChooseDribble((DribbleMove)index,id==Technique.StopGo ? -900 : 900,600);
            for(int i=0;i<360 && !g.finished;i++) g.Step();
            return g.footage;
        }
    }
}
