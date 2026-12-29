using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static CupDraw WeekCup(AcademyWeek w)
        {
            int monday=w.slot/21*21+1;
            return w.CupAt(monday)??w.CupAt(monday+6);
        }

        static string FirstScore(CupDraw draw)
        {
            int i=Array.IndexOf(draw.field,draw.club);
            return $"First leg   /   {draw.club}   {draw.first[i]}–{draw.first[i^1]}   {draw.Rival}";
        }

        void Cups()
        {
            var w=Week;
            Detail("CLUB CUPS");
            Banner("ROAD TO GLORY",w.Year+"    /    "+w.Team(0),District.Stadium);
            Text($"{w.cupAppearances} appearances    /    {w.cupGoals} goals    /    {w.clubTrophies.Count} cups","city-tag");
            if(w.clubTrophies.Count>0) Option("LiftCup","Relive the trophy lift",LiftCup);
            if(w.cupYear==w.Year && w.domesticCup!=null)
            {
                ShowDraw(w.domesticCup);
                if(w.continentalCup?.Remaining>0) ShowDraw(w.continentalCup);
                else Text("Continental draw opens after a full season. Win the top division to qualify.","city-job");
            }
            else Text("Your club enters the draw at the start of next season.");
            for(int i=w.clubTrophies.Count-1;i>=0;i--)
            {
                int index=i;
                if(i==w.clubTrophies.Count-1) Text(w.clubTrophies[i],"city-tag");
                else Option("PastCup"+i,w.clubTrophies[i],()=>ReplayCup(index));
            }

            void ShowDraw(CupDraw draw)
            {
                Text(draw.title.ToUpperInvariant(),"city-name");
                if(draw.Remaining==1) Text("WINNERS    /    "+draw.field[0],"city-tag");
                else
                {
                    Text(draw.Stage+"    /    Week "+(draw.Next/21+1-w.pastGames)+" · "+Days[draw.Next/3%7],"city-meta");
                    if(draw.Playing)
                    {
                        Versus(body,draw.Away ? draw.Rival : draw.club,draw.Away ? draw.club : draw.Rival,"VS");
                        if(draw.second) Text(FirstScore(draw),"city-tag");
                    }
                    else Text(Array.IndexOf(draw.field,draw.club)>=0 ? "Bye into the next round" :
                        string.IsNullOrEmpty(draw.history) ? "Outside the draw" : "Eliminated","city-job");
                    Text(draw.continental ? "Regional champions · Two legs until the final. Level on aggregate goes to penalties." :
                        "All divisions · Single knockout. Level at full time goes to penalties.","city-job");
                    for(int i=draw.Byes;i<draw.Remaining;i+=2)
                    {
                        int a=draw.second ? i+1 : i,b=a^1;
                        if(draw.field[a]==draw.club || draw.field[b]==draw.club) continue;
                        Text(draw.field[a]+(draw.second ? $"   ({draw.first[a]}–{draw.first[b]})   " : "   v   ")+draw.field[b],"city-beat");
                    }
                }
                if(!string.IsNullOrEmpty(draw.history)) Text(draw.history.TrimEnd(),"city-tag");
            }
        }

        void LiftCup() => ReplayCup(Week.clubTrophies.Count-1);

        void ReplayCup(int index)
        {
            var w=Week;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            dock.style.display=DisplayStyle.None;
            MilestoneStage(Milestone.ClubCup,w.clubTrophies[index],w.Age,
                save.clubCupsV1?.FindLast(item=>item.number==index+1)??default);
            if(w.cupCelebration) Text(w.cupResult,"city-tag");
            Option("CupContinue","Back to the week",()=>{
                if(w.cupCelebration) { w.cupCelebration=false; save.Store(); }
                Draw();
            },true);
        }
    }
}
