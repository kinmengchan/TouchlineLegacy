using System;
using UnityEngine.UIElements;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        string ContactName(string id) => id==AcademyWeek.ChildContact ? "Family" :
            Array.Find(cityPack.people,p=>p.id==id)?.name ?? "A friend";

        string PersonalLabel(AcademyWeek w,string id) => ContactName(id)+(w.homeLife.Pending ?
            "   /   By "+Days[w.homeLife.due/3%7]+" evening" :
            w.homeLife.conflict==id ? "   /   Can we talk?" : "   /   Evening invitation");

        void PersonalScreen()
        {
            var w=Week;
            var h=w.homeLife;
            var rules=h.Pending ? h.terms : catalogue.familyLife;
            var beat=w.PersonalInvite(cityPack,rules,out string who);
            if(h.Pending) { beat=h.beat; who=h.person; }
            if(beat==PersonalBeat.None) { Draw(); return; }
            int slot=w.slot,rev=w.lifeRevision;
            bool child=who==AcademyWeek.ChildContact;
            var story=w.city.Find(who);
            Detail(beat==PersonalBeat.Repair ? "A SECOND CHANCE" : "EVENING PLANS");
            var reaction=beat==PersonalBeat.Repair ? Reaction.Troubled :
                child || story.Committed ? Reaction.Warm : w.lastResult<0 ? Reaction.Reflective : Reaction.Warm;
            var relative=FamilySpeaker(who,rules);
            Conversation(ContactName(who),child ? (relative.age==0 ? "Newborn" : "Age "+relative.age) : story.Relationship(cityPack.rules),
                child || story.Committed ? District.Home : District.Cafe,Attire.OffDuty,reaction,
                Array.Find(cityPack.people,p=>p.id==who),relative);
            Dialogue(beat switch {
                PersonalBeat.Repair when child && relative.age<rules.schoolAge=>
                    "The storybook is still by the bed. There’s time to make up for the evening you missed.",
                PersonalBeat.Repair=>"“I waited for you. Can we put the phones away and talk this week?”",
                PersonalBeat.Marriage=>w.Window || w.Reserved ?
                    "“If we move, I need a say in where we live. Can we talk before you pack?”" :
                    "“We keep fitting our lives around kick-off. Can we keep one evening for us?”",
                PersonalBeat.Partner=>"“Your next away trip falls on our night out. Let’s make another plan together.”",
                PersonalBeat.Child when w.Year-w.childYear<rules.schoolAge=>"The little one wants a bedtime story. Tonight the goalkeeper is a dragon.",
                PersonalBeat.Child when rules.Stage(relative.age)==ChildStage.Grown=>"“I found your old match tickets. Can we go through them together tonight?”",
                PersonalBeat.Child when rules.Stage(relative.age)==ChildStage.Teen=>"“Can we watch your debut together? I want to see how you handled the nerves.”",
                PersonalBeat.Child=>"“Can we put the match tickets in my scrapbook? I want to hear about your debut.”",
                _=>w.lastResult<0 ? "“That was a rough one. Fancy a coffee away from the cameras?”" :
                    "“The café has our old table free. Come tell me what’s really happening at the club.”"
            });
            Text($"One evening by {Days[rules.deadlineDay]}   /   Free","city-meta");
            if(child || story.Committed) Text($"Family bond +{rules.familyGain}"+(child ?
                $"   ·   Evenings {h.visits}/{rules.mentorVisits} for a future lesson" : "   ·   Closer bond"),"city-tag");
            else Text("Strengthen this friendship.","city-tag");
            Text($"Miss a promise   /   Morale −{AcademyWeek.BrokenWord}   ·   "+
                (child ? $"Family bond −{rules.familyLoss}" : $"Personal trust −{rules.trustLoss}"));
            if(!h.Pending)
            {
                void Reply(bool accept)
                {
                    if(Week!=w || !string.IsNullOrEmpty(save.fixture) ||
                        !w.ReplyPersonal(slot,rev,cityPack,rules,who,beat,accept)) return;
                    save.Store(); Draw();
                    if(accept) PersonalScreen();
                }
                Option("PromiseEvening","Save an evening",()=>Reply(true),true);
                Option("DeclineEvening","Pass this week   /   No penalty",()=>Reply(false));
                return;
            }
            if(w.Period!=2) { Text("Return in the evening through Today.","city-tag"); return; }
            var guide=new GlasswaterGuide(w,catalogue,cityPack);
            if(guide.evening?.person!=null) Text("This replaces tonight’s invitation from "+guide.evening.person.name+".","city-tag");
            foreach(var e in guide.visits) Text("You’ll miss this visit   /   "+e.title);
            if(guide.local!=null) Text("You’ll miss this visit   /   "+guide.local.title);
            Option("KeepEvening","Spend tonight together",()=>{
                if(Week!=w || !string.IsNullOrEmpty(save.fixture) || !w.SpendEvening(slot,rev)) return;
                save.Store(); Draw();
            },true);
        }

        void FamilyLinks(AcademyWeek w)
        {
            var h=w.homeLife;
            int slot=w.slot,rev=w.lifeRevision;
            if(h.siblingYear>0)
                Text($"Your {(h.siblingAdopted ? "adopted sibling" : "sibling")}   /   Age {w.Year-h.siblingYear}","city-tag");
            foreach(var s in w.city.stories)
                if(s.Together) Text($"{ContactName(s.person)}   /   {s.Relationship(cityPack.rules)}   ·   Trust {s.Trust(cityPack.rules)}","city-meta");
            if(!string.IsNullOrEmpty(h.report)) Text(h.report,"city-beat");
            if(w.Period==2 && h.Pending && w.slot==h.due)
                Text("Tonight is the deadline. Another evening activity will break your promise.","city-tag");
            if(w.PersonalInvite(cityPack,catalogue.familyLife,out var id)!=PersonalBeat.None || h.Pending)
                Option("FamilyInvite",PersonalLabel(w,h.Pending ? h.person : id),PersonalScreen,true);
            if(!h.mentor || h.used || w.Season!=1) return;
            Text("Your parent saved an afternoon for a private film review. Uses one regular review session and adds family bond.","city-beat");
            void Study(bool alone)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.ParentSession(slot,rev,alone)) return;
                save.Store(); Draw();
            }
            Option("StudyParent","Review film together   /   Afternoon",()=>Study(false),true)
                .SetEnabled(w.Period==1 && w.Available(11) && w.CanManageLife);
            Option("SkipParent","Pass on the family session",()=>Study(true));
        }

        void Children(AcademyWeek w)
        {
            var h=w.homeLife;
            int slot=w.slot,rev=w.lifeRevision;
            Text($"Evenings together   {h.visits} / {catalogue.familyLife.mentorVisits} for a parent film review","city-meta");
            if(h.otherYear>0)
            {
                Text("WHO TAKES THE SHIRT?","city-name");
                Text("Choose one child to play. You can change your pick until you confirm retirement. The other stays in the family.");
                foreach(bool older in new[]{true,false})
                {
                    bool selected=older==(w.childYear<h.otherYear);
                    int year=selected ? w.childYear : h.otherYear;
                    bool adopted=selected ? w.adopted : h.otherAdopted;
                    string label=(older ? "Older child" : "Younger child")+"   /   Age "+(w.Year-year)+(adopted ? "   ·   Adopted" : "");
                    var card=new VisualElement();
                    card.AddToClassList("heir-card");
                    card.EnableInClassList("chosen",selected);
                    body.Add(card);
                    ProfileText(card,label,"city-name");
                    int start=Math.Max(w.Year+1,year+16);
                    if(selected) ProfileText(card,$"Selected   /   Academy intake {start}","city-tag");
                    else card.Add(Option("ChooseSibling",$"Choose this child   /   Start in {start}",()=>{
                        if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.SwapSuccessor(slot,rev)) return;
                        save.Store(); Family();
                    }));
                    if(!selected) card.Q<Button>().SetEnabled(w.CanManageLife);
                }
            }
            else Text($"Successor   /   {(w.adopted ? "Adopted child" : "Child")}   ·   Age {w.Year-w.childYear}","city-name");
            if(h.otherYear==0 && w.Year>w.childYear && w.CanManageLife)
            {
                Option("SecondChild","Explore welcoming another child",()=>{
                    Detail("GROW YOUR FAMILY");
                    Text("Welcome a second child this evening. You can choose either child before retirement. The other stays in the family as a non-playable sibling.");
                    void Welcome(bool adoption)
                    {
                        if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.WelcomeSibling(slot,rev,adoption)) return;
                        save.Store(); Draw();
                    }
                    Option("SiblingAdopt","Confirm adoption",()=>Welcome(true));
                    Option("SiblingBirth","Confirm having a child",()=>Welcome(false));
                    Option("SiblingLater","Decide later",Family);
                }).SetEnabled(w.Period==2);
            }
        }
    }
}
