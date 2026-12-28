using System;
using Touchline.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        static readonly string[] ItemNames={"Road bike","Hatchback","Tide boots","Varsity jacket","Dining room","Home cinema"};

        static Image LifestyleArt(int tile) => new Image {
            name="VenueScene",image=Resources.Load<Texture2D>("Glasswater/Lifestyle"),
            uv=new Rect(tile%2*.5f+.004f,1-(tile/2+1)*.25f+.004f,.492f,.242f),
            scaleMode=ScaleMode.StretchToFill,pickingMode=PickingMode.Ignore
        };

        Image HomeArt(District area)
        {
            var room=Week.apartment ? LifestyleItem.Cinema : LifestyleItem.DiningRoom;
            return area==District.Home && Week.lifestyle.Owns(room) ? LifestyleArt((int)room) :
                VenueArt.Scene(area,Week.apartment,Week.Period);
        }

        void LifestyleHub()
        {
            var w=Week;
            var rules=catalogue.lifestyle;
            Detail("LIFESTYLE");
            Text($"{w.credits} CR    /    MONDAY +{w.WeeklyNet}    /    {w.lifestyle.jobs} APPEARANCES","city-meta");
            int brand=w.CampaignLive ? w.lifestyle.brand : w.CanSignCampaign(rules.campaigns[1]) ? 1 : 0;
            Banner(rules.campaigns[brand].name.ToUpperInvariant(),w.CampaignPaid ? "PAID THIS WEEK" :
                w.CampaignLive ? "BOOKED   /   DUE SUNDAY" : "ENDORSEMENTS",lifestyleTile:6+brand);
            Option("Sponsors",w.CampaignLive ? "Review your booking" : "View sponsorships",Sponsorships,true);
            var grid=new VisualElement();
            grid.AddToClassList("style-grid");
            body.Add(grid);
            foreach(LifestyleItem item in Enum.GetValues(typeof(LifestyleItem)))
            {
                int index=(int)item;
                var tile=new Button(()=>ReviewStyle(item)){name="Shop"+item};
                var art=LifestyleArt(index);
                art.StretchToParentSize();
                tile.Add(art);
                string status=w.lifestyle.Wears(item) ? "ON" : w.lifestyle.Owns(item) ? "OWNED" : rules.prices[index]+" CR";
                tile.Add(new Label(ItemNames[index]+"   /   "+status){pickingMode=PickingMode.Ignore});
                grid.Add(tile);
            }
            Option("LifestyleBudget","Home and travel budget",Budget);
        }

        void ReviewStyle(LifestyleItem item)
        {
            var w=Week;
            var rules=catalogue.lifestyle;
            int slot=w.slot,rev=w.lifeRevision,index=(int)item;
            bool owned=w.lifestyle.Owns(item),outfit=item==LifestyleItem.Boots || item==LifestyleItem.Jacket;
            Detail("THE COLLECTION");
            Banner(ItemNames[index].ToUpperInvariant(),owned ? "OWNED" : rules.prices[index]+" CR",lifestyleTile:index);
            Text(item switch {
                LifestyleItem.Bicycle=>"Ride to club and film outings without the travel cost. Town trips still need transport.",
                LifestyleItem.Car=>$"Free travel for all outings from age {rules.drivingAge}. No running costs.",
                LifestyleItem.Boots=>"Wear cyan trim in career matches. Your football ratings stay the same.",
                LifestyleItem.Jacket=>"Feature the jacket on your player profile. Your football ratings stay the same.",
                LifestyleItem.DiningRoom=>"Host family dinner at your family home. The room stays there when you move.",
                _=>"Review match footage at your apartment. The upgrade is only active while living there."
            },"city-beat");
            if(!owned) Text($"Balance   {w.credits} → {w.credits-rules.prices[index]} CR    /    Monday +{w.WeeklyNet}","city-meta");
            if(!owned || outfit)
                Option("ConfirmStyle",owned ? (w.lifestyle.Wears(item) ? "Take off" : "Wear") : "Confirm purchase",()=>{
                    if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.Shop(slot,rev,rules,item)) return;
                    save.Store(); LifestyleHub();
                },true).SetEnabled(string.IsNullOrEmpty(save.fixture) && (owned ? w.CanManageLife : w.CanBuy(rules,item)));
            Option("CancelStyle","Back to collection",LifestyleHub);
        }

        void Sponsorships()
        {
            var w=Week;
            var rules=catalogue.lifestyle;
            int slot=w.slot,rev=w.lifeRevision;
            Detail("ENDORSEMENTS");
            Text($"REP {w.Reputation}    /    {w.lifestyle.jobs} APPEARANCES    /    {w.credits} CR","city-meta");
            void Commit(Func<bool> change,bool advance=false)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !change()) return;
                save.Store(); Draw();
                if(!advance) Sponsorships();
            }
            if(w.CampaignPaid) Text(w.lifestyle.news+" New offers on Monday.","city-tag");
            else Text("One appearance per week. Book for free and attend on a free afternoon by Sunday. Miss it and the fee expires.");
            for(int i=0;i<rules.campaigns.Length;i++)
            {
                int brand=i;
                if(w.CampaignLive && brand!=w.lifestyle.brand) continue;
                var d=w.CampaignLive ? w.lifestyle.agreement : rules.campaigns[brand];
                Banner(d.name.ToUpperInvariant(),d.fee+" CR   /   AFTERNOON",lifestyleTile:6+brand);
                Text(d.pitch);
                Text($"Energy −{d.energy}    /    Fatigue +{d.fatigue}    /    Attention +{d.attention}","city-meta");
                if(!w.CampaignLive)
                {
                    if(d.requiredJobs>0 || d.reputation>0) Text($"Requires {d.reputation} REP and {d.requiredJobs} appearances","city-tag");
                    if(!w.CampaignPaid) Option("SignSponsor"+brand,"Book this week",()=>
                        Commit(()=>w.SignCampaign(slot,rev,rules,brand)),true).SetEnabled(w.CanSignCampaign(d));
                    continue;
                }
                var preview=w.PreviewCampaign(false);
                if(preview==null) Text(w.CampaignSlot ? "Rest to recover energy first." : "Come back on a free afternoon.","city-tag");
                else
                {
                    Text($"Afterwards   /   Energy {preview.energy}   ·   Fatigue {preview.fatigue}","city-tag");
                    Option("KeepFee",$"Attend   /   Keep fee   →   {preview.credits} CR",()=>Commit(()=>w.FulfilCampaign(slot,rev,false),true),true);
                    var shared=w.PreviewCampaign(true);
                    Text($"Share {d.share} CR   /   Family +{d.family}   ·   Chemistry +{d.chemistry}");
                    Option("ShareFee",$"Attend and share   →   {shared.credits} CR",()=>Commit(()=>w.FulfilCampaign(slot,rev,true),true));
                }
                Option("CancelSponsor","Release booking",()=>Commit(()=>w.CancelCampaign(slot,rev))).SetEnabled(w.CanManageLife);
            }
            Option("SponsorBack","Back to collection",LifestyleHub);
        }
    }
}
