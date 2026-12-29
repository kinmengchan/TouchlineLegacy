using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class LifeEvent
    {
        public string id,title,place,story,requires,after;
        public LifeRoute[] routes;
        public int minRep,minAge;
        public bool Fame => minRep>0;
    }

    [Serializable]
    public sealed class LifeRoute
    {
        public string name,trip,reply,unlock,fan,message;
        public int cost,energy,load,bond,trust,chemistry,attention,fee,turnout;
    }

    public enum JourneyKind { Local, HomeCamera, Walk, Pass, Travel, Bicycle, Car }
    public enum LivingChoice { TravelPass, Camera, Apartment, MoveOut }

    public sealed partial class AcademyWeek
    {
        // GDD 05. All prices are fictional career credits.
        public const int PassFare=30,CameraCost=120,Deposit=500,WeeklyRent=20,Allowance=60;
        public bool cameraOwned,apartment,usedCommute;
        public int DepositReturn => Deposit-(usedCommute ? WeeklyRent : 0);
        public int passWeek,lifeWeek,lifeRevision;
        public string lastOuting;
        public List<string> ledger=new(),lifeHistory=new(),lifeSeen=new();
        public bool PassReady => passWeek==ClubWeek;
        public int WeeklyNet => Allowance+weeklyBonus-(apartment ? WeeklyRent : 0);
        public bool CanManageLife => Signed && !Assessing && !PassingShirt && !Matchday && skillBook.activeSlot<0;

        void PostCredits(int amount,string reason)
        {
            credits+=amount;
            lifeRevision++;
            ledger.Add($"S{Season} W{Week}   /   {reason}   {amount:+0;-0;0}   ·   {credits} CR");
            if(ledger.Count>24) ledger.RemoveAt(0);
        }

        public bool ManageLife(int expected,int revision,LivingChoice choice)
        {
            if(!CanManageLife || expected!=slot || revision!=lifeRevision) return false;
            switch(choice)
            {
                case LivingChoice.TravelPass when !lifestyle.Owns(LifestyleItem.Car) && passWeek!=ClubWeek && lifeWeek!=ClubWeek && credits>=PassFare:
                    passWeek=ClubWeek; PostCredits(-PassFare,"Travel pass"); break;
                case LivingChoice.Camera when !cameraOwned && credits>=CameraCost:
                    cameraOwned=true; PostCredits(-CameraCost,"Camera"); break;
                case LivingChoice.Apartment when !apartment && credits>=Deposit:
                    apartment=true; PostCredits(-Deposit,"Apartment deposit"); break;
                case LivingChoice.MoveOut when apartment:
                    apartment=false;
                    PostCredits(Deposit,"Deposit returned");
                    if(usedCommute) PostCredits(-WeeklyRent,"Final week");
                    usedCommute=false;
                    break;
                default: return false;
            }
            return true;
        }

        public int LocalFanLift => Signed ? continuity.Recall("turnout/"+ClubCountry+"/"+Team(0)) : 0;

        bool RemembersChoice(LifeEvent[] events,string after)
        {
            if(lifeSeen.Contains(after)) return true;
            // Earlier saves retain only the displayed journal entry. Never infer a choice from a decline.
            foreach(var source in events)
            {
                if(!source.Fame || !lifeSeen.Contains(source.id)) continue;
                foreach(var route in source.routes)
                    if(route.unlock==after)
                    {
                        string ending="   /   "+source.title+"   ·   "+route.name+"\n"+route.reply;
                        return lifeHistory.Exists(line=>line.EndsWith(ending,StringComparison.Ordinal));
                    }
            }
            return false;
        }

        public LifeEvent LifeOffer(LifeEvent[] events)
        {
            if(!CanManageLife || Resting || ReturnDue || Period!=1 || lifeWeek==ClubWeek || events==null) return null;
            LifeEvent best=null;
            uint rank=0;
            int priority=int.MinValue;
            foreach(var e in events)
            {
                // Leave a full week for ordinary outings after a spotlight invitation.
                if(e.Fame && (played<=unusedGames || Reputation<e.minRep || Age<e.minAge ||
                    lifeSeen.Contains(e.id) || (lastOuting?.StartsWith("fame.",StringComparison.Ordinal)==true &&
                    ClubWeek-lifeWeek<2))) continue;
                bool follow=!string.IsNullOrEmpty(e.after);
                if(follow && !RemembersChoice(events,e.after)) continue;
                bool eligible=e.requires switch {
                    "goal"=>lastScored>0,
                    "loss"=>lastResult<0,
                    "appearance"=>!CampaignLive && !CampaignPaid && !lifestyle.sponsor.Active,
                    "away"=>Away, "win"=>played>0 && lastResult>0,
                    "child"=>childYear>0 && Year-childYear>=5 && Year-childYear<18,
                    "keys"=>lifeSeen.Contains("keys") && !lifeSeen.Contains("album"),
                    _=>string.IsNullOrEmpty(e.requires)
                };
                if(!eligible || e.id=="keys" && lifeSeen.Contains(e.id)) continue;
                int score=lifeSeen.Contains(e.id) ? 0 : e.requires=="keys" || e.requires=="child" ? 2 : 1;
                // Prefer variety, but keep the only eligible repeatable outing available.
                if(e.Fame) score=e.requires=="goal" || e.requires=="loss" ? 5 : follow ? 4 : 3;
                else if(e.id==lastOuting) score=-1;
                // Mix the event identity last so neighbouring weeks do not rank the same way.
                uint draw=unchecked((uint)Seed*2654435761u ^ (uint)offerSeed ^ WorldDraw.Hash(e.id));
                draw=unchecked(draw*1664525u+1013904223u);
                if(score<priority || score==priority && draw<=rank) continue;
                best=e; priority=score; rank=draw;
            }
            return best;
        }

        public JourneyKind Journey(LifeRoute route)
        {
            if(string.IsNullOrEmpty(route.trip)) return JourneyKind.Local;
            if(route.trip=="film" && cameraOwned) return JourneyKind.HomeCamera;
            if(route.trip!="town" && apartment) return JourneyKind.Walk;
            if(route.trip!="town" && lifestyle.Owns(LifestyleItem.Bicycle)) return JourneyKind.Bicycle;
            if(lifestyle.Owns(LifestyleItem.Car)) return JourneyKind.Car;
            return PassReady ? JourneyKind.Pass : JourneyKind.Travel;
        }

        public AcademyWeek PreviewLife(LifeEvent[] events,string id,int route)
        {
            var copy=PreviewCopy();
            copy.continuity=continuity.CopyMemories();
            copy.media=media.CopyForOuting();
            return copy.ChooseLife(events,slot,lifeRevision,id,route) ? copy : null;
        }

        public bool ChooseLife(LifeEvent[] events,int expected,int revision,string id,int index)
        {
            var e=LifeOffer(events);
            if(e==null || slot!=expected || revision!=lifeRevision || e.id!=id || index< -1 || index>=e.routes.Length)
                return false;
            if(index<0)
            {
                if(e.Fame) lifeSeen.Add(id);
                lifeWeek=ClubWeek; lifeRevision++; lastOuting=id;
                return true;
            }
            var r=e.routes[index];
            bool film=r.trip=="film";
            if(r.cost>credits || energy+r.energy<0 || film && !Available(11)) return false;
            var journey=Journey(r);
            bool travel=journey==JourneyKind.Travel;
            if(travel && Registered && InternationalSlot==slot+1) return false;
            lastOuting=id;
            lifeWeek=ClubWeek;
            lifeRevision++;
            if(journey==JourneyKind.Walk) usedCommute=true;
            if(journey==JourneyKind.Pass) passWeek=0;
            if(r.fee>0)
            {
                lifestyle.paidWeek=ClubWeek;
                lifestyle.jobs++;
                lifestyle.news=r.reply;
                PostCredits(r.fee,r.name);
            }
            if(!string.IsNullOrEmpty(r.unlock)) lifeSeen.Add(r.unlock);
            if(r.turnout>0)
                continuity.Remember("turnout/"+ClubCountry+"/"+Team(0),LocalFanLift+r.turnout);
            if(!string.IsNullOrEmpty(r.fan))
                media.Publish(FeedTopic.Spotlight,slot,Year,e.title,r.reply,r.fan,"adi",r.message);
            attention+=r.attention;
            if(r.cost>0) PostCredits(-r.cost,r.name);
            string entry=$"S{Season} W{Week}   /   {e.title}   ·   {r.name}\n{r.reply}";
            if(!lifeSeen.Contains(id)) lifeSeen.Add(id);
            lifeHistory.Add(entry);
            if(lifeHistory.Count>12) lifeHistory.RemoveAt(0);
            if(travel) Advance("Travel to "+e.place);
            if(film)
            {
                if(!Book(slot,11)) throw new InvalidOperationException("Reserved film session became unavailable");
            }
            else
            {
                energy=Clamp(energy+r.energy);
                fatigue=Clamp(fatigue+r.load);
                family+=r.bond; trust+=r.trust; chemistry+=r.chemistry;
                Advance(e.title);
            }
            last=r.reply+"   /   "+last;
            return true;
        }
    }
}
