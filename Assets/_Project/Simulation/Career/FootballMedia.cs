using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class MediaRules
    {
        public int reputationLimit,passTarget,passReward,passPenalty,goalReward,goalPenalty;
    }

    public enum PressAnswer { Pending, Decline, Create, Score }

    [Serializable]
    public sealed class MatchReport
    {
        public int slot,year,goals,passes,result,change;
        public bool bench,away,shootout,rivalry;
        public string competition,club,rival,score,outcome,quote,sponsorUpdate;
        public PressAnswer answer;
        public TerraceReply reply;
        public string Headline => bench ? club+" leave No. 7 on the bench" :
            goals>=2 ? $"No. 7 hits {goals} for {club}" :
            goals>0 && result<0 ? "No. 7 strikes in defeat for "+club :
            goals>0 && result==0 ? "No. 7 on target as "+club+" draw" :
            goals>0 ? "No. 7 on the scoresheet as "+club+" win" :
            result>0 ? club+" get past "+rival :
            result<0 ? rival+" beat "+club : club+" and "+rival+" finish level";
        public string Reaction => bench ? "Hope the gaffer gives the kid a run next time." :
            shootout ? result>0 ? "I could barely watch those penalties. We’re through!" :
                "All that work and it comes down to penalties. Gutted." :
            result>0 ? away ? "The whole carriage is singing on the way back!" :
                goals>0 ? "You could hear the stand erupt down by the river." : "The home end is still bouncing!" :
            result<0 ? away ? "That’s a long journey home. See you at the next one." :
                "A hard one to watch from the stands today. We go again." :
            goals>0 ? "One more like that from No. 7 and we’d have had it." :
                "So close. One more chance was all we needed.";
        public string Question => goals>0 ? "You found the net today. Can you do it again?" :
            result<0 ? "What will you do differently when you get back out there?" :
            result==0 ? "What could turn a draw into a win next time?" :
            "The team got the result. What can the fans expect from you next time?";
        public string Fan => bench ? "I kept watching the bench. When will we see No. 7 again?" :
            goals>1 ? $"I brought a friend to watch No. 7. We got {goals} goals from one player!" :
            goals==1 && result<0 ? "That goal got us singing again. Shame about the result." :
            goals==1 ? "Lost my voice when No. 7 scored. Worth it." :
            passes>0 ? $"Counted {passes} completed "+(passes==1 ? "pass" : "passes")+" from No. 7. Keep looking for that runner." :
            result>0 ? "Love the win. Still want to see more of our winger." :
            "We need to get No. 7 into the game earlier.";
    }

    [Serializable]
    public sealed partial class FootballMedia
    {
        public int version=2,reputation;
        public List<MatchReport> reports=new();
        public PressAnswer promise;
        public int target,reward,penalty,limit;
        public MatchReport Latest => reports.Count==0 ? null : reports[0];

        internal bool Valid => version==2 && stories!=null && stories.Count<=StoryLimit &&
            stories.TrueForAll(b=>b!=null && b.Valid) && reports!=null && reports.Count<=6 &&
            reports.TrueForAll(r=>r!=null && r.reply.Valid && r.slot>=0 && r.answer>=PressAnswer.Pending && r.answer<=PressAnswer.Score) &&
            limit>=0 && reputation>=-limit && reputation<=limit &&
            (promise==PressAnswer.Pending || (promise==PressAnswer.Create || promise==PressAnswer.Score) &&
                target>0 && reward>0 && penalty>0 && limit>0);

        // Snapshot before promotion, transfers or the knockout draw can change the participants.
        internal void Record(AcademyWeek w,FullMatch g,bool bench)
        {
            bool cup=w.International;
            var tie=w.CupToday;
            bool away=tie?.Away??(!cup && w.Away);
            string club=cup ? w.national.country : w.Team(0);
            string rival=cup ? w.national.Rival : tie?.Rival??w.Team(w.Opponent);
            int a=g.goals[0], b=g.goals[1];
            var report=new MatchReport {
                rivalry=w.city.Find("malik").teamRival,slot=w.slot,year=w.Year,club=club,rival=rival,bench=bench,away=away,shootout=(cup || tie!=null) && g.penalties,
                competition=tie!=null ? tie.title+" · "+tie.Stage : cup ? w.national.Title+" · "+w.national.Stage : $"D{w.division+1} · Round {w.Round+1}",
                goals=bench ? 0 : g.scored,passes=bench ? 0 : g.completed,
                score=away ? $"{rival}   {b}–{a}   {club}" : $"{club}   {a}–{b}   {rival}",
                result=Math.Sign(a-b)
            };
            if(tie?.second==true)
            {
                int i=Array.IndexOf(tie.field,club);
                int x=a+tie.first[i],y=b+tie.first[i^1];
                report.score+=away ? $"   (agg {y}–{x})" : $"   (agg {x}–{y})";
                report.result=Math.Sign(x-y);
            }
            if((cup || tie!=null) && g.penalties)
            {
                report.score+=away ? $"   (pens {g.penGoals[1]}–{g.penGoals[0]})" : $"   (pens {g.penGoals[0]}–{g.penGoals[1]})";
                report.result=Math.Sign(g.penGoals[0]-g.penGoals[1]);
            }
            if(!bench && promise!=PressAnswer.Pending)
            {
                bool goal=promise==PressAnswer.Score;
                int achieved=goal ? report.goals : report.passes;
                bool kept=achieved>=target;
                int next=Math.Clamp(reputation+(kept ? reward : -penalty),-limit,limit);
                report.change=next-reputation;
                report.outcome=(kept ? "Promise kept" : "Promise missed")+"   /   "+
                    (goal ? achieved+(achieved==1 ? " goal" : " goals") : $"{achieved} passes, target {target}");
                if(!kept && string.IsNullOrEmpty(w.crises.press)) w.crises.press=report.score+"   /   "+report.outcome;
                reputation=next;
                promise=PressAnswer.Pending;
            }
            reports.Insert(0,report);
            if(reports.Count>6) reports.RemoveAt(6);
        }
    }

    public sealed partial class AcademyWeek
    {
        public FootballMedia media=new();
        public bool InterviewOpen => Signed && !PassingShirt && media.Latest is MatchReport report &&
            !report.bench && report.slot+1==slot && report.answer==PressAnswer.Pending;

        public bool Interview(int expected,PressAnswer answer,MediaRules rules)
        {
            if(expected!=slot || !InterviewOpen || rules==null || rules.reputationLimit<=0 || rules.passTarget<=0 ||
                rules.goalReward<=0 || rules.goalPenalty<=0 || rules.passReward<=0 || rules.passPenalty<=0 ||
                answer<PressAnswer.Decline || answer>PressAnswer.Score) return false;
            var r=media.Latest;
            if(answer!=PressAnswer.Decline)
            {
                bool goal=answer==PressAnswer.Score;
                media.promise=answer;
                media.limit=rules.reputationLimit;
                media.target=goal ? 1 : rules.passTarget;
                media.reward=goal ? rules.goalReward : rules.passReward;
                media.penalty=goal ? rules.goalPenalty : rules.passPenalty;
                r.quote=goal ? "I’ll score on my next appearance." :
                    $"I’ll complete at least {media.target} passes on my next appearance.";
            }
            personality.Record(answer==PressAnswer.Decline ? 'P' : answer==PressAnswer.Score ? 'S' : 'T',"Post-match interview");
            r.answer=answer;
            return true;
        }
    }
}
