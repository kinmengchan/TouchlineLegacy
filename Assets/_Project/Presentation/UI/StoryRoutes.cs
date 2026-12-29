using System;
using System.Collections.Generic;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void StoryRoutes()
        {
            var w=Week;
            int slot=w.slot;
            Detail("STORY PATHS");
            Text(w.CatchingUp ? $"Story week   /   {w.catchUpEnd-slot} slots left. Visit during free time." :
                "Five scenes per story. Your choices carry through this career.","city-tag");
            Option("StoryHints",w.hideStoryHints ? "Show story hints" : "Hide story hints",()=>{
                w.hideStoryHints=!w.hideStoryHints;
                save.Store(); StoryRoutes();
            });
            var seen=new HashSet<string>();
            foreach(var first in catalogue.events)
            {
                if(!seen.Add(first.arc)) continue;
                var arc=Array.FindAll(catalogue.events,e=>e.arc==first.arc);
                int count=Array.FindAll(arc,e=>w.journal.Contains(e.id)).Length;
                Text(first.title+"    /    "+count+" of 5","city-name");
                if(count==5) continue;
                foreach(var e in arc)
                {
                    if(w.journal.Contains(e.id)) continue;
                    if(!w.StoryReady(e))
                    {
                        if(!w.hideStoryHints)
                        {
                            var block=Array.Find(catalogue.events,b=>w.journal.Contains(b.id) && Array.IndexOf(e.excludes,b.id)>=0);
                            if(block!=null) Text(e.title+" closed by "+block.title,"city-tag");
                        }
                        continue;
                    }
                    if(w.Eligible(e)) Option("Route"+e.id,e.location+"   /   "+e.title,()=>Invitation(e,slot));
                    else if(!w.hideStoryHints)
                    {
                        string when=w.CatchingUp || e.time=="Any" ? "Free time" : e.time=="Sat PM" ? "Sat evening" : e.time;
                        Text(when+(w.ShowLocation(e.id) ? "   ·   "+e.location : "")+"   /   "+e.title);
                    }
                }
            }
        }

        void ReplayOffer(bool parent)
        {
            string json=parent ? save.parentPlay : save.recordedPlay;
            if(save.playVersion!=1 || string.IsNullOrEmpty(json)) return;
            Text((parent ? "Family film   /   " : "Your film   /   ")+(parent ? save.parentLabel : save.playLabel),"city-meta");
            if(!string.IsNullOrEmpty(save.fixture)) { Text("Finish your fixture to replay this moment."); return; }
            Option(parent ? "ParentReplay" : "StoryReplay","Replay decision   /   Practice only",()=>{
                if(AcademySave.Launch || !string.IsNullOrEmpty(save.fixture)) return;
                AcademySave.Revisit=json;
                ResumeLesson();
            },true);
        }

        void MatchMemories()
        {
            var w=Week;
            Detail("MATCH MEMORIES");
            Banner("THE RETURN",$"GEN {w.generation}   /   CLUB ARCHIVE");
            if(w.CanCompare)
            {
                if(!w.hideComparisonV1) Option("CompareFamily","Compare academy films",FamilyComparison,true);
                ComparisonToggle(MatchMemories);
            }
            ReplayOffer(false);
            if(!string.IsNullOrEmpty(w.parentStory))
            {
                Text(w.parentStory,"city-tag");
                ReplayOffer(true);
            }
            for(int i=w.callbacks.Count-1;i>=0;i--)
            {
                var t=w.callbacks[i];
                Text(t.title,"city-name");
                Text(t.request,"city-beat");
                if(t.Resolved)
                {
                    Text($"S{t.season}   R{t.round}   /   "+t.score,"city-meta");
                    Text((t.trained ? "Practised   /   " : "Missed   /   ")+AcademyWeek.Sessions[t.drill].name);
                    Text(t.reply,"city-tag");
                    continue;
                }
                string drill=AcademyWeek.Sessions[t.drill].name;
                Text((t.trained ? "Done   /   " : "Before the next league game   /   ")+drill,"city-tag");
                if(!t.trained && w.Available(t.drill) && string.IsNullOrEmpty(save.fixture))
                    Option("Train"+t.id,"Preview "+drill,()=>Draw(t.drill));
            }
        }
    }
}
