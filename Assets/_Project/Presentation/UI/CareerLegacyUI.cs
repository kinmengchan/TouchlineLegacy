using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void LegacyHeader(string destination,Action back)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("WeekBack","‹   "+destination,back);
        }

        void Figures(params (string label,int value)[] figures)
        {
            var strip=new VisualElement();
            strip.AddToClassList("prep-stats"); body.Add(strip);
            foreach(var pair in figures)
            {
                var cell=new VisualElement(); strip.Add(cell);
                ProfileText(cell,pair.value.ToString(),"prep-number");
                ProfileText(cell,pair.label,"prep-caption");
            }
        }

        void NationalPanel(AcademyWeek w)
        {
            var n=w.national;
            Banner(Country(n.country).name,"NATIONAL TEAM   /   "+n.country,District.Stadium);
            Figures(("Caps",n.caps),("Goals",n.goals),("Trophies",n.trophies));
            if(n.trophies>0)
                Option("NationalLift","Relive an international trophy lift",()=>{
                    LegacyHeader("National team",World);
                    MilestoneStage(Milestone.International,Country(n.country).name,w.Age,
                        save.internationalsV1?.FindLast(item=>item.number==n.trophies)??default);
                    Text(n.trophies+" international trophies","city-meta");
                    Option("NationalReturn","Back to the national team",World,true);
                });
            int gap=n.Cutoff-w.Selection;
            Text(n.selected ? "Squad place secured" : gap>0 ? $"{gap} points short of selection" : "On track for selection","city-name");
            var status=new Label($"Selection {w.Selection}    /    Cutoff {n.Cutoff}") {name="SelectionScore"};
            status.AddToClassList("city-tag"); body.Add(status);
            RatingBar(body,100f*w.Selection/n.Cutoff);
            Text($"Overall {w.Overall} (70%)   ·   Reputation {w.Reputation} (30%)");
            if(!n.selected) Text("The squad is picked on Monday of the opening round. Appearances, wins, goals, coach trust and public promises affect reputation.");
            Text($"{n.year}    /    {n.Title}","city-meta");
            Text($"{n.Stage}   ·   Week {n.nextSlot/21%14+1}   ·   Wednesday");
            Versus(body,Country(n.country).name,Country(n.Rival).name,"VS");
            Option("Bracket","Tournament draw & record    ›",()=>Tournament(n),true);
            if(!string.IsNullOrEmpty(n.verdict)) Text("Latest decision   ·   "+n.verdict);
        }

        void Tournament(NationalCareer n)
        {
            Detail(n.Title);
            Option("BackWorld","‹   World football",World);
            Text($"{n.year}   /   {n.Stage}","city-meta");
            for(int i=0;i<n.draw.Length;i+=2)
                Text(Country(n.draw[i]).name+"   v   "+Country(n.draw[i+1]).name,
                    n.draw[i]==n.country || n.draw[i+1]==n.country ? "city-tag" : "city-job");
            Text("INTERNATIONAL RECORD","city-meta");
            if(n.history.Count==0) Text("Your first squad decision will appear here.");
            for(int i=n.history.Count-1;i>=0;i--) Text(n.history[i]);
        }

        void Timeline()
        {
            LegacyHeader("My story",Journal);
            var w=Week;
            Banner("Career timeline",$"GENERATION {w.generation}   /   AGE {w.Age}",District.Stadium);
            Figures(("League games",w.played-w.unusedGames),("Goals",w.goals),("Caps",w.national?.caps??0));
            for(int season=w.Season;season>=1;season--)
            {
                int year=w.startYear+season-1;
                bool now=season==w.Season;
                var record=w.honours?.Find(h=>h.year==year);
                var chapters=w.chapters.FindAll(c=>c.season==season);
                if(!now && record==null && chapters.Count==0) continue;
                Text($"{year}    /    SEASON {season}"+(now ? "   ·   NOW" : ""),"city-meta");
                if(now)
                {
                    Text(ClubName(0),"city-name");
                    CommitmentStatus();
                    if(!w.HasPledge && chapters.Count==0) Text("Completed commitments and end-of-season results will appear here.");
                }
                if(record!=null) SeasonLink(record);
                if(chapters.Count>0)
                    Text($"{chapters.FindAll(c=>c.kept).Count} of {chapters.Count} commitments kept","city-meta");
                for(int i=chapters.Count-1;i>=0;i--)
                {
                    var c=chapters[i];
                    var entry=new VisualElement(); entry.AddToClassList("chapter-card");
                    entry.EnableInClassList("missed",!c.kept); body.Add(entry);
                    ProfileText(entry,$"R{c.round:00}   /   {c.club}   ·   "+(c.kept ? "Kept" : "Missed"),"chapter-meta");
                    ProfileText(entry,c.title,"chapter-title");
                    ProfileText(entry,c.choice,"chapter-copy");
                    ProfileText(entry,c.outcome,"chapter-copy");
                }
            }
        }

        void Honours()
        {
            SelectTab("PlayerTab");
            LegacyHeader("Player",Player);
            var w=Week;
            Banner("Trophy room",$"GENERATION {w.generation}   /   {w.Year}",District.Stadium);
            Figures(("Leagues",w.honours?.FindAll(h=>h.leagueTitle).Count??0),("Club cups",w.clubTrophies.Count),
                ("International",w.national?.trophies??0));
            var links=HubLinks();
            HubLink(links,"CupHonours","Club cups","Draws & trophies",Cups);
            HubLink(links,"NationalHonours","National team","Selection & caps",World);
            Text("INDIVIDUAL AWARDS","city-meta");
            Award("Golden Meridian","World player of the year",w.GoldenMeridians);
            Award("Rising Star","Under 21",w.honours?.FindAll(h=>h.risingStar).Count??0);
            Option("AwardRace","This season’s award race    ›",AwardRace,true);
            Text("SEASON RESULTS","city-meta");
            if(w.honours==null || w.honours.Count==0) Text("The first vote follows your final league match.");
            else for(int i=w.honours.Count-1;i>=0;i--) SeasonLink(w.honours[i]);
            if(!string.IsNullOrEmpty(w.coach)) Text(w.coach,"city-beat");
        }

        void Award(string title,string subtitle,int count)
        {
            var row=new VisualElement(); row.AddToClassList("medal-row");
            row.EnableInClassList("won",count>0); body.Add(row);
            var medal=new VisualElement(); medal.AddToClassList("medal"); row.Add(medal);
            medal.generateVisualContent+=ctx=>{
                var pen=ctx.painter2D;
                var centre=medal.contentRect.center;
                pen.fillColor=count>0 ? new Color32(255,201,69,255) : new Color32(124,167,192,255);
                pen.BeginPath(); pen.Arc(centre,20,0,360); pen.Fill();
                pen.fillColor=new Color32(6,28,51,255);
                pen.BeginPath();
                for(int i=0;i<10;i++)
                {
                    float a=i*Mathf.PI/5;
                    var point=centre+new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*(i%2==0 ? 15 : 7);
                    if(i==0) pen.MoveTo(point); else pen.LineTo(point);
                }
                pen.ClosePath(); pen.Fill();
            };
            var copy=new VisualElement(); copy.AddToClassList("medal-copy"); row.Add(copy);
            ProfileText(copy,title,"chapter-title");
            ProfileText(copy,subtitle,"chapter-copy");
            ProfileText(row,"× "+count,"medal-total");
        }

        void SeasonLink(SeasonRecord h)
        {
            var card=Option("Year"+h.year,"",()=>Ceremony(h));
            card.AddToClassList("deal-card"); card.Add(Crest(h.club??""));
            var copy=new VisualElement {pickingMode=PickingMode.Ignore};
            copy.AddToClassList("deal-copy"); card.Add(copy);
            ProfileText(copy,h.year+"   /   "+h.club,"deal-name");
            ProfileText(copy,h.rank==0 ? "Not nominated" : h.rank==1 ? "Golden Meridian winner" : $"World rank #{h.rank}","deal-terms");
            ProfileText(card,"›","deal-arrow");
        }

        void AwardRace()
        {
            LegacyHeader("Trophy room",Honours);
            var w=Week;
            var current=w.campaign??new SeasonRecord();
            Banner("Golden Meridian",$"{w.Year}   /   WORLD PLAYER OF THE YEAR",District.Stadium);
            Text("NOMINATION","city-meta");
            Text(current.Eligibility=="" ? "Eligible on current form" : current.Eligibility,"city-name");
            Text("The vote follows the final league match. You compete with the leading player from each top-flight club in 64 nations.");
            Text("THIS SEASON","city-meta");
            SeasonStats(current);
            Text("RISING STAR","city-meta");
            Text(w.Age>=21 ? "Open to players under 21." : "Play ten club games and average at least 7.5 for club and country.");
        }

        void SeasonStats(SeasonRecord h)
        {
            Figures(("Club games",h.games),("Goals",h.goals),("Wins",h.wins));
            Text($"{h.caps} caps   ·   {h.internationalGoals} international goals   ·   {h.Average/10f:0.0} avg");
            Text($"Assists   ·   Club {h.assistsV1}   ·   Country {h.internationalAssistsV1}");
            Text($"AWARD SCORE   /   {h.Score} PTS","city-meta");
            Text($"Form {h.FormPoints}   ·   Goals {h.GoalPoints}   ·   Team {h.TeamPoints}   ·   Tier {h.LevelPoints}","city-tag");
        }

        void Ceremony(SeasonRecord h,int selected=0)
        {
            LegacyHeader("Today",()=>Draw());
            var prizes=new System.Collections.Generic.List<Milestone>();
            if(h.rank==1) prizes.Add(Milestone.Meridian);
            if(h.leagueTitle) prizes.Add(Milestone.League);
            if(h.cup) prizes.Add(Milestone.International);
            if(h.risingStar) prizes.Add(Milestone.RisingStar);
            if(prizes.Count==0)
                Banner("Golden Meridian",$"{h.year}   /   WORLD PLAYER OF THE YEAR",District.Stadium);
            else
            {
                var kind=prizes[selected];
                string context=kind switch {
                    Milestone.International=>Week.national?.country??"INTERNATIONAL CUP",
                    Milestone.League=>$"D{h.tier}   /   {h.club}",
                    Milestone.Meridian=>"WORLD PLAYER OF THE YEAR",
                    _=>"UNDER 21   /   "+h.club
                };
                MilestoneStage(kind,h.year+"   /   "+context,Math.Max(16,16+h.year-Week.startYear),
                    save.SeasonLook(h.year,kind==Milestone.International),h.club);
                if(prizes.Count>1)
                {
                    int next=(selected+1)%prizes.Count;
                    Option("NextPrize",$"{selected+1} / {prizes.Count}    ·    Next   /   "+PrizeName(prizes[next])+"   ›",
                        ()=>Ceremony(h,next));
                }
            }
            Text(h.rank==0 ? "Not nominated" : h.rank==1 ? "World player of the year!" : $"World rank #{h.rank}","city-name");
            if(h.rank==0) Text(h.reason);
            if(h.risingStar) Text("RISING STAR   /   Under 21","city-tag");
            if(h.leagueTitle) Text($"D{h.tier} CHAMPIONS   /   {h.club}","city-tag");
            if(h.cup) Text("INTERNATIONAL CUP WINNER","city-tag");
            SeasonStats(h);
            if(h.ballot?.Length>0)
            {
                Text($"FINAL FIVE    /    {h.fieldSize} CLUBS","city-meta");
                for(int i=0;i<h.ballot.Length;i++) Text(h.ballot[i],i+1==h.rank ? "city-tag" : "city-job");
            }
            Option("AllYears","Career honours",Honours);
        }
    }
}
