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
            for(int i=w.clubTrophies.Count-1;i>=0;i--) Text(w.clubTrophies[i],"city-tag");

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

        void LiftCup()
        {
            var w=Week;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            dock.style.display=DisplayStyle.None;
            Banner("CHAMPIONS","FULL TIME    /    TROPHY NIGHT",District.Stadium);
            var stage=new VisualElement();
            stage.style.height=230; stage.style.flexShrink=0; stage.style.alignItems=Align.Center;
            stage.style.overflow=Overflow.Hidden;
            body.Add(stage);
            var cup=new VisualElement();
            cup.style.width=164; cup.style.height=210;
            stage.Add(cup);
            Color gold=new Color32(255,193,53,255),light=new Color32(255,239,164,255),shade=new Color32(195,102,21,255);
            void Bar(int x,int y,int width,int height,Color tint)
            {
                var bar=new VisualElement();
                bar.style.position=Position.Absolute;
                bar.style.left=x; bar.style.top=y; bar.style.width=width; bar.style.height=height;
                bar.style.backgroundColor=tint; cup.Add(bar);
            }
            Bar(4,48,156,62,gold); Bar(13,57,138,44,new Color32(11,28,49,255));
            Bar(72,121,20,51,gold); Bar(51,164,62,12,light); Bar(35,176,94,18,shade);
            for(int row=0;row<10;row++)
            {
                int edge=26+row*row/2;
                Bar(edge,34+10*row,164-2*edge,10,gold);
                Bar(edge+7,34+10*row,9,10,light);
                Bar(150-edge,34+10*row,14,10,shade);
            }
            Bar(21,25,122,12,light);
            var flecks=new VisualElement[32];
            for(int i=0;i<flecks.Length;i++)
            {
                var f=flecks[i]=new VisualElement();
                f.style.position=Position.Absolute; f.style.width=5; f.style.height=11;
                f.style.backgroundColor=i%2==0 ? gold : Color.cyan;
                f.style.left=Length.Percent(i*37%100); f.style.top=i*47%230;
                stage.Add(f);
            }
            if(PlayerPrefs.GetInt("Touchline.Menu.ReduceMotion",0)==0)
            {
                float start=Time.realtimeSinceStartup;
                stage.schedule.Execute(()=>{
                    float t=Time.realtimeSinceStartup-start;
                    cup.style.top=110*Mathf.Pow(Mathf.Max(0,1-t*2),3);
                    for(int i=0;i<flecks.Length;i++) flecks[i].style.top=(i*47+t*(85+i))%250-15;
                }).Every(33);
            }
            Text(w.clubTrophies[w.clubTrophies.Count-1],"city-name");
            if(w.cupCelebration) Text(w.cupResult,"city-tag");
            Option("CupContinue","Back to the week",()=>{
                w.cupCelebration=false;
                save.Store(); Draw();
            },true);
        }
    }
}
