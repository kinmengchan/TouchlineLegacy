using System;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static string Subject(CareerLetter l) => l.role switch {
            Correspondent.Coach=>"The red notebook",
            Correspondent.Teammate=>"A signal of our own",
            Correspondent.Rival=>"Two shirts on one hook",
            _=>"A date in pencil"
        };

        static (string question,string first,string second,string next,string ending) LetterStory(CareerLetter l)
        {
            bool first=l.reply==1;
            // A family keepsake works even before the child can write a letter.
            if(l.person==AcademyWeek.ChildContact)
                return ("A tiny handprint marks a page in the family calendar. What will you save time for next season?",
                    "A long dinner at home.","A walk with the phones off.",
                    first ? "The handprint has a date beside it now. There’s a place for you at the table tonight." :
                        "A pencilled path runs from the handprint to the water. Time for that walk?",
                    first ? "You drew a football next to the handprint and told the story of your first goal." :
                        "You followed the path together and watched the last ferry come in.");
            switch(l.role)
            {
                case Correspondent.Coach:
                    return ((l.kept ? "You did what you said you would. " : "That first plan didn’t work out. ")+
                        "I’m filling a notebook for the next intake. What should I put on page one?",
                        "Look before the ball arrives.","Study the mistakes on film.",
                        first ? "A kid read your page and started calling out the colour of the bib behind him. Can you try his version?" :
                            "I left a blank page beside the first mistake. A kid filled it with three better options. I’ve sent you the clip.",
                        first ? "He checks both shoulders now. I’ve put your names side by side." : "I’ve kept your notes with his. Two generations on one page.");
                case Correspondent.Teammate:
                    return ((l.kept ? "We found each other that day. " : "We never quite got the timing right. ")+
                        "I’m drawing up a move on the back of the team photo. Where do you want me?",
                        "Two taps. Come short.","Go wide. I’ll wait for the cross.",
                        first ? "Found the photo in my boots. Two taps still works. Try the one-two with whoever’s beside you today." :
                            "The ink’s faded but I can still see that run to the corner. Try the cross early and tell me if it works.",
                        first ? "The photo has a new arrow on it. That return pass was yours." : "Now we have a name for it. The postcard cross.");
                case Correspondent.Rival:
                    return ((l.kept ? "You backed up the big talk. " : "We left something unfinished. ")+
                        "There was only room for one shirt on that hook. If we start again, what’s the deal?",
                        "Teach each other a turn.","Keep the race alive.",
                        first ? "I’ve sent you the turn I used to hide at training. Take it across your body, then show me yours." :
                            "Remember our race? My new time is on the back of the photo. Give me one honest sprint.",
                        first ? "I tried your turn this morning. Don’t tell anyone where I learned it." : "I’ve pinned both times above my boots. Your move next year.");
                default:
                    return ((l.kept ? "I liked that evening together. " : "I’m glad we finally sat down and talked. ")+
                        "When the new fixtures come out, what should I put in the calendar?",
                        "A long dinner at home.","A walk with the phones off.",
                        first ? "I kept that date in pencil. There’s room at the table tonight. Bring a story I haven’t heard." :
                            "I found the old calendar. You drew a path all the way down to the water. Shall we walk it?",
                        first ? "We were still talking when the kitchen went dark. I’m keeping this date." : "We made it to the water before either of us mentioned football.");
            }
        }

        string LetterLabel(CareerLetter l) => ContactName(l.person)+"   /   "+Subject(l);
        void ReadLetter(CareerLetter l)
        {
            var w=Week;
            int slot=w.slot,revision=w.lifeRevision;
            var story=LetterStory(l);
            Detail(Subject(l));
            Conversation(ContactName(l.person),l.Returning ? "A season later" : "Personal mail",
                District.Home,Attire.OffDuty,l.Returning ? Reaction.Warm : Reaction.Reflective,
                Array.Find(cityPack.people,p=>p.id==l.person),FamilySpeaker(l.person,catalogue.familyLife));
            if(!string.IsNullOrEmpty(l.club)) Text(l.club+"    /    S"+l.season.ToString("00"),"city-meta");
            Text(l.origin,"city-tag");
            bool ready=w.LetterReady(l,cityPack);
            if(!l.Returning || l.Finished || !ready) Dialogue(story.question);
            if(l.Returning) Dialogue(l.reply==1 ? story.first : story.second,true);
            if(l.Returning && (ready || l.Finished)) Dialogue(story.next);
            if(l.Finished)
            {
                Text(l.ending==1 ? story.ending : "You sent a note instead and kept the day free.","city-tag");
                return;
            }
            if(!ready)
            {
                Text(l.Returning ? "Reply sent. Check Messages in a later season." : "Check Messages when this letter is available.");
                return;
            }
            void Answer(int choice)
            {
                if(Week!=w || !string.IsNullOrEmpty(save.fixture) || !w.ReplyLetter(slot,revision,l,cityPack,choice)) return;
                save.Store();
                if(!l.Returning) { Draw(); return; }
                Detail(Subject(l));
                Text(choice==1 ? story.ending : "You sent a note instead and kept the day free.","city-beat");
                if(choice==1) Meters();
                Option("LetterDone","Return to Today",()=>Draw(),true);
            }
            if(!l.Returning)
            {
                Text("Reply now   ·   No time spent. Your answer shapes next season’s letter.","city-tag");
                Option("LetterFirst",story.first,()=>Answer(1),true);
                Option("LetterSecond",story.second,()=>Answer(2));
                return;
            }
            bool canBook=w.CanBookLetter(l);
            string when=l.Activity==12 ? "evening" : "afternoon";
            if(canBook)
            {
                var after=w.Preview(l.Activity);
                Text($"Uses this {when}   /   Energy {w.energy} → {after.energy}   ·   Fatigue {w.fatigue} → {after.fatigue}","city-tag");
                if(l.role==Correspondent.Rival)
                    Text(l.reply==1 ? "Build your bond and settle the shirt rivalry." : "Keep the shirt rivalry alive.");
                else if(l.person!=AcademyWeek.ChildContact) Text("Strengthen your bond with "+ContactName(l.person)+".");
                Text("Other plans for this slot will close.");
            }
            else Text("Come back on a free "+when+" when you can do this activity. The letter will wait.","city-tag");
            Option("LetterBook",AcademyWeek.Sessions[l.Activity].name,()=>Answer(1),true).SetEnabled(canBook);
            Option("LetterClose","Send a note and close this story",()=>Answer(2));
        }
    }
}
