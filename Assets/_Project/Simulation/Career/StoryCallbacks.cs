using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class StoryCallback
    {
        public string id,title,request,reply,score;
        public int drill,due,season,round;
        public bool trained;
        public bool Resolved => !string.IsNullOrEmpty(reply);
        public StoryCallback Copy() => (StoryCallback)MemberwiseClone();

        public string Letter => id switch {
            "court2"=>"The captain chalked your wall pass on the court. The kids call it the grass trick.",
            "court3"=>"The scout sent back a stopwatch sketch. Three strides circled in red.",
            "press2"=>"The reporter added your correction to the replay. The runner gets a credit now.",
            "press3"=>"The captain slipped you the next marking sheet before the team meeting.",
            "film2"=>"A new name in the family album. Your aunt recognised the runner.",
            "film3"=>"The school sent a clip of the whole class trying your first touch.",
            "partner2"=>"Your striker left a strip of tape on the near post. Same spot tomorrow.",
            "partner3"=>"The midfielder saved the cutback drill under both your names.",
            "rail2"=>"A return ticket came in the post. Next trip is on the trialist.",
            "rail3"=>"Your captain drew the fullback’s turn on the back of a ticket.",
            "shirt2"=>"Someone stitched the date of your finishing session inside the old shirt.",
            "shirt3"=>"The youth team put a shoulder check into their warm-up.",
            "move2"=>"A note from the other dugout asks for a rematch at training.",
            "move3"=>"Your fullback drew two arrows on the tactics board. Yours starts the move.",
            "home2"=>"At breakfast your family had three different versions of that run.",
            "home3"=>"The academy saved your voiceover for the next intake.",
            _=>"Your training is in the family record."
        };

        public static StoryCallback From(AcademyCatalogue.Story e,int played)
        {
            StoryCallback Path(int session,string text) => new StoryCallback {
                id=e.id,title=e.title,drill=session,request=text,due=played+1
            };
            return e.id switch {
                "court2"=>Path(13,"The court captain wants that wall pass on grass. Rehearse the return."),
                "court3"=>Path(8,"The scout wrote down your first three strides. Work on the burst past a fullback."),
                "press2"=>Path(11,"Your interview is public. Watch the footage and check what the camera left out."),
                "press3"=>Path(5,"The captain kept your comments in the room. Check the runner behind you before the next cross."),
                "film2"=>Path(12,"The reel stays in the family. Ask who made the run outside the frame."),
                "film3"=>Path(4,"At the screening a schoolkid spotted the trap. Practise taking the ball across your body."),
                "partner2"=>Path(3,"Your striker taps the near post. Rehearse the early ball before the centre back sets."),
                "partner3"=>Path(13,"Your striker checks away. Wait for the midfielder before you cut it back."),
                "rail2"=>Path(1,"The trialist got home safely. Recover from the long trip before you face each other."),
                "rail3"=>Path(11,"The captain saved you a seat. Study how their fullback turns."),
                "shirt2"=>Path(2,"The old team wants a goal in that shirt. Practise the finish you grew up watching."),
                "shirt3"=>Path(5,"Your youth group wants to copy the blindside run. Show them the glance that starts it."),
                "move2"=>Path(9,"The rival coach expects pressure from behind. Practise holding your ground."),
                "move3"=>Path(3,"The young fullback wants another overlap. Agree where the cross should land."),
                "home2"=>Path(12,"Over dinner, ask your family which run they remember from your debut."),
                "home3"=>Path(11,"Leave a video lesson for the next generation. Find the run that pulled a defender away."),
                _=>null
            };
        }
    }

    public sealed partial class AcademyWeek
    {
        public int storyVersion=1,catchUpEnd;
        public bool hideStoryHints;
        public List<StoryCallback> callbacks=new();
        public string parentStory;
        // Only bind the catalogue at runtime. Persist stable event IDs across catalogue edits.
        [NonSerialized] public AcademyCatalogue.Story[] invitations;
        public List<string> missedOnce=new(),locationHints=new();
        public bool ShowLocation(string id) => !hideStoryHints && locationHints.Contains(id);
        void MissInvitations(string accepted=null)
        {
            if(invitations==null) return;
            foreach(var e in invitations)
            {
                if(e.id==accepted || locationHints.Contains(e.id) || !Eligible(e)) continue;
                if(missedOnce.Contains(e.id)) locationHints.Add(e.id);
                else missedOnce.Add(e.id);
            }
        }
        public bool CatchingUp => slot<catchUpEnd;
        public bool CanCatchUp => Age>=18 && Day==6 && !Choosing && !PassingShirt && !Assessing &&
            !CatchingUp && !Matchday && journal.Count<40;
        public bool DelayRetirement(int expected)
        {
            if(slot!=expected || !CanCatchUp) return false;
            catchUpEnd=slot+21;
            return true;
        }

        public bool StoryReady(AcademyCatalogue.Story e) =>
            !journal.Contains(e.id) && !Array.Exists(e.excludes,journal.Contains) &&
            (e.requiresAny.Length==0 || Array.Exists(e.requiresAny,journal.Contains));

        public bool AwaitingReview => callbacks.Exists(t=>!t.Resolved);
        void ReviewStories(FullMatch match,bool bench)
        {
            foreach(var t in callbacks)
            {
                if(t.Resolved || played+1<t.due) continue;
                if(bench && played+1==t.due && Round+1<SeasonGames) continue;
                t.round=Round+1;
                t.season=Season;
                string mine=Signed ? Team(0) : "Glasswater", other=Signed ? Team(Opponent) : "Visitors";
                t.score=$"{mine} {match.goals[0]}–{match.goals[1]} {other}";
                string evidence=bench ? "You watched from the bench." :
                    t.drill==2 ? $"You scored {match.scored}." :
                    t.drill==5 || t.drill==9 ? $"You made {match.tackles} tackles and lost the ball {match.losses} times." :
                    $"Completed passes   /   {match.completed}";
                t.reply=evidence+(t.trained ? "\n"+t.Letter : "\nYou missed the session. Try it in a free slot.");
            }
        }
    }
}
