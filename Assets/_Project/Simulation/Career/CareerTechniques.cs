using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    // Stable bit positions in both career saves and match snapshots.
    public enum Technique { Feint, Stepover, Cut, StopGo, Curl, Chip }

    [Serializable]
    public sealed class TechniqueBook
    {
        public const int Count=6;
        public static readonly string[] Names={"Body feint","Step-over","Directional cut","Stop and go","Curled finish","Chip"};
        public static readonly int[] Session={5,9,4,9,2,2};
        public static readonly int[] Required={2,3,2,2,2,3};
        public static readonly string[] Hint={
            "Draw the marker, then exit the other way with Feint.",
            "Slide up from Feint. Start early to get past the marker.",
            "Slide up-left from Feint. Cut across the free side.",
            "Slide up-right from Feint. Leave room to accelerate.",
            "Choose Finesse and bend into the open corner.",
            "Choose Chip and lift the ball over the advancing keeper."
        };
        public int version=3,learned,equipped,mirrored;
        public int familyAccess;
        public bool independent;
        public TechniqueFilm pendingFilm;
        public int mentorAccess;
        public bool mentorSession;
        public static string MentorStory(Technique id) => id switch {
            Technique.Stepover=>"court2", Technique.Curl=>"partner0", Technique.Chip=>"partner1", _=>null
        };
        public static string CoachCue(Technique id) => id switch {
            Technique.Stepover=>"The court coach points at the defender’s front foot. Circle the ball as they plant, then burst past the other shoulder.",
            Technique.Curl=>"Your striker sets a screen. Pick Finesse and start the ball wide of the blocker so it bends back inside the post.",
            Technique.Chip=>"The striker draws the keeper off the line. Choose Chip and lift it early, before the keeper reaches you.",
            _=>Hint[(int)id]
        };
        public int[] sessions=new int[14],best=new int[Count];
        public List<int> credits=new();
        public int activeSlot=-1,activeAttempt,activeSession,activeSkill=-1;
        public string feedback="";
        public static int Bit(Technique id) => 1<<(int)id;
        public bool Has(Technique id) => (learned&Bit(id))!=0;
        public bool Equipped(Technique id) => (equipped&Bit(id))!=0;
        public int Uses(Technique id)
        {
            int count=0;
            foreach(int key in credits) if(key%Count==(int)id) count++;
            return count;
        }
        public bool Ready(Technique id) => ((mentorAccess|familyAccess)&Bit(id))!=0 || sessions[Session[(int)id]]>=Required[(int)id];
        public bool MirrorDue(Technique id) => Has(id) && Uses(id)>=6 && (mirrored&Bit(id))==0;
        public string Rank(Technique id) => !Has(id) ? Ready(id) ? "Trial open" : "Training" :
            Uses(id)<3 ? "Learned" : Uses(id)<6 || MirrorDue(id) ? "Reliable" : "Mastered";
        public int Slots
        {
            get { int n=0; for(int i=0;i<Count;i++) if(Equipped((Technique)i)) n++; return n; }
        }
        public bool Toggle(Technique id)
        {
            if((uint)id>=Count || !Has(id) || !Equipped(id) && Slots>=3) return false;
            equipped^=Bit(id);
            return true;
        }
        public void Credit(int slot,int successes)
        {
            for(int i=0;i<Count;i++)
            {
                int key=slot*Count+i;
                if((successes&equipped&learned&(1<<i))!=0 && !credits.Contains(key)) credits.Add(key);
            }
        }
        public string Lineup()
        {
            var names=new List<string>();
            for(int i=0;i<Count;i++) if(Equipped((Technique)i)) names.Add(Names[i]);
            return names.Count==0 ? "Base moves" : string.Join("  ·  ",names);
        }
    }

    public sealed partial class AcademyWeek
    {
        public TechniqueBook skillBook=new();

        public bool MentorAvailable(Technique id)
        {
            string story=TechniqueBook.MentorStory(id);
            return story!=null && journal.Contains(story) && !skillBook.Ready(id) && !skillBook.Has(id);
        }

        public FullMatch BookLesson(int expected,int session,int trial=-1,bool mentor=false)
        {
            var book=skillBook;
            if(book.activeSlot>=0 || trial< -1 || trial>=TechniqueBook.Count ||
                Array.IndexOf(TechniqueBook.Session,session)<0) return null;
            var id=(Technique)trial;
            if(mentor && !MentorAvailable(id)) return null;
            if(trial>=0 && (TechniqueBook.Session[trial]!=session || !mentor && !book.Ready(id) ||
                book.Has(id) && !book.MirrorDue(id))) return null;
            if(!Book(expected,session)) return null;
            book.pendingFilm=null;
            book.mentorSession=mentor;
            book.activeSlot=expected;
            book.activeAttempt=0;
            book.activeSession=session; book.activeSkill=trial;
            return Attempt(session,trial,0);
        }

        FullMatch Attempt(int session,int trial,int wins)
        {
            int attempt=skillBook.activeAttempt;
            bool mirror=trial>=0 && skillBook.MirrorDue((Technique)trial);
            int side=(attempt==1 ? -1 : 1)*(mirror ? -1 : 1);
            var g=FullMatch.Start(872101+skillBook.activeSlot*3+attempt,
                session==2 ? Situation.OneOnOne : Situation.Escape);
            g.mentorAttempt=skillBook.mentorSession;
            g.lessonSession=session; g.lessonSkill=trial; g.lessonSlot=skillBook.activeSlot;
            g.lessonAttempt=attempt; g.lessonWins=wins;
            g.dribbling=ratings[5]; g.agility=ratings[11]; g.balance=ratings[12];
            g.finishing=ratings[4]; g.composure=ratings[18];
            g.SetRunner(FullMatch.User+1,ratings[9],ratings[10]);
            g.squad[FullMatch.User].x=g.x=side*(session==2 ? 1800 : 8000);
            int gap=(mirror ? 1250 : 1550)+attempt*130;
            g.squad[14].x=g.x+side*gap;
            g.squad[14].y=g.y+(session==2 ? 3600 : 1250);
            if(session==2)
            {
                g.squad[11].x=side*(attempt==2 ? -650 : 650);
                g.squad[11].y=trial==(int)Technique.Chip ? 46400+attempt*350 : 49400;
            }
            if(trial>=0)
            {
                g.footage=new TechniqueFilm { generation=generation,year=Year,move=(Technique)trial,
                    seed=g.seed,cue=TechniqueBook.Hint[trial] };
                g.recordLesson=mirror;
                if(mirror) g.footage.Record(g);
            }
            return g;
        }

        public bool ResolveLesson(FullMatch g,out FullMatch next)
        {
            next=null;
            var b=skillBook;
            if(g==null || !g.Lesson || !g.finished || g.lessonSkill!=b.activeSkill || g.lessonSession!=b.activeSession || g.lessonSkill< -1 || g.lessonSkill>=TechniqueBook.Count ||
                Array.IndexOf(TechniqueBook.Session,g.lessonSession)<0 || b.activeSlot<0 || b.activeSlot!=g.lessonSlot ||
                b.activeAttempt!=g.lessonAttempt || g.seed!=872101+b.activeSlot*3+b.activeAttempt) return false;
            if(g.mentorAttempt!=b.mentorSession) return false;
            if(b.mentorSession)
            {
                var id=(Technique)g.lessonSkill;
                if(g.LessonPassed) b.mentorAccess|=TechniqueBook.Bit(id);
                last=b.feedback=TechniqueBook.Names[(int)id]+"  ·  "+(g.LessonPassed ?
                    "Mentor trial open" : TechniqueBook.CoachCue(id));
                b.mentorSession=false;
                b.activeSlot=-1; b.activeSession=0; b.activeSkill=-1;
                return true;
            }
            if(g.recordLesson && g.LessonPassed && g.footage?.frames?.Count>1)
                b.pendingFilm=g.footage;
            int wins=g.lessonWins+(g.LessonPassed ? 1 : 0);
            if(++b.activeAttempt<3)
            {
                next=Attempt(g.lessonSession,g.lessonSkill,wins);
                return true;
            }
            b.activeSlot=-1; b.activeSession=0; b.activeSkill=-1;
            int i=g.lessonSkill;
            string status;
            if(i<0)
            {
                if(wins>=2) b.sessions[g.lessonSession]++;
                status=wins>=2 ? Sessions[g.lessonSession].name+" complete" : g.LessonCue;
            }
            else
            {
                var id=(Technique)i;
                b.best[i]=Math.Max(b.best[i],wins);
                if(wins>=2)
                {
                    if(b.Has(id))
                    {
                        b.mirrored|=TechniqueBook.Bit(id);
                        if(b.pendingFilm?.frames?.Count>1 && b.pendingFilm.move==id)
                            films.Add(b.pendingFilm);
                    }
                    b.learned|=TechniqueBook.Bit(id);
                }
                status=TechniqueBook.Names[i]+"  ·  "+(wins>=2 ? b.Rank(id) : TechniqueBook.Hint[i]);
            }
            b.pendingFilm=null;
            last=b.feedback=wins+"/3  ·  "+status;
            return true;
        }
    }
}
