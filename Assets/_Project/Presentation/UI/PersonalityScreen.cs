using System;
using Touchline.Domain;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void PersonalityScreen()
        {
            var w=Week;
            var rules=catalogue.personality;
            var profile=w.personality;
            var lead=profile.Lead(rules);
            int slot=w.slot,revision=w.lifeRevision;
            Detail("PERSONALITY");
            Banner(lead?.name.ToUpperInvariant()??"FINDING YOUR STYLE","SEASON "+w.Season+"    /    OFF THE PITCH",District.Ground);
            if(profile.visitSeason==w.Season)
            {
                Text("SESSION COMPLETE    /    S"+w.Season,"city-meta");
                Text(profile.report,"city-tag");
                Text("Your next invitation can come next season.");
                Option("PersonalityDone","Continue to the evening",()=>Draw(),true);
            }
            else if(lead!=null)
            {
                Text(lead.title.ToUpperInvariant(),"city-meta");
                var panel=new VisualElement();
                panel.AddToClassList("handset");
                panel.style.alignItems=Align.Stretch;
                body.Add(panel);
                FeedVoice(panel,ContactName(lead.person),lead.message,lead.person);
                Text(AcademyWeek.Sessions[lead.session].name+"   /   Stronger bond with "+ContactName(lead.person),"city-tag");
                if(w.PersonalityReady(rules) && string.IsNullOrEmpty(save.fixture))
                {
                    var next=w.Preview(lead.session);
                    Text($"Energy {w.energy} → {next.energy}     /     Fatigue {w.fatigue} → {next.fatigue}");
                    if(w.homeLife.Pending && w.homeLife.due==slot)
                        Text("This will break your plan with "+ContactName(w.homeLife.person)+".","city-tag");
                    Option("PersonalityVisit","Spend this afternoon together",()=>{
                        if(string.IsNullOrEmpty(save.fixture) && w.MeetContact(slot,revision,lead.code,rules)) save.Store();
                        PersonalityScreen();
                    },true);
                }
                else Text("Come back on a free afternoon when you’re fit to train.");
                Text("One visit per season. The offer follows your leading trait.");
            }
            Text($"LAST {rules.window} DECISIONS","city-meta");
            Text($"Give one trait a clear lead with at least {rules.threshold} choices to earn an invitation. Ties leave your style open.");
            if(!string.IsNullOrEmpty(profile.history))
            {
                var last=Array.Find(rules.paths,p=>p.code[0]==profile.history[profile.history.Length-1]);
                Text(profile.source+"   /   "+last.name,"city-tag");
            }
            foreach(var path in rules.paths)
            {
                int score=profile.Count(path,rules);
                Text(path.name+"     "+score+" / "+rules.window,path==lead ? "city-tag" : "city-name");
                var track=new VisualElement();
                track.AddToClassList("trait-track");
                body.Add(track);
                var fill=new VisualElement();
                fill.AddToClassList(path==lead ? "leading" : "building");
                fill.style.width=Length.Percent(100f*score/rules.window);
                track.Add(fill);
                Text(path.hint);
            }
        }
    }
}
