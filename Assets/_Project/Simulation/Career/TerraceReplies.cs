using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public enum TerraceChoice { Pending, Answer, Support, Challenge, Silent }

    [Serializable]
    public struct TerraceRules
    {
        public int replyDays,answerAttention,challengeAttention,supportMorale,challengeMorale,sponsorStep;
        public bool Valid => replyDays>0 && answerAttention>0 && challengeAttention>answerAttention &&
            supportMorale>0 && challengeMorale>0 && sponsorStep>0;
    }

    [Serializable]
    public struct TerraceReply
    {
        // Missing reply fields in older reports deserialize as an unanswered post.
        public int version;
        public TerraceChoice choice;
        public string words,reaction,effects;
        public bool Closed => choice!=TerraceChoice.Pending;
        public bool Public => Closed && choice!=TerraceChoice.Silent;
        public bool Valid => version==0 ? !Closed : version==1 && choice>=TerraceChoice.Answer &&
            choice<=TerraceChoice.Silent && !string.IsNullOrEmpty(effects) &&
            (Public ? !string.IsNullOrEmpty(words) && !string.IsNullOrEmpty(reaction) :
                string.IsNullOrEmpty(words) && string.IsNullOrEmpty(reaction));
    }

    public sealed partial class AcademyWeek
    {
        public bool CanReply(FeedItem post,TerraceRules rules)
        {
            if(!CanManageLife || !rules.Valid || post.match==null && post.story==null ||
                post.story?.Private==true || post.Reply.Closed || slot<post.Slot ||
                slot/3-post.Slot/3>=rules.replyDays) return false;
            if(post.match!=null) return media.reports.Contains(post.match);
            if(post.story.topic!=FeedTopic.Preview) return media.stories.Contains(post.story);
            // The opening preview is transient until a reply locks it to this fixture.
            var lead=PhoneFeed(false)[0];
            return lead.story?.topic==FeedTopic.Preview && !lead.Reply.Closed &&
                lead.Slot==post.Slot && lead.Title==post.Title;
        }

        public TerraceReply PreviewReply(FeedItem post,TerraceChoice choice,TerraceRules rules,CityRules people)
        {
            if(!CanReply(post,rules) || choice<TerraceChoice.Answer || choice>TerraceChoice.Silent) return default;
            return BuildReply(post,choice,rules,people,false);
        }

        public bool Respond(int expected,int revision,FeedItem post,TerraceChoice choice,TerraceRules rules,CityRules people)
        {
            if(expected!=slot || revision!=lifeRevision || !CanReply(post,rules) ||
                choice<TerraceChoice.Answer || choice>TerraceChoice.Silent) return false;
            if(post.story?.topic==FeedTopic.Preview) post=PhoneFeed(false)[0];
            var reply=BuildReply(post,choice,rules,people,true);
            if(post.match!=null) post.match.reply=reply;
            else
            {
                post.story.reply=reply;
                if(post.story.topic==FeedTopic.Preview) media.AddStory(post.story);
            }
            if(choice!=TerraceChoice.Silent)
                personality.Record(choice==TerraceChoice.Answer ? 'S' : choice==TerraceChoice.Support ? 'T' : 'R',"Terrace reply");
            lifeRevision++;
            return true;
        }

        TerraceReply BuildReply(FeedItem post,TerraceChoice choice,TerraceRules rules,CityRules people,bool commit)
        {
            var reply=new TerraceReply {version=1,choice=choice};
            if(choice==TerraceChoice.Silent)
            {
                reply.effects="No public reply. No change to your stats.";
                return reply;
            }
            bool support=choice==TerraceChoice.Support,challenge=choice==TerraceChoice.Challenge;
            bool opening=post.story?.topic==FeedTopic.Preview;
            bool criticism=post.match!=null && (post.match.result<0 || post.match.change<0) ||
                post.story?.topic==FeedTopic.Spotlight;
            reply.words=choice switch {
                TerraceChoice.Support=>opening ? "Watch Adi’s movement. He sees the pass before I do." :
                    "Everyone sees the finish. Give Adi some credit for the work he puts in every day.",
                TerraceChoice.Challenge=>"Malik, first one to the far post at training tomorrow? Bring your quickest boots.",
                _=>opening ? "I hear you. If I get the chance I’ll take the fullback on." :
                    criticism ? "I’ve read the criticism. I own my part in it. I’ll be back at work tomorrow." :
                    "I’ve read your messages. Thanks for sticking with us. Back to work tomorrow."
            };
            reply.reaction=support ? "Glad somebody mentioned Adi. We see the work too." :
                challenge ? "Somebody get a camera down to training. I want to see that race!" :
                criticism ? "Fair enough. Coming out and saying it matters." : "We’ll be there for the next one!";
            int buzz=support ? 0 : challenge ? rules.challengeAttention : rules.answerAttention;
            int mood=Clamp(room.morale+(support ? rules.supportMorale : challenge ? -rules.challengeMorale : 0));
            var changes=new List<string>();
            void Delta(string label,int change)
            {
                if(change!=0) changes.Add($"{label} {change:+0;-0}");
            }
            Delta("Attention",buzz);
            Delta("Morale",mood-room.morale);
            ref var sponsor=ref lifestyle.sponsor;
            int rep=sponsor.rep;
            if(sponsor.Active && !support)
            {
                rep=Math.Clamp(rep+(challenge ? -rules.sponsorStep : rules.sponsorStep),-sponsor.limit,sponsor.limit);
                Delta(sponsor.name+" sponsor REP",rep-sponsor.rep);
            }
            if(support || challenge)
            {
                string id=support ? "adi" : "malik";
                var before=city.Find(id);
                bool settled=challenge && Array.IndexOf(before.decisions,Connection.Resolve)>=0;
                if(!settled)
                {
                    var next=city.CopyContact(id);
                    next.TeamConnection(id,challenge);
                    var after=next.Find(id);
                    if(support) Delta("Adi bond",after.Bond(people)-before.Bond(people));
                    else Delta("Malik rivalry",after.Rivalry(people)-before.Rivalry(people));
                    if(commit) city=next;
                }
            }
            if(commit)
            {
                attention+=buzz;
                room.morale=mood;
                sponsor.rep=rep;
            }
            reply.effects=changes.Count==0 ? "No stat change." : string.Join("   ·   ",changes);
            return reply;
        }
    }
}
