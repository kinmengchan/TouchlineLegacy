using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class TeamTalk
    {
        public int round,drill,choice,deadline;
        public bool trained,kept;
        public string person,title,score,incident,line,plan,alternative,response,reply;
        public TeamTalk Copy() => (TeamTalk)MemberwiseClone();
        public bool Answered => choice>0;
        public bool Resolved => !string.IsNullOrEmpty(reply);

        internal static TeamTalk Create(int round,int games,FullMatch g,string score,bool rivalry)
        {
            var talk=new TeamTalk {round=round,score=score};
            // The newest entry is usually the whistle. Keep a real football incident.
            for(int n=0;n<Math.Min(g.eventCount,g.highlights.Length);n++)
            {
                var entry=g.highlights[(g.eventCount-1-n)%g.highlights.Length];
                if(string.IsNullOrEmpty(entry)) continue;
                if(entry.Contains("Goal ·") || entry.Contains("Saved") || entry.Contains("Blocked") ||
                    entry.Contains("intercepted") || entry.Contains("Foul") || entry.Contains("Parried"))
                {
                    talk.incident=entry;
                    break;
                }
            }
            void Scene(string speaker,string name,string words,int practice,string accept,string other,string answer)
            {
                talk.person=speaker; talk.title=name; talk.line=words; talk.drill=practice;
                talk.plan=accept; talk.alternative=other; talk.response=answer;
            }
            if(round==1)
                Scene("owen","The first shirt",g.scored>0 ?
                    "Keep the shirt. You earned that goal. Now tell me what you saw before the ball arrived." :
                    g.completed==0 ? "That first pass never came off. Next time, look over your shoulder before the ball arrives." :
                    "I counted "+g.completed+(g.completed==1 ? " completed pass." : " completed passes.")+" Tomorrow I want to see where you look before the ball comes.",
                    5,"I’ll practise checking my shoulder.","Let me prove it in the next game.",
                    "You looked up before the ball came. That buys you half a second.");
            else if(round==2)
                Scene("adi","Two taps on the boot",g.completed>0 ?
                    "I saw you looking inside. Two taps on my boot means play it straight back. Can we try that tomorrow?" :
                    "We barely found each other. Give me ten minutes on the training pitch. I’ve got a signal for you.",
                    13,"Show me the signal.","I’ll find you without a signal.",
                    "Two taps and you were already moving. Let’s keep that one between us.");
            else if(round==3)
                Scene("malik","One hook, two shirts",g.goals[0]<g.goals[1] ?
                    "We lost and the coach is looking at my side of the bench. Want to work on that first touch together?" :
                    "There’s still only one spot on the right. We could help each other or make the coach choose.",
                    4,"Let’s work on our first touch.","Race you for the starting spot.",
                    "That turn you showed me worked. I owe you one.");
            else if(round==4)
                Scene("owen","The review room",g.losses>0 ?
                    $"You lost possession {g.losses} times today. Let’s watch the first one together. What could you have done earlier?" :
                    "You kept the ball today. I want the others to see why. Will you help me pick a moment from the game?",
                    11,"I’ll come to the film room.","Judge me on the next match.",
                    "I kept your notes. You spotted something I missed.");
            else if(round==Math.Max(5,games/3))
                Scene("adi","The empty flank","The fullback follows you all the way out. If you pull him wide, I can run through the gap.",
                    3,"Meet me for crossing practice.","I’ll try it in the game first.",
                    "We’ve got the timing. Next time I’ll make the run a step earlier.");
            else if(round==games/2)
                Scene("malik","Halfway home",rivalry ?
                    "Still racing me for the shirt? There’s a spare lane at training. We could push each other." :
                    "The scouts are back. Fancy doing some sprints together before they get here?",
                    8,"We’ll push each other.","Let the scouts pick a winner.",
                    "You waited at the line for me. I won’t forget that.");
            else if(round==games*3/4)
                Scene("owen","Heavy legs","I saw the way you walked off. You can take a recovery session or convince me you’re still sharp.",
                    1,"I’ll take the recovery session.","Let my passing do the talking.",
                    "Good call. You’ll need those legs for the run-in.");
            else if(round==games-1)
                Scene("adi","One last run","Remember our first week? Tomorrow could be our last session together. One more passing drill?",
                    13,"Same time, same pitch.","Let’s save it for the last match.",
                    "I wrote our signal on the back of the team photo. Keep it.");
            return talk.person==null ? null : talk;
        }
    }

    public sealed partial class AcademyWeek
    {
        public List<TeamTalk> talks=new();
        public string familyNote;
        public bool hideTalkHints;
        public int PromisesKept => talks.FindAll(t=>t.Resolved && t.kept).Count;
        public TeamTalk LatestTalk => talks.Count==0 ? null : talks[talks.Count-1];
        public TeamTalk Invitation => Signed && Season==1 && !Matchday && !PassingShirt && !Assessing &&
            LatestTalk!=null && !LatestTalk.Answered && LatestTalk.round==Round ? LatestTalk : null;

        public TeamTalk LastResponse => talks.FindLast(t=>t.Resolved && t.deadline==played);
        public bool AnswerTalk(int expected,int round,int choice)
        {
            var talk=Invitation;
            if(slot!=expected || talk==null || talk.round!=round || choice<1 || choice>3) return false;
            if(choice==3) { talks.RemoveAt(talks.Count-1); return true; }
            talk.choice=choice;
            talk.deadline=played+1;
            if(talk.person=="malik" && choice==2)
                city.TeamConnection(talk.person,true);
            return true;
        }

        void RecordTeamTraining(int id)
        {
            var talk=LatestTalk;
            if(talk!=null && talk.choice==1 && !talk.Resolved && talk.drill==id) talk.trained=true;
        }

        void DressingRoom(FullMatch g,bool bench)
        {
            if(!Signed) return;
            ResolveRoom(g,bench);
            if(Season!=1) return;
            var previous=LatestTalk;
            if(previous!=null && !previous.Answered) talks.RemoveAt(talks.Count-1);
            if(previous!=null && previous.Answered && !previous.Resolved && previous.deadline==played+1)
            {
                bool race=previous.person=="malik" && previous.choice==2;
                bool earned=previous.choice==1 ? previous.trained : !bench && (race ? g.scored>0 : g.completed>=3);
                previous.kept=earned;
                if(!earned && (!bench || previous.choice==1)) BreakWord();
                if(earned)
                {
                    if(previous.person=="owen" || race) trust++;
                    if(!race) city.TeamConnection(previous.person,false);
                    previous.reply=previous.choice==1 ? previous.response : race ?
                        "That goal gives you the edge. I’m still coming for that shirt." :
                        $"You completed {g.completed} passes. You kept your word.";
                    previous.reply+=previous.person=="owen" || race ? "   ·   +1 coach trust" : "   ·   Bond strengthened";
                }
                else previous.reply=previous.choice==1 ? "We missed our session. Let’s find another day." :
                    bench ? "You never got on. We’ll settle this another time." :
                    race ? "No goal today. I’m still in the race." : "We needed three passes. Let’s try again at training.";
                RememberTalk(previous,Team(0));
            }
            if(bench) return;
            var next=TeamTalk.Create(Round+1,SeasonGames,g,$"{Team(0)}  {g.goals[0]}–{g.goals[1]}  {Team(Opponent)}",
                city.Find("malik").teamRival);
            if(next!=null) talks.Add(next);
        }
    }
}
