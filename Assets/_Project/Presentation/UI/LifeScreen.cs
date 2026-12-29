using System;
using Touchline.Domain;

namespace Touchline.Presentation
{
    internal sealed partial class AcademyHub
    {
        void LifeVisit(LifeEvent offer)
        {
            var w=Week;
            int slot=w.slot,rev=w.lifeRevision;
            Detail(offer.Fame ? $"IN THE SPOTLIGHT   /   REP {w.Reputation}" : "OFF THE PITCH");
            Banner(offer.title.ToUpperInvariant(),offer.place+"   /   "+w.credits+" CR",GlasswaterGuide.Locate(offer.place));
            Text(offer.story,"city-beat");
            void Answer(int index)
            {
                if(w!=Week || !string.IsNullOrEmpty(save.fixture) ||
                    !w.ChooseLife(catalogue.Outings,slot,rev,offer.id,index)) return;
                save.Store(); Draw();
            }
            for(int i=0;i<offer.routes.Length;i++)
            {
                int index=i;
                var r=offer.routes[i];
                var after=w.PreviewLife(catalogue.Outings,offer.id,i);
                string via=w.Journey(r) switch {
                    JourneyKind.Travel=>"Afternoon + evening   /   Travel",
                    JourneyKind.Bicycle=>"Afternoon   /   Cycle to the club",
                    JourneyKind.Car=>"Afternoon   /   Drive yourself",
                    JourneyKind.Pass=>"Afternoon   /   Uses travel pass",
                    JourneyKind.HomeCamera=>"Afternoon   /   Home camera",
                    JourneyKind.Walk=>"Afternoon   /   Walk from apartment",
                    _=>"Afternoon   /   Local"
                };
                Text(via,"city-meta");
                if(after!=null)
                {
                    int effort=r.trip=="film" ? -AcademyWeek.Sessions[11].cost : r.energy;
                    if(effort!=0) Text($"Activity   {effort:+0;-0} energy    {r.load:+0;-0;0} fatigue","city-tag");
                    Text($"Energy {w.energy} → {after.energy}    Fatigue {w.fatigue} → {after.fatigue}    Ready {w.Readiness} → {after.Readiness}");
                    if(after.slot==slot+2) Text("Forecast for tomorrow morning. Skips evening plans.","city-tag");
                    if(r.turnout>0) Text("Home turnout   +"+r.turnout+" percentage points","city-tag");
                    if(r.attention>0) Text("Public attention   +"+r.attention,"city-tag");
                    if(r.bond>0) Text("Family bond   +"+r.bond,"city-tag");
                    if(r.trust>0) Text("Coach trust   +"+r.trust,"city-tag");
                    if(r.chemistry>0) Text("Chemistry   +"+r.chemistry,"city-tag");
                }
                else Text(w.credits<r.cost ? "Not enough credits" : "Unavailable this afternoon","city-tag");
                Option("LifeRoute"+i,r.name+(r.fee>0 ? "   /   +"+r.fee+" CR" : r.cost>0 ? "   /   −"+r.cost+" CR" : "   /   Free"),()=>Answer(index),i==0)
                    .SetEnabled(after!=null);
            }
            Option("LifeBudget","Travel and home   /   Check budget",Budget);
            Option("LifePass",offer.Fame ? "Pass on this story" : "Decline privately this week",()=>Answer(-1));
        }

        void Budget()
        {
            var w=Week;
            int slot=w.slot,rev=w.lifeRevision;
            Detail("HOME & TRAVEL");
            Banner(w.credits+" CREDITS",w.apartment ? "CLUB DISTRICT" : "FAMILY HOME",District.Home);
            Text($"Weekly income   +{AcademyWeek.Allowance+w.weeklyBonus}     Rent   −{(w.apartment ? AcademyWeek.WeeklyRent : 0)}","city-meta");
            Text($"Next Monday   +{w.WeeklyNet} CR net","city-tag");
            Option("BudgetStyle","Lifestyle   /   Sponsors and shopping",LifestyleHub);
            var offer=w.LifeOffer(catalogue.Outings);
            if(offer!=null) Option("BudgetEvent","Return to "+offer.title,()=>LifeVisit(offer),true);
            bool open=w.CanManageLife && string.IsNullOrEmpty(save.fixture);
            void Purchase(LivingChoice choice,string title,string note,int cost)
            {
                Option("Review"+choice,title,()=>{
                    Detail("REVIEW YOUR CHOICE");
                    Text(title,"city-name");
                    Text(note,"city-beat");
                    Text($"Balance   {w.credits} → {w.credits-cost} CR","city-meta");
                    int net=w.WeeklyNet+(choice==LivingChoice.MoveOut ? AcademyWeek.WeeklyRent :
                        choice==LivingChoice.Apartment ? -AcademyWeek.WeeklyRent : 0);
                    Text($"Next Monday   +{net} CR net","city-tag");
                    Option("ConfirmLife","Confirm",()=>{
                        if(w!=Week || !string.IsNullOrEmpty(save.fixture) || !w.ManageLife(slot,rev,choice)) return;
                        save.Store(); Budget();
                    },true);
                    Option("CancelLife","Keep things as they are",Budget);
                }).SetEnabled(open && w.credits>=cost);
            }
            if(w.PassReady) Text("Travel pass   /   Expires Monday","city-tag");
            else if(offer!=null && Array.Exists(offer.routes,r=>w.Journey(r)==JourneyKind.Travel))
                Purchase(LivingChoice.TravelPass,$"Travel pass   /   {AcademyWeek.PassFare} CR",
                    "Skip one journey this week. The pass is used on your next distant outing and expires on Monday.",AcademyWeek.PassFare);
            else Text("Travel passes are available when an outing needs a journey.");
            Text("Pass saves one journey. Camera and apartment save travel on eligible outings.","city-tag");
            if(w.cameraOwned) Text("Home camera   /   Owned","city-tag");
            else Purchase(LivingChoice.Camera,$"Home camera   /   {AcademyWeek.CameraCost} CR",
                "Watch team screenings at home during film events. Ordinary club film review remains free.",AcademyWeek.CameraCost);
            if(w.apartment) Purchase(LivingChoice.MoveOut,"Move out   /   Return deposit",
                w.usedCommute ? $"Move home now. This week’s commute was used, so {AcademyWeek.WeeklyRent} CR is due from the deposit." :
                "Return to the family home. Get your deposit back now and stop paying rent.",-w.DepositReturn);
            else Purchase(LivingChoice.Apartment,$"Apartment   /   {AcademyWeek.Deposit} CR deposit",
                $"Save the trip to club outings and screenings. Rent is {AcademyWeek.WeeklyRent} CR each Monday. Moving out returns the deposit less any unpaid week of travel used.",AcademyWeek.Deposit);
            Text("RECENT TRANSACTIONS","city-name");
            if(w.ledger.Count==0) Text("No transactions recorded yet.");
            for(int i=w.ledger.Count-1;i>=0;i--) Text(w.ledger[i]);
        }
    }
}
