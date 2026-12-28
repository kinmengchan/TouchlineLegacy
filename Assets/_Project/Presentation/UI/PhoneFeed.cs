using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static Label FeedText(VisualElement parent,string text,string style)
        {
            var label=new Label(text);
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
            if(item.match!=null) FeedText(content,item.Analysis,"phone-copy");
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
                return;
            }
            bool thread=discuss==null;
            if(item.match!=null) FeedText(card,item.Detail,"feed-line");
            FeedVoice(card,"Nia Vale    /    The Post",item.Column);
            if(!string.IsNullOrEmpty(item.match?.quote))
                FeedText(card,"YOU   /   “"+item.match.quote+"”","phone-quote");
            FeedVoice(card,item.Slot/21%2==0 ? "@RailEnd" : "@AwayCoach",item.Fan);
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
