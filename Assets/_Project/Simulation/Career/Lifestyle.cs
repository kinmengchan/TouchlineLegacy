using System;

namespace Touchline.Domain
{
    public enum LifestyleItem { Bicycle, Car, Boots, Jacket, DiningRoom, Cinema }

    [Serializable]
    public sealed class LifestyleRules
    {
        public AgentRules agent;
        public TransferRules transfers;
        public int[] prices;
        public int drivingAge,fanThreshold,fanPremium,fanEnergy,fanAttention;
        public Campaign[] campaigns;
        public int partnershipJobs,partnershipRep,repLimit;
        public SponsorTerms[] contracts;
    }

    [Serializable]
    public struct SponsorTerms
    {
        public int games,target,bonus,reward,penalty;
        public bool goals;
        public bool Valid => games>0 && target>0 && bonus>0 && reward>0 && penalty>0;
    }

    [Serializable]
    public struct Partnership
    {
        public SponsorTerms terms;
        public string name,news;
        public int games,total,rep,limit;
        public bool Active => !string.IsNullOrEmpty(name);
        public bool Valid => limit>=0 && rep>=-limit && rep<=limit && games>=0 && total>=0 &&
            (!Active ? games==0 && total==0 : limit>0 && terms.Valid && games<terms.games);
    }

    [Serializable]
    public sealed class Campaign
    {
        public string name,pitch;

        public Campaign Quote(int brand,PersonalityPath lead)
        {
            if(lead==null || lead.brand!=brand) return this;
            var offer=(Campaign)MemberwiseClone();
            offer.fee+=lead.feeBoost;
            offer.requiredJobs-=lead.jobDiscount;
            return offer;
        }

        internal Campaign WithFanSession(LifestyleRules rules)
        {
            var offer=(Campaign)MemberwiseClone();
            offer.fee+=rules.fanPremium;
            offer.energy+=rules.fanEnergy;
            offer.attention+=rules.fanAttention;
            offer.pitch+=" Includes a fan Q&A after the appearance.";
            return offer;
        }

        public int fee,share,energy,fatigue,reputation,requiredJobs,attention,family,chemistry;
    }

    [Serializable]
    public struct Lifestyle
    {
        public int version,owned,wearing,jobs,bookedWeek,paidWeek,brand;
        public Partnership sponsor;
        public string news;
        public Campaign agreement;
        public bool Owns(LifestyleItem item) => (owned & (1<<(int)item))!=0;
        public bool Wears(LifestyleItem item) => (wearing & (1<<(int)item))!=0;
        public bool Valid => version==1 && sponsor.Valid && owned>=0 && owned<64 && (wearing & ~owned)==0 &&
            (wearing & ~12)==0 && jobs>=0 && paidWeek>=0 && bookedWeek>=0 &&
            (bookedWeek==0 || (brand==0 || brand==1) && agreement!=null &&
            !string.IsNullOrEmpty(agreement.name) && agreement.fee>agreement.share && agreement.share>=0 &&
            agreement.energy>=0 && agreement.fatigue>=0);
    }

    public sealed partial class AcademyWeek
    {
        public Lifestyle lifestyle=new() {version=1};

        public bool CanBuy(LifestyleRules rules,LifestyleItem item)
        {
            int index=(int)item;
            if(!CanManageLife || index<0 || index>=rules.prices.Length || lifestyle.Owns(item) ||
                rules.prices[index]<0 || credits<rules.prices[index]) return false;
            return item switch {
                LifestyleItem.Car=>Age>=rules.drivingAge,
                LifestyleItem.Cinema=>apartment,
                LifestyleItem.DiningRoom=>!apartment,
                _=>true
            };
        }

        public bool Shop(int expected,int revision,LifestyleRules rules,LifestyleItem item)
        {
            if(!CanManageLife || slot!=expected || revision!=lifeRevision) return false;
            bool outfit=item==LifestyleItem.Boots || item==LifestyleItem.Jacket;
            if(CanBuy(rules,item))
            {
                lifestyle.owned|=1<<(int)item;
                PostCredits(-rules.prices[(int)item],item==LifestyleItem.DiningRoom ? "Dining room" : item.ToString());
            }
            else if(outfit && lifestyle.Owns(item)) lifeRevision++;
            else return false;
            if(outfit) lifestyle.wearing^=1<<(int)item;
            return true;
        }

        public bool CanPartner(LifestyleRules rules) => CanManageLife && !CampaignLive && !CampaignPaid &&
            !lifestyle.sponsor.Active && lifestyle.jobs>=rules.partnershipJobs && Reputation>=rules.partnershipRep;

