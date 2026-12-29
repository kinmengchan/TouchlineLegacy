using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum FeedTopic { Transfer, Spotlight, Honours, International, Family, Squad, Return, Preview }

    // Event text is frozen when it happens. A later transfer must not relabel old news.
    [Serializable]
    public sealed class Bulletin
    {
        public FeedTopic topic;
        public TerraceReply reply;
        public int slot,year;
        public string title,detail,fan,contact,message;
        public bool Private => topic==FeedTopic.Family || topic==FeedTopic.Squad;
        public bool Valid => topic>=FeedTopic.Transfer && topic<=FeedTopic.Preview && slot>=0 &&
            reply.Valid && (!Private || !reply.Closed) && (topic!=FeedTopic.Preview || reply.Closed) &&
            !string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(detail) &&
            !string.IsNullOrEmpty(contact) && !string.IsNullOrEmpty(message) &&
            (Private || !string.IsNullOrEmpty(fan));
    }

    // A read-only projection. The six match reports retain their existing quote and score.
    public readonly struct FeedItem
    {
        public readonly Bulletin story;
        public readonly MatchReport match;
        public FeedItem(Bulletin b) { story=b; match=null; }
        public FeedItem(MatchReport m) { story=null; match=m; }
        public TerraceReply Reply => story!=null ? story.reply : match?.reply ?? default;
        public int Slot => story?.slot ?? match.slot;
        public int Year => story?.year ?? match.year;
        public string Title => story?.title ?? match.Headline;
        public string Section => story!=null ? story.topic.ToString().ToUpperInvariant() : match.competition;
        public string Detail => story?.detail ?? match.score;
        public string Fan => story?.fan ?? match.Fan;
        public string Contact => story?.contact ?? (match.rivalry ? "malik" : "adi");
        public string Message => story?.message ?? (match.rivalry ?
            match.bench ? "I know what that bench feels like. Still racing you for the next start." :
            match.goals>0 ? "I saw the finish. Enjoy it. I’m coming for that shirt." :
                "No goal today. Fancy settling it on the training pitch tomorrow?" :
            match.bench ? "Bring your boots tomorrow. We’ll get a few touches in before training." :
            match.goals>0 ? "That finish deserves a replay. Save the clip for me." :
            match.passes>0 ? $"I counted {match.passes} completed. Remember the two taps next time." :
            "Tough one. I’m free for a passing session if you want company.");
        public string Column => story!=null ? story.detail : match.bench ? Analysis :
            (!string.IsNullOrEmpty(match.outcome) ? "We checked No. 7’s promise against the match sheet." :
            match.goals>1 ? "The finishers will take the headlines. No. 7 earned this one." :
            match.goals>0 && match.result<0 ? "A goal to take home, but no win to go with it." :
            match.goals>0 ? "A finish from the wing gives the crowd a moment to keep." :
            match.passes>0 && match.result>0 ? "No goal for No. 7, but those passes helped keep the ball moving." :
            match.passes>0 ? "The passes were there. The finish will have to wait." :
            "A quiet outing for No. 7. The next test is getting on the ball.")+"\n"+Analysis;
        public string Analysis => story!=null ? story.detail : match.bench ?
            "No minutes for No. 7. Any outstanding interview target waits for the next appearance." :
            $"{match.goals} goals   ·   {match.passes} completed passes"+
            (string.IsNullOrEmpty(match.outcome) ? "" : "\n"+match.outcome+$"   ·   Media {match.change:+0;-0;0}");
    }

    public sealed partial class FootballMedia
    {
        const int StoryLimit=12;
        public List<Bulletin> stories=new();

        internal FootballMedia CopyForOuting()
        {
            var copy=(FootballMedia)MemberwiseClone();
            copy.stories=new(stories);
            return copy;
        }

        internal bool Upgrade()
        {
            if(version==1) { stories=new List<Bulletin>(); version=2; }
            return Valid;
        }

        internal void Publish(FeedTopic topic,int slot,int year,string title,string detail,string fan,string contact,string message)
        {
            AddStory(new Bulletin {topic=topic,slot=slot,year=year,title=title,detail=detail,
                fan=fan,contact=contact,message=message});
        }

        internal void AddStory(Bulletin story)
        {
            stories.Insert(0,story);
            if(stories.Count>StoryLimit) stories.RemoveAt(StoryLimit);
        }

        public List<FeedItem> Feed(bool innerCircle)
        {
            var items=new List<FeedItem>();
            foreach(var b in stories)
                if(innerCircle || !b.Private) items.Add(new FeedItem(b));
            foreach(var report in reports)
            {
                int index=items.FindIndex(item=>item.Slot<report.slot);
                items.Insert(index<0 ? items.Count : index,new FeedItem(report));
            }
            return items;
        }
    }

    public sealed partial class AcademyWeek
    {
        public List<FeedItem> PhoneFeed(bool circle)
        {
            var items=media.Feed(circle);
            if(!Signed || items.Count>0) return items;
            // Preview the fixture without creating a historical report or announcing a start.
            string club=Team(0),opponent=Team(Opponent);
            var preview=new Bulletin {
                topic=FeedTopic.Preview,slot=slot,year=Year,
                title=club+(Away ? " travel to " : " host ")+opponent,
                detail=Away ? "All eyes on the right wing. Can No. 7 make an impression on the road?" :
                    "The home crowd wants to see No. 7 take on the fullback. Will the coach give the winger a chance?",
                fan=Away ? "I’m on the first train out. Give us something to sing about!" :
                    "I’ve got a seat by the corner flag. Send the winger down my side!",
                contact="owen",message=Recommended==0 ? "Stay ready. We’ll talk about your next chance when we know the team." :
                    "If you get on against "+opponent+", look over your shoulder before the first touch."
            };
            items.Add(new FeedItem(preview));
            return items;
        }

        void ChapterReaction(bool kept)
        {
            if(!IsArc(pledgeId)) return;
            string start=ArcStart(pledgeId);
            string detail=pledge.choice+"   /   "+(kept ? pledge.kept : pledge.missed);
            if(start=="arc.home" || start=="arc.room")
            {
                bool home=start=="arc.home";
                media.Publish(home ? FeedTopic.Family : FeedTopic.Squad,slot,Year,pledgeTitle,detail,null,
                    home ? crises.home : "adi",home ?
                        (kept ? "Thanks for making time. Let’s keep a date free next week." : "We missed you. Can we find another evening?") :
                        (kept ? "You got people talking again. That matters." : "The room’s still divided. Give it time."));
                return;
            }
            media.Publish(start=="arc.return" ? FeedTopic.Return : FeedTopic.Spotlight,slot,Year,
                pledgeTitle+"   /   "+(kept ? "No. 7 delivers" : "Questions remain"),detail,
                start=="arc.transfer" ? (kept ? "That’s a start. I’ve still got the old scarf." : "The old stand hasn’t forgotten.") :
                start=="arc.press" ? (kept ? "Play the whole interview this time." : "We’ve heard the promises. Where’s the follow-through?") :
                (kept ? "Good to see that confidence coming back." : "Give the comeback time."),
                "owen",kept ? "Keep a note of what worked. You’ll need it again." : "Leave the headlines to them. Let’s look at what you can change.");
        }
    }
}
