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
            int brand=w.CampaignLive ? w.lifestyle.brand : w.lifestyle.sponsor.Active ?
                (w.lifestyle.sponsor.name==rules.campaigns[1].name ? 1 : 0) : w.CanSignCampaign(rules.campaigns[1].Quote(1,w.personality.Lead(catalogue.personality))) ? 1 : 0;
            Banner(rules.campaigns[brand].name.ToUpperInvariant(),w.CampaignPaid ? "PAID THIS WEEK" :
                w.CampaignLive ? "BOOKED   /   DUE SUNDAY" : "ENDORSEMENTS",lifestyleTile:6+brand);
            Option("Sponsors",w.CampaignLive ? "Review your booking" : "View sponsorships",Sponsorships,true);
            var sponsor=w.lifestyle.sponsor;
            Option("Partners",sponsor.Active ? sponsor.name+"   /   "+ProgressLabel(sponsor) : "Compare exclusive contracts",Partners);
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

        static string Metric(SponsorTerms terms) => terms.goals ? "goals" : "completed passes";
        static string ProgressLabel(Partnership s) => $"{s.total}/{s.terms.target} {Metric(s.terms)}";

        void Partners()
        {
            var w=Week;
            var rules=catalogue.lifestyle;
            var s=w.lifestyle.sponsor;
            int slot=w.slot,revision=w.lifeRevision;
            Detail(s.Active ? "YOUR CONTRACT" : "CHOOSE A PARTNER");
            Text($"REP {w.Reputation}    /    SPONSOR REP {s.rep:+0;-0;0}    /    {w.lifestyle.jobs} JOBS","city-meta");
            if(!string.IsNullOrEmpty(s.news)) Text(s.news,"city-tag");
            if(s.Active)
            {
                Text(s.name,"city-name");
                Text(ProgressLabel(s),"city-tag");
                Text($"{s.terms.games-s.games} club appearances left. Finish on target for {s.terms.bonus} CR and +{s.terms.reward} sponsor REP. Miss for −{s.terms.penalty} sponsor REP.");
                Option("PartnerJobs","View weekly appearances",Sponsorships);
            }
            else
            {
                if(w.CampaignLive || w.CampaignPaid) Text("Finish or release your booking. After a paid job, return Monday.","city-tag");
                else if(!w.CanPartner(rules)) Text($"Requires {rules.partnershipJobs} paid jobs and {rules.partnershipRep} REP on a free slot.","city-tag");
                for(int i=0;i<rules.contracts.Length;i++)
                {
                    int index=i;
                    var d=rules.contracts[i];
                    string title=rules.campaigns[i].name.ToUpperInvariant();
                    string target=$"{d.target} {Metric(d)} over {d.games} club appearances";
                    string payout=$"Hit   +{d.bonus} CR   /   +{d.reward} REP       Miss   −{d.penalty} REP";
                    Banner(title,d.goals ? "FINISHER" : "PLAYMAKER",lifestyleTile:6+i);
                    Text(target,"city-name");
                    Text(payout,"city-meta");
                    void Review(bool stretch)
                    {
                        var terms=AcademyWeek.PartnerTerms(rules,index,stretch);
                        Detail("EXCLUSIVE CONTRACT");
                        Banner(title,"PERFORMANCE BONUS",lifestyleTile:6+index);
                        Text($"{terms.target} {Metric(terms)} over {terms.games} club appearances","city-name");
                        Text($"Hit   +{terms.bonus} CR   /   +{terms.reward} REP       Miss   −{terms.penalty} REP","city-tag");
                        var a=rules.agent;
                        Text($"Agent trust   /   Hit +{a.hitTrust}    Miss −{a.missTrust}");
                        if(w.AgentTrust(a)>=a.trusted)
                            Option("StretchTerms",stretch ? "Return to standard terms" :
                                $"{a.name}   /   +{a.extraTargets[index]} {Metric(d)} for +{a.extraBonus[index]} CR",()=>Review(!stretch));
                        Text($"Only this brand’s weekly jobs are available until the final appearance. The bonus pays then. Sponsor REP is capped at ±{rules.repLimit}.");
                        Text("Played and simulated club appearances count. National matches and unused bench games pause the contract.");
                        Option("ConfirmPartner","Sign exclusive contract",()=>{
                            if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.SignPartner(slot,revision,rules,index,stretch)) return;
                            save.Store(); Partners();
                        },true);
                        Option("DeclinePartner","Back to offers",Partners);
                    }
                    Option("ReviewPartner"+i,"Review terms",()=>Review(false))
                        .SetEnabled(w.CanPartner(rules) && string.IsNullOrEmpty(save.fixture));
                }
            }
            Option("PartnersBack","Back to collection",LifestyleHub);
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
            if(w.lifestyle.sponsor.Active) Option("WeeklyPartner","Exclusive   /   "+w.lifestyle.sponsor.name,Partners);
            if(w.CampaignPaid) Text(w.lifestyle.news+" New offers on Monday.","city-tag");
            else Text("One appearance per week. Book for free and attend on a free afternoon by Sunday. Miss it and the fee expires.");
            for(int i=0;i<rules.campaigns.Length;i++)
            {
                int brand=i;
                if(w.CampaignLive && brand!=w.lifestyle.brand) continue;
                var lead=w.personality.Lead(catalogue.personality);
                var d=w.CampaignLive ? w.lifestyle.agreement : rules.campaigns[brand].Quote(brand,lead);
                if(w.lifestyle.sponsor.Active && w.lifestyle.sponsor.name!=d.name) continue;
                Banner(d.name.ToUpperInvariant(),d.fee+" CR   /   AFTERNOON",lifestyleTile:6+brand);
                Text(d.pitch);
                Text($"Energy −{d.energy}    /    Fatigue +{d.fatigue}    /    Attention +{d.attention}","city-meta");
                if(!w.CampaignLive)
                {
                    if(lead!=null && lead.brand==brand)
                        Text($"{lead.name}   /   Fee includes +{lead.feeBoost} CR"+
                            (lead.jobDiscount>0 ? $"   ·   {lead.jobDiscount} fewer prior appearances needed" : ""),"city-tag");
                    if(d.requiredJobs>0 || d.reputation>0) Text($"Requires {d.reputation} REP and {d.requiredJobs} appearances","city-tag");
                    if(!w.CampaignPaid) Option("SignSponsor"+brand,"Book this week",()=>
                        Commit(()=>w.SignCampaign(slot,rev,rules,brand,catalogue.personality)),true).SetEnabled(w.CanSignCampaign(d));
                    if(w.CanSignCampaign(d))
                    {
                        if(w.CanCounterCampaign(rules))
                            Option("CounterSponsor"+brand,$"Add fan Q&A   /   +{rules.fanPremium} CR   ·   −{rules.fanEnergy} energy   ·   +{rules.fanAttention} attention",
                                ()=>Commit(()=>w.SignCampaign(slot,rev,rules,brand,catalogue.personality,true)));
                        else Text($"Fan Q&A unlocks at +{rules.fanThreshold} fan support   ·   Now {w.media.standing.support:+0;-0;0}","city-meta");
                    }
                    continue;
                }
                var preview=w.PreviewCampaign(false);
                if(preview==null) Text(w.CampaignSlot ? "Rest to recover energy first." : "Come back on a free afternoon.","city-tag");
                else
                {
                    Text($"Afterwards   /   Energy {preview.energy}   ·   Fatigue {preview.fatigue}","city-tag");
                    if(brand==0 && w.CommunityReturn)
                        Text("Share the fee to help the youth team at "+w.journey.firstClub+".","city-tag");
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