        public bool SignPartner(int expected,int revision,LifestyleRules rules,int brand,bool stretch=false)
        {
            if(expected!=slot || revision!=lifeRevision || !CanPartner(rules) || brand<0 ||
                brand>=rules.contracts.Length || !rules.contracts[brand].Valid) return false;
            ref var s=ref lifestyle.sponsor;
            if(stretch && AgentTrust(rules.agent)<rules.agent.trusted) return false;
            s.terms=PartnerTerms(rules,brand,stretch);
            s.name=rules.campaigns[brand].name;
            s.limit=rules.repLimit;
            s.rep=Math.Clamp(s.rep,-s.limit,s.limit);
            s.news=s.name+" signs No. 7.";
            lifeRevision++;
            return true;
        }

        void CreditSponsor(FullMatch match)
        {
            ref var s=ref lifestyle.sponsor;
            if(!s.Active) return;
            s.games++;
            s.total+=s.terms.goals ? match.scored : match.completed;
            if(s.games<s.terms.games)
            {
                media.Latest.sponsorUpdate=$"{s.name}   /   {s.total} of {s.terms.target} "+
                    (s.terms.goals ? "goals" : "passes")+$"   ·   Games left {s.terms.games-s.games}";
                return;
            }
            bool met=s.total>=s.terms.target;
            int next=Math.Clamp(s.rep+(met ? s.terms.reward : -s.terms.penalty),-s.limit,s.limit);
            if(met) PostCredits(s.terms.bonus,s.name+" bonus");
            s.news=$"{s.name}   /   {s.total} of {s.terms.target} "+(s.terms.goals ? "goals" : "passes")+
                (met ? $"   ·   +{s.terms.bonus} CR" : "   ·   Target missed")+$"   ·   Sponsor REP {next-s.rep:+0;-0;0}";
            media.Latest.sponsorUpdate=s.news;
            if(met) agent.hits++;
            else agent.misses++;
            s.rep=next;
            s.name="";
            s.games=s.total=0;
            lifeRevision++;
        }

        public bool CampaignLive => lifestyle.bookedWeek==ClubWeek;
        public bool CampaignPaid => lifestyle.paidWeek==ClubWeek;
        public bool CampaignSlot => CanManageLife && !Resting && !ReturnDue && Period==1;
        public bool CanSignCampaign(Campaign deal) => CanManageLife && !CampaignPaid && !CampaignLive &&
            (!lifestyle.sponsor.Active || lifestyle.sponsor.name==deal.name) &&
            !Resting && !ReturnDue && Reputation>=deal.reputation && lifestyle.jobs>=deal.requiredJobs &&
            (Day<6 || Period<=1);

        public bool CanCounterCampaign(LifestyleRules rules) =>
            rules.fanThreshold>0 && media.standing.support>=rules.fanThreshold;

        public bool SignCampaign(int expected,int revision,LifestyleRules rules,int brand,PersonalityRules traits=null,bool counter=false)
        {
            if(slot!=expected || lifeRevision!=revision || brand<0 || brand>=rules.campaigns.Length) return false;
            var deal=rules.campaigns[brand].Quote(brand,traits==null ? null : personality.Lead(traits));
            if(!CanSignCampaign(deal)) return false;
            if(counter)
            {
                if(!CanCounterCampaign(rules)) return false;
                deal=deal.WithFanSession(rules);
            }
            lifestyle.brand=brand;
            lifestyle.bookedWeek=ClubWeek;
            lifestyle.agreement=deal;
            lifeRevision++;
            return true;
        }

        public bool CancelCampaign(int expected,int revision)
        {
            if(slot!=expected || lifeRevision!=revision || !CampaignLive || !CanManageLife) return false;
            lifestyle.bookedWeek=0;
            lifestyle.agreement=null;
            lifeRevision++;
            return true;
        }

        public AcademyWeek PreviewCampaign(bool share)
        {
            if(!CampaignLive || !CampaignSlot) return null;
            var copy=PreviewCopy();
            return copy.FulfilCampaign(slot,lifeRevision,share) ? copy : null;
        }

        public bool FulfilCampaign(int expected,int revision,bool share)
        {
            if(slot!=expected || revision!=lifeRevision || !CampaignLive || !CampaignSlot) return false;
            var deal=lifestyle.agreement;
            if(energy<deal.energy) return false;
            lifestyle.jobs++;
            lifestyle.paidWeek=ClubWeek;
            lifestyle.bookedWeek=0;
            lifestyle.agreement=null;
            energy-=deal.energy;
            fatigue=Clamp(fatigue+deal.fatigue);
            attention+=deal.attention;
            PostCredits(deal.fee,deal.name);
            if(share)
            {
                PostCredits(-deal.share,"Community share");
                if(lifestyle.brand==0) ShareWithAcademy();
                family+=deal.family;
                chemistry+=deal.chemistry;
            }
            lifestyle.news=deal.name+(share ? "   /   No. 7 shares the fee with the community." :
                "   /   No. 7 completes the appearance.");
            Advance(lifestyle.news);
            return true;
        }
    }
}
