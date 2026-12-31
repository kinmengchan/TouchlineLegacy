using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        Label FeedText(VisualElement parent,string text,string style)
        {
            var label=new Label(CareerCopy(text));
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }

        void FrontPage(VisualElement content,FeedItem item)
        {
            var cover=new VisualElement();
            cover.AddToClassList("post-cover");
            var picture=HomeArt(item.story?.topic==FeedTopic.Transfer ? District.Ground : District.Stadium);
            picture.StretchToParentSize(); cover.Add(picture);
            FeedText(cover,"THE GLASSWATER POST","paper-name");
            content.Add(cover);
            FeedText(content,item.Title,"paper-lead");
            FeedText(content,item.Year+"   /   "+item.Section+"\n"+item.Detail,"paper-score");
            if(item.match is MatchReport match)
            {
                if(match.bench) FeedText(content,item.Analysis,"phone-copy");
                else
                {
                    var strip=new VisualElement {name="NewsStats"};
                    strip.AddToClassList("prep-stats"); content.Add(strip);
                    void Metric(string value,string title)
                    {
                        var cell=new VisualElement(); strip.Add(cell);
                        ProfileText(cell,value,"prep-number");
                        ProfileText(cell,title,"prep-caption");
                    }
                    Metric(save.identityV1.style.Number.ToString("00"),"Player");
                    Metric(match.goals.ToString(),"Goals");
                    Metric(match.passes.ToString(),"Passes made");
                    if(!string.IsNullOrEmpty(match.outcome))
                        FeedText(content,$"{match.outcome}   ·   Media {match.change:+0;-0;0}","phone-copy");
                }
                FeedText(content,"FROM THE STANDS","phone-meta");
                FeedText(content,match.Fan,"fan-line");
            }
            if(!string.IsNullOrEmpty(item.match?.quote))
                FeedText(content,"No. 7 on record   /   “"+item.match.quote+"”","phone-quote");
        }

        void SocialTabs(VisualElement content,bool circle,Action<string> show)
        {
            var tabs=new VisualElement();
            tabs.AddToClassList("feed-tabs");
            content.Add(tabs);
            void Tab(string id,string label,bool current)
            {
                var button=new Button(()=>show(id)){name="Phone"+id+"Tab",text=label};
                button.EnableInClassList("active",current);
                tabs.Add(button);
            }
            Tab("Social","THE TERRACE",!circle);
            Tab("Circle","INNER CIRCLE",circle);
        }

        void FeedVoice(VisualElement parent,string name,string words,string contact=null)
        {
            var row=new VisualElement();
            row.AddToClassList("feed-voice");
            parent.Add(row);
            var person=contact==null ? null : Array.Find(cityPack.people,p=>p.id==contact);
            if(person!=null)
            {
                var image=CityScreen.Portrait(person);
                image.AddToClassList("feed-face"); row.Add(image);
            }
            else
            {
                var avatar=FeedText(row,contact!=null ? "H" : name.StartsWith("@") ? name.Substring(1,1) : "GP","feed-icon");
                if(name.StartsWith("@")) avatar.AddToClassList("supporter");
            }
            var copy=new VisualElement();
            copy.AddToClassList("feed-copy"); row.Add(copy);
            FeedText(copy,name,"feed-author");
            FeedText(copy,words,"feed-line");
        }

        void ReplyPanel(VisualElement content,FeedItem item,TerraceChoice draft,Action<TerraceChoice> select,Action confirm)
        {
            var result=Week.PreviewReply(item,draft,catalogue.terrace,cityPack.rules);
            if(!result.Closed) return;
            FeedText(content,item.Title,"feed-title");
            var options=new VisualElement();
            options.AddToClassList("reply-options"); content.Add(options);
            void Choice(TerraceChoice choice,string text)
            {
                var button=new Button(()=>select(choice)){name="Reply"+choice,text=text};
                button.EnableInClassList("active",choice==draft);
                options.Add(button);
            }
            Choice(TerraceChoice.Answer,item.match?.result<0 || item.match?.change<0 ||
                item.story?.topic==FeedTopic.Spotlight ? "Own the criticism" : "Answer the fans");
            Choice(TerraceChoice.Support,"Back Adi");
            Choice(TerraceChoice.Challenge,"Challenge Malik");
            Choice(TerraceChoice.Silent,"Stay silent");
            var panel=new VisualElement();
            panel.AddToClassList("feed-post"); content.Add(panel);
            FeedText(panel,result.Public ? "YOUR POST    /    PREVIEW" : "KEEP IT PRIVATE","feed-tag");
            FeedText(panel,result.Public ? "“"+result.words+"”" : "Leave this discussion without a public response.","reply-preview");
            FeedText(panel,result.effects,"feed-author");
            FeedText(panel,"One decision per thread. No time spent.","feed-line");
            var send=new Button(confirm) {name="ReplyConfirm",text=result.Public ? "Post to the Terrace" : "Confirm silence"};
            send.AddToClassList("active"); panel.Add(send);
        }

        void SocialPost(VisualElement parent,FeedItem item,bool circle,Action discuss,int index)
        {
            var card=new VisualElement();
            card.AddToClassList("feed-post"); parent.Add(card);
            FeedText(card,item.Section+"    /    "+item.Year+"   ·   "+Days[item.Slot/3%7],"feed-tag");
            FeedText(card,item.Title,"feed-title");
            if(circle)
            {
                FeedText(card,item.Detail,"feed-line");
                FeedVoice(card,ContactName(item.Contact),item.Message,item.Contact);
                if(item.Reply.choice==TerraceChoice.Support)
                    FeedVoice(card,ContactName("adi"),"Saw your post. Thanks for having my back.","adi");
                if(item.Reply.choice==TerraceChoice.Challenge)
                    FeedVoice(card,ContactName("malik"),"You’re on. I’ll be waiting at the far post.","malik");
                return;
            }
            bool thread=discuss==null;
            if(item.match!=null) FeedText(card,item.Detail,"feed-line");
            FeedVoice(card,"Nia Vale    /    The Post",item.Column);
            if(!string.IsNullOrEmpty(item.match?.quote))
                FeedText(card,"YOU   /   “"+item.match.quote+"”","phone-quote");
            FeedVoice(card,item.Slot/21%2==0 ? "@RailEnd" : "@AwayCoach",item.Fan);
            if(item.Reply.Public)
            {
                FeedText(card,"YOU    /    “"+item.Reply.words+"”","phone-quote");
                FeedVoice(card,"@StandThree",item.Reply.reaction);
            }
            if(thread)
            {
                if(item.match is MatchReport report)
                {
                    FeedVoice(card,"@RowSeven",report.Reaction);
                    if(!string.IsNullOrEmpty(report.quote))
                        FeedVoice(card,"@TouchlineChat",report.answer==PressAnswer.Score ?
                            "I’m saving this. We’ll be watching the scoreboard." : "Good. Get the midfield involved.");
                }
                else FeedVoice(card,"@RowSeven",item.story.topic switch {
                    FeedTopic.Preview=>"I want to see who links up with No. 7. A quick one-two could open that side up.",
                    FeedTopic.Transfer=>"I want to hear the reception when the teams walk out.",
                    FeedTopic.International=>"That shirt means everything to us.",
                    FeedTopic.Honours=>"Somebody save tomorrow’s front page for me.",
                    FeedTopic.Return=>"I remember how quiet it got when that shirt was missing.",
                    _=>"Let’s hear the whole story before we make up our minds."
                });
            }
            else
            {
                var button=new Button(discuss){name="PhoneThread"+index,text="Read discussion    ›"};
                button.AddToClassList("feed-link"); card.Add(button);
            }
        }
    }
}
