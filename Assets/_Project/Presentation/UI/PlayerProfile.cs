using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static Label ProfileText(VisualElement parent,string text,string style)
        {
            var label=new Label(text) { pickingMode=PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }

        static void RatingBar(VisualElement parent,float percent)
        {
            var track=new VisualElement { pickingMode=PickingMode.Ignore };
            track.AddToClassList("track");
            var fill=new VisualElement { pickingMode=PickingMode.Ignore };
            fill.AddToClassList("energy");
            fill.style.width=Length.Percent(Mathf.Clamp(percent,0,100));
            track.Add(fill);
            parent.Add(track);
        }

        void LevelBar()
        {
            var w=Week;
            var level=new VisualElement { name="PlayerLevel" };
            body.Add(level);
            ProfileText(level,"LEVEL "+w.Level,"level-number");
            ProfileText(level,$"{w.xp} / {w.NextLevelXp} XP","xp-total");
            RatingBar(body,100f*w.xp/w.NextLevelXp);
        }

        void Player()
        {
            SelectTab("PlayerTab");
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            var w=Week;
            var club=new VisualElement { name="PlayerClub" };
            body.Add(club);
            string team=ClubName(0);
            club.Add(Crest(team));
            ProfileText(club,team,"club-name");
            ProfileText(club,"AGE "+w.Age,"age-tag");

            // Keep the illustrated card for the academy preset.
            var hero=new VisualElement { name="PlayerCard" };
            body.Add(hero);
            if(save.Look==FootballerLook.Original && w.Age==16 && !save.identityV1.created && !save.wardrobeV1 && !Week.lifestyle.Wears(LifestyleItem.Jacket))
                hero.Add(new VisualElement { name="WingerArt",pickingMode=PickingMode.Ignore });
            else ShowOutfit(new Portrait(hero,true),Attire.OffDuty,false);
            var sash=new VisualElement {pickingMode=PickingMode.Ignore};
            sash.StretchToParentSize();
            sash.generateVisualContent+=ctx=>{
                float top=sash.layout.width*.55f, bottom=top-44,h=sash.layout.height;
                var pen=ctx.painter2D;
                pen.fillColor=new Color32(9,42,69,255);
                pen.BeginPath(); pen.MoveTo(Vector2.zero); pen.LineTo(new Vector2(top,0));
                pen.LineTo(new Vector2(bottom,h)); pen.LineTo(new Vector2(0,h));
                pen.ClosePath(); pen.Fill();
                pen.lineWidth=5; pen.strokeColor=new Color32(33,237,215,255);
                pen.BeginPath(); pen.MoveTo(new Vector2(top,0)); pen.LineTo(new Vector2(bottom,h)); pen.Stroke();
            };
            hero.Add(sash);
            ProfileText(hero,"OVERALL","overall-label");
            ProfileText(hero,w.Overall.ToString(),"overall-score").AddToClassList("academy-title");
            ProfileText(hero,$"{save.identityV1.style.Number:00}   /   "+(save.identityV1.created ? save.identityV1.shirt : "RW"),"shirt-label");
            ProfileText(hero,w.playmakerV1 ? w.WingRole : save.identityV1.created ? "RW   ·   "+(w.PreferredFoot=="L" ? "Left" : "Right")+" foot" : "Right wing","wing-label");
            if(save.identityV1.created)
                ProfileText(body,save.identityV1.display+"   ·   "+save.identityV1.Goal(w),"city-tag");

            var record=Option("PlayerRecord","",PlayerRecord);
            void Metric(string title,int value)
            {
                var cell=new VisualElement { pickingMode=PickingMode.Ignore };
                cell.AddToClassList("record-cell"); record.Add(cell);
                ProfileText(cell,value.ToString(),"record-value");
                ProfileText(cell,title,"record-title");
            }
            Metric("Played",w.played-w.unusedGames);
            Metric("Goals",w.goals);
            Metric("Reputation",w.Reputation);
            ProfileText(record,"›","record-arrow");

            LevelBar();
            bool canSpend=w.statPoints>0 && string.IsNullOrEmpty(save.fixture);
            Option("Growth",canSpend ? $"Upgrade attributes   ·   {w.statPoints} PT" : "View attributes    ›",()=>Growth(),true);
            if(w.Signed && (w.Age>=AcademyWeek.DeclineAfter || w.knocksV1>0 || w.returnSlot>0 || w.managedReturn))
                Option("CareerPath",w.Veteran ? "Veteran   /   Role, mentoring & fitness" : "Fitness & career outlook",CareerPath);
            var links=HubLinks();
            HubLink(links,"PlayerTechniques","Techniques",w.skillBook.Slots+" / 3 equipped",Locker);
            HubLink(links,"Honours","Honours","Trophy room",Honours);
            if(w.Signed) HubLink(links,"Personality","Personality",w.personality.Lead(catalogue.personality)?.name??"Finding your style",PersonalityScreen);
            HubLink(links,"PlayerLife","Off the pitch","Family & lifestyle",PlayerLife);
            if(w.Signed || PlayerPrefs.HasKey(AcademySave.LegacyKey))
                Option("PlayerOptions","Career settings",PlayerOptions);
            AppearanceLink(Player);
        }

        VisualElement HubLinks()
        {
            var links=new VisualElement();
            links.AddToClassList("hub-links");
            body.Add(links);
            return links;
        }

        static void HubLink(VisualElement links,string id,string title,string sub,Action open)
        {
            var button=new Button(open){name=id};
            ProfileText(button,title,"link-title");
            ProfileText(button,sub,"link-sub");
            links.Add(button);
        }

        void PlayerSection(string title)
        {
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("ProfileBack","‹   Player",Player);
            Text(title,"academy-title");
        }

        void CareerPath()
        {
            var w=Week;
            int slot=w.slot,rev=w.lifeRevision;
            PlayerSection(w.Veteran ? "THE VETERAN" : "FITNESS");
            Banner(w.WingRole.ToUpperInvariant(),$"AGE {w.Age}   /   {w.Team(0)}",District.Ground);
            bool free=w.ExtraSessionReady && string.IsNullOrEmpty(save.fixture);
            int energy=AcademyWeek.Sessions[13].cost;
            void Commit(Func<bool> act)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !act()) return;
                save.Store(); Draw();
            }
            if(w.Resting) Text($"Knock   /   {(w.returnSlot-slot+2)/3} days left. Rest, watch film or spend time with family.","city-tag");
            else if(w.ReturnDue) Text("Complete your return session from Today before training.","city-tag");
            else if(w.managedReturn)
            {
                Text("Play up to 30 minutes on your return or finish a supervised session with the reserves. Selection and fatigue limits still apply.");
                Option("ReserveRehab",$"Reserve session   /   −{energy} energy",()=>Commit(()=>w.ReserveRehab(slot,rev)),true).SetEnabled(free);
            }
            if(!string.IsNullOrEmpty(w.medicalNoteV1)) Text($"Knocks {w.knocksV1}   /   "+w.medicalNoteV1,"city-meta");
            if(w.Age<AcademyWeek.DeclineAfter)
            {
                if(w.managedReturn && !free) Text("Reserve sessions require a free afternoon and enough energy.");
                return;
            }
            int loss=w.PaceAtRisk;
            Text(loss>=0 ? $"Season end   /   {sheet.labels[loss]} {w.ratings[loss]} → {w.ratings[loss]-1}" :
                w.Veteran ? "Season end   /   No further pace loss at these ratings." :
                "From age 33, speed or acceleration may drop one point each season. Role trials open then.","city-tag");
            if(!string.IsNullOrEmpty(w.paceNoteV1)) Text(w.paceNoteV1,"city-meta");
            if(!w.Veteran) return;
            Text(w.playmakerV1 ? "Return to the higher, wider starting position on attacks." :
                "Drop towards midfield to receive and create chances. You still control every run.");
            bool ready=free && !w.managedReturn;
            Option("RoleTrial",w.playmakerV1 ? "Trial   /   Right winger" : "Trial   /   Wide playmaker",
                ()=>Commit(()=>w.ChangeWingRole(slot,rev,!w.playmakerV1)),true).SetEnabled(ready);
            if(!string.IsNullOrEmpty(w.mentorNoteV1)) Text(w.mentorNoteV1,"city-tag");
            int shirt=w.JuniorShirt;
            if(shirt>0 && w.mentorSeasonV1!=w.Season)
            {
                var junior=w.ActiveSquads.Player(w.Team(0),shirt);
                var rules=w.RoomTerms(catalogue);
                Text($"No. {shirt}   /   {junior.name}, {junior.age}","city-name");
                Text($"Teach the return pass once this season. Bond +{rules.bondGain}.");
                Option("MentorJunior","Train together",()=>Commit(()=>w.MentorJunior(slot,rev,junior.id,rules))).SetEnabled(ready);
            }
            Text($"Each session uses a free afternoon and {energy} energy."+
                (w.Resting || w.ReturnDue || w.managedReturn ? " Finish rehabilitation first." : ""),"city-meta");
        }

        void PlayerLife()
        {
            var w=Week;
            PlayerSection("OFF THE PITCH");
            Banner("Generation "+w.generation,"FAMILY BOND   "+w.family,District.Home);
            Option("Family","Family",Family,true);
            if(!w.Signed) return;
            Option("PlayerStyle","Lifestyle and endorsements",LifestyleHub);
            Option("Budget","Home & travel   /   "+w.credits+" CR",Budget);
        }

        void PlayerOptions()
        {
            var w=Week;
            PlayerSection("CAREER SETTINGS");
            if(w.Signed) Option("Setbacks","Reduced setbacks   /   "+(w.reducedSetbacks ? "On" : "Off"),()=>{
                w.reducedSetbacks=!w.reducedSetbacks;
                save.Store(); PlayerOptions();
            });
            CareerSwitch();
        }

        void PlayerRecord()
        {
            var w=Week;
            PlayerSection("MY RECORD");
            Banner(ClubName(0),$"NO. {save.identityV1.style.Number}    /    CLUB",District.Stadium);
            int played=w.played-w.unusedGames;
            Text($"{played} played    {w.wins}W   {w.draws}D   {played-w.wins-w.draws}L     /     {w.goals} goals","city-name");
            if(w.unusedGames>0) Text($"Unused substitute   /   {w.unusedGames}");
            if(w.played>0) Text(w.result);
            if(!string.IsNullOrEmpty(w.matchGrowth)) Text(w.matchGrowth,"city-tag");
            Text("Team chemistry    "+w.chemistry);
            if(w.Registered)
            {
                Text("NATIONAL TEAM","city-meta");
                Text($"{w.national.caps} caps    /    {w.national.goals} goals","city-name");
            }
            Text("PRACTICE","city-meta");
            foreach(var a in AcademyWeek.Sessions)
                if(a.skill>=0) Text($"{sheet.labels[a.skill]}   {w.ratings[a.skill]}      ·      {w.practice[a.skill]*.5f:0.#} / 10");
        }

        void Growth(int group=1,int chosen=-1,string feedback="")
        {
            SelectTab("PlayerTab");
            var w=Week;
            body.Clear(); scroll.scrollOffset=Vector2.zero;
            Option("GrowthBack","‹    Player",Player);
            Text("ATTRIBUTES","academy-title");
            LevelBar();
            Text($"{w.statPoints} points available    /    +1 at next level","city-name");
            if(feedback!="") Text(feedback,"city-tag");
            else if(w.lastXp==0 && w.unusedGames>0) Text("Unused substitute   /   No appearance XP","city-tag");
            else if(w.lastXp==0) Text("Finish your first competitive game for a 100 XP bonus.","city-tag");
            else Text((w.lastLevelUp ? "LEVEL UP    /    " : "")+$"Last match   +{w.lastXp} XP","city-tag");
            var tabs=new VisualElement(); tabs.AddToClassList("growth-tabs"); body.Add(tabs);
            string[] groups={"ON BALL","PHYSICAL","MENTAL"};
            int[] start={0,9,15,AcademyWeek.OutfieldStats};
            for(int n=0;n<groups.Length;n++)
            {
                int index=n;
                var button=new Button(()=>Growth(index)){name="Group"+n,text=groups[n]};
                button.EnableInClassList("active",group==n);
                tabs.Add(button);
            }
            bool playing=!string.IsNullOrEmpty(save.fixture);
            if(playing) Text("Finish the current fixture before spending points.");
            else if(chosen>=0)
            {
                int rating=w.ratings[chosen], balance=w.statPoints;
                Text($"{sheet.labels[chosen]}    {rating} → {rating+1}    /    1 PT","city-name");
                Text($"Keep {w.practice[chosen]*.5f:0.#} practice points. This upgrade is permanent.");
                Option("ConfirmStat","Confirm upgrade",()=>{
                    if(!string.IsNullOrEmpty(save.fixture) || !w.Allocate(chosen,rating,balance)) return;
                    save.Store();
                    Growth(group,-1,$"{sheet.labels[chosen]}   +1    /    Now {w.ratings[chosen]}");
                },true);
                Option("CancelStat","Cancel",()=>Growth(group));
                return;
            }
            else Text("One point raises a rating by one. From 80, mastery is required.");
            for(int i=start[group];i<start[group+1];i++)
            {
                int skill=i;
                bool capped=w.ratings[i]>=AcademyWeek.MasteryThreshold;
                string action=capped ? "Mastery" : w.statPoints>0 && !playing ? "+1   ›" : "";
                var row=Option("Stat"+i,"",()=>Growth(group,skill));
                row.AddToClassList("stat-row");
                ProfileText(row,w.ratings[i].ToString(),"stat-number");
                var info=new VisualElement {pickingMode=PickingMode.Ignore};
                info.AddToClassList("stat-info"); row.Add(info);
                ProfileText(info,sheet.labels[i],"stat-label");
                RatingBar(info,w.ratings[i]);
                ProfileText(row,action,"stat-action");
                row.SetEnabled(!playing && !capped && w.statPoints>0);
            }
            Text("Club appearances earn XP scaled by season length. Wins and ratings of 7.0+ earn more. International appearances also count.");
        }

    }
}
