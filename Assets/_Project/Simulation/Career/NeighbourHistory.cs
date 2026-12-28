using System;

namespace Touchline.Domain
{
    [Serializable]
    public struct NeighbourMemory
    {
        public int metAt,path;
        public bool finished;
        public bool CanMeet(int now,int gap) => path==0 || finished && (now-metAt)/3>=gap;
        public bool Valid(int now) => path==0 ? metAt==0 && !finished :
            (path==1 || path==2) && metAt>0 && metAt%3==1 && metAt<now;
    }

    [Serializable]
    public struct NeighbourHistory
    {
        public int version;
        public NeighbourMemory bea,sol,kit;
        public bool Valid(int now) => version==1 && bea.Valid(now) && sol.Valid(now) && kit.Valid(now);
    }

    public sealed partial class AcademyWeek
    {
        public NeighbourHistory neighbours=new() {version=1};
    }

    public sealed partial class StreetEncounter
    {
        public int PreviousPath {get; private set;}
        public bool Returning => PreviousPath!=0;
        public bool HasStory {get; private set;}
        public string Alternative => !HasStory ? null : area switch {
            District.Cafe => Returning ? "Take a walk with Bea" : "Help Bea close up",
            District.Pier => Returning ? "Walk back with Sol" : "Film the ferry crew",
            District.Market => Returning ? "Pack up with Kit" : "Run the route for Kit",
            _ => null
        };
        public int AlternativeSession => Returning || area==District.Cafe ? 1 : area==District.Pier ? 11 : 7;

        public string Answer(bool other) => (area,PreviousPath,other) switch {
            (District.Cafe,0,false) => "There! He goes when the fullback looks away. I’ll dig out the second leg.",
            (District.Cafe,0,true) => "Thanks for stacking those chairs. Next time you’re in, I’ll show you what we do with the floor space.",
            (District.Pier,0,false) => "That knot will hold. Come back when the ferry’s in. I’ve got a ball in the cabin.",
            (District.Pier,0,true) => "Look how they pass that line without a word. Let’s see if your teammates can read a signal like that.",
            (District.Market,0,false) => "Keep the wide shot, then. I’ll cut the two angles together for you.",
            (District.Market,0,true) => "You got all the way back into frame! Come by once I’ve slowed it down.",
            (_,_,true) => "You stayed even when we put the ball away. That means a lot.",
            (District.Cafe,1,_) => "You spotted the decoy before the commentator did!",
            (District.Cafe,2,_) => "Same time next week? The kids have already named a move after you.",
            (District.Pier,1,_) => "Straight through the gap. Lucky for you, I left the fishing net at home.",
            (District.Pier,2,_) => "One nod, one pass. Just like the crew.",
            (District.Market,1,_) => "Now you can see the moment the defender loses you.",
            _ => "That first step makes all the difference. Keep the clip."
        };

        // A due invitation waits for a free venue and an affordable drill. Ties use a local draw.
        static StreetEncounter ReturnVisit(AcademyWeek w,CityPack pack,GlasswaterGuide guide,uint seed)
        {
            StreetEncounter result=null;
            int count=0;
            void TryHost(NeighbourMemory memory,District area,string host,string line,string reply,int drill)
            {
                if(memory.path==0 || memory.finished || (w.slot-memory.metAt)/3<pack.rules.quietDays ||
                    guide.Highlight(area) || !w.Available(drill)) return;
                if(WorldDraw.Roll(ref seed,++count)==0)
                    result=new StreetEncounter(w,area,null,host,line,reply,drill){PreviousPath=memory.path};
            }
            var history=w.neighbours;
            if(history.bea.path==1)
                TryHost(history.bea,District.Cafe,"Bea","Found the second leg! Same winger, same run. This time he never gets the ball. Who’s behind him?","Scan for the second runner",5);
            else
                TryHost(history.bea,District.Cafe,"Bea","Remember those chairs we stacked? The kids turn this place into a futsal court. They need one more.","Join their passing game",13);
            if(history.sol.path==1)
                TryHost(history.sol,District.Pier,"Sol","Your knot held through the night. I’ve set up two cones on the quay. Can you get it through with your other foot?","Try the far gate",6);
            else
                TryHost(history.sol,District.Pier,"Sol","I showed the crew your film. They reckon a glance is enough to call for a cross. Shall we try it?","Practise the signal",3);
            if(history.kit.path==1)
                TryHost(history.kit,District.Market,"Kit","I synced both cameras. Watch the wide shot until the cross, then switch. Where would you take your first touch?","Rehearse the first touch",4);
            else
                TryHost(history.kit,District.Market,"Kit","Here’s your run in slow motion. See that little pause before you turn? Race the clip this time.","Race your old start",8);
            return result;
        }

        public bool Join(AcademyWeek w,AcademyCatalogue catalogue,CityPack pack,bool other=false)
        {
            if(w.slot!=slot || other && Alternative==null) return false;
            var current=new GlasswaterGuide(w,catalogue,pack).encounter;
            if(current==null || current.area!=area || current.speaker!=speaker || current.session!=session ||
                current.HasStory!=HasStory || current.person?.id!=person?.id || current.PreviousPath!=PreviousPath ||
                !w.Book(slot,other ? AlternativeSession : session)) return false;
            if(HasStory)
            {
                var memory=new NeighbourMemory {metAt=slot,path=Returning ? PreviousPath : other ? 2 : 1,finished=Returning};
                switch(area)
                {
                    case District.Cafe: w.neighbours.bea=memory; break;
                    case District.Pier: w.neighbours.sol=memory; break;
                    case District.Market: w.neighbours.kit=memory; break;
                }
            }
            w.last=speaker+"   /   "+(other ? Alternative : reply)+"   ·   "+w.last;
            return true;
        }
    }
}
