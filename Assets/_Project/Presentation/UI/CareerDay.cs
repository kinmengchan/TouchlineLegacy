using System;
using System.Collections.Generic;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static int SuggestedSession(AcademyWeek w)
        {
            int id=w.ReturnDue ? 1 : w.Resting || w.energy<35 || w.fatigue>=70 ? 0 :
                w.Period==2 ? 12 : w.Period==1 ? w.CoachDrill(w.Team(0),w.Year) : w.Duty;
            return w.Available(id) ? id : w.Available(1) ? 1 : 0;
        }

        string FixtureName(AcademyWeek w)
        {
            int at=w.NextKickoffSlot;
            if(w.InternationalAt(at)) return Country(w.national.Rival).name;
            return w.CupAt(at)?.Rival??w.Team(w.Opponent);
        }

        string MorningLine(AcademyWeek w)
        {
            int days=w.NextKickoffSlot/3-w.slot/3;
            if(days==0) return $"Face {FixtureName(w)} at 14:00. "+(w.MustWatch ?
                "Check in with the squad at the ground." : $"The staff plan for {w.Recommended} minutes.");
            if(w.ReturnDue || w.Resting) return "The physio is watching your recovery. Check your workload before training.";
            string session=AcademyWeek.Sessions[SuggestedSession(w)].name;
            if(days==1) return $"{FixtureName(w)} tomorrow. {session} this morning. Save your legs for kickoff.";
            return $"{session} this morning. {FixtureName(w)} in {days} days. "+
                (w.fatigue>=70 || w.energy<35 ? "Take it easy today." : $"Readiness {w.Readiness}%.");
        }

        void DayBanner(string title,string subtitle,District area)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹   Today",()=>Draw());
            Banner(title,subtitle,area);
        }

        static string SeasonStage(AcademyWeek w)
        {
            int left=w.SeasonGames-w.Round;
            return left==1 ? "FINAL ROUND" : left<=5 ? "RUN-IN" :
                w.Round==0 ? "OPENING WEEK" : w.Round==w.SeasonGames/2 ? "HALFWAY" : "LEAGUE";
        }

        void WeekReview()
        {
            var w=Week;
            DayBanner("Week "+w.Week+" in review",w.Year+"    /    "+w.Team(0),District.Stadium);
            int games=0,goals=0,passes=0;
            foreach(var report in w.media.reports)
            {
                if(report.slot/21!=w.slot/21 || report.slot>=w.slot) continue;
                Text(report.competition,"city-meta");
                Text(report.score,"city-name");
                if(report.bench) Text("Unused substitute","city-tag");
                else if(!string.IsNullOrEmpty(report.outcome)) Text(report.outcome,"city-tag");
                Text(report.Reaction,"city-beat");
                games++;
                goals+=report.goals;
                passes+=report.passes;
            }
            if(games==0) Text("No results recorded this week.");
            else
            {
                var stats=new VisualElement();
                stats.AddToClassList("prep-stats"); body.Add(stats);
                void Metric(int value,string label)
                {
                    var cell=new VisualElement(); stats.Add(cell);
                    ProfileText(cell,value.ToString(),"prep-number");
                    ProfileText(cell,label,"prep-caption");
                }
                Metric(games,"Fixtures"); Metric(goals,"Goals"); Metric(passes,"Passes");
            }
            Text($"SEASON {w.Season}    /    "+SeasonStage(w),"city-meta");
            Text($"Round {w.Round} of {w.SeasonGames}   ·   {w.points[0]} pts","city-name");
            if(w.Round>0) Text($"Position {Array.IndexOf(w.Standings(),0)+1}   ·   Goal difference {w.scored[0]-w.conceded[0]:+0;-0;0}");
            if(w.campaign is SeasonRecord season && season.games>0)
                Text($"Appearances {season.games}   ·   Goals {season.goals}   ·   Assists {season.assistsV1}","city-tag");
            Text(KickoffLabel(w),"city-meta");
            NextFixture(w,body);
            Option("ReviewLeague","League table",League);
            Option("ReviewJournal","Career journal",Journal);
        }

        // Simulate only on an isolated copy. Book also resolves visits, promises,
        // training and overnight recovery, so a shallow preview could mutate the save.
        string arrivalId;
        int arrivalSlot=-1;
        void PlanDay(bool allInvites=false)
        {
            var w=Week;
            if(w.Matchday || !string.IsNullOrEmpty(save.fixture)) return;
            if(w.ReturnDue) { Draw(1); return; }
            if(w.CoachWaiting) { CoachDoor(); return; }
            if(w.InterviewOpen) { PressRoom(); return; }
            if(w.RivalLive) { Contracts(); return; }
            if(w.homeLife.Pending && w.Period==2) { PersonalScreen(); return; }
            int start=w.slot;
            var preview=JsonUtility.FromJson<AcademyWeek>(JsonUtility.ToJson(w));
            preview.invitations=catalogue.events;
            preview.EnableRotation(catalogue.rotation);
            var sessions=new List<int>(3);
            DayBanner("Plan the day",Days[w.Day].ToUpperInvariant()+"    /    "+Hours[w.Period],District.Ground);
            Option("RoutineFilter",allInvites ? "Pause for every invitation   ⇄" : "Pause for key decisions   ⇄",
                ()=>PlanDay(!allInvites));
            string focus=null;
            var first=PhoneInbox(w,new GlasswaterGuide(w,catalogue,cityPack));
            string stop="";
            string Change(int energy,int fatigue) => $"Energy {energy:+0;-0;0}    ·    Fatigue {fatigue:+0;-0;0}";
            while(preview.slot/3==start/3)
            {
                if(preview.Matchday) { stop="Kickoff against "+FixtureName(preview); break; }
                if(preview.ReturnDue || preview.CoachWaiting || preview.InterviewOpen ||
                    preview.RivalLive || preview.homeLife.Pending && preview.Period==2)
                {
                    if(preview.RivalLive) focus="Bid";
                    stop=preview.ReturnDue ? "Physio clearance" : preview.CoachWaiting ? "Coach meeting" :
                        preview.InterviewOpen ? "Post-match interview" : preview.RivalLive ? "Transfer decision" : "Evening promise";
                    break;
                }
                if(preview.slot!=start)
                {
                    var guide=new GlasswaterGuide(preview,catalogue,cityPack);
                    var next=PhoneInbox(preview,guide).Find(item=>
                        (allInvites || item.group!=MailGroup.City) &&
                        !first.Exists(old=>old.id==item.id && old.subject==item.subject && old.sender==item.sender));
                    if(next!=null) { focus=next.id; stop=next.sender+"   ·   "+next.subject; break; }
                    if(allInvites && guide.encounter!=null) { focus="Encounter"; stop="A chance to talk to "+guide.encounter.speaker; break; }
                    if(preview.national?.selected==true && w.national?.selected!=true)
                    { stop="National team call-up"; break; }
                }
                int id=SuggestedSession(preview);
                var activity=AcademyWeek.Sessions[id];
                int period=preview.Period;
                int energy=preview.energy,fatigue=preview.fatigue;
                int afterEnergy=activity.EnergyAfter(energy),afterFatigue=activity.FatigueAfter(fatigue);
                if(!preview.Book(preview.slot,id)) { stop="Choose an activity"; break; }
                sessions.Add(id);
                ProfileText(body,Hours[period]+"    "+activity.name,"city-name").AddToClassList("routine-session");
                ProfileText(body,Change(afterEnergy-energy,afterFatigue-fatigue),"city-tag").name="SessionDelta"+period;
                if(preview.Period==0)
                {
                    ProfileText(body,"Overnight recovery","city-name").AddToClassList("routine-session");
                    ProfileText(body,Change(preview.energy-afterEnergy,preview.fatigue-afterFatigue),"city-tag").name="SleepDelta";
                }
            }
            if(stop!="") Text("Pause at "+Hours[preview.Period]+"   /   "+stop,"city-beat");
            else Text("Tomorrow morning   /   08:00","city-beat");
            if(sessions.Count==0)
            {
                Option("ReviewDecision","Back to Today",()=>Draw(),true);
                return;
            }
            Text($"Energy {w.energy} → {preview.energy}    ·    Fatigue {w.fatigue} → {preview.fatigue}","city-name");
            Text(allInvites ? "New invitations pause the day. Current invitations will be skipped." :
                "Stops for matches and new personal or football decisions. Skips optional city visits and current invitations.");
            if(first.Count>0) Option("PlanInbox","Check messages first",OpenPhone);
            string until=preview.Period==0 ? "tomorrow 08:00" : Hours[preview.Period];
            Button confirm=null;
            confirm=Option("RunDay","Simulate to "+until,()=>{
                if(confirm.parent!=advanceBar || w!=Week || w.slot!=start || !string.IsNullOrEmpty(save.fixture)) return;
                foreach(int id in sessions)
                    if(!w.Book(w.slot,id))
                    {
                        // Preserve completed periods if a decision invalidated the plan.
                        if(w.slot!=start) save.Store();
                        Draw();
                        return;
                    }
                arrivalSlot=preview.slot;
                arrivalId=focus;
                save.Store();
                Draw();
            },true);
            PinAdvance(confirm,body.Q<Button>("WeekBack"));
        }
    }
}
