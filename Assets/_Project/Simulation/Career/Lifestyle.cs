using System;

namespace Touchline.Domain
{
    public enum LifestyleItem { Bicycle, Car, Boots, Jacket, DiningRoom, Cinema }

    [Serializable]
    public sealed class LifestyleRules
    {
        public int[] prices;
        public int drivingAge;
        public Campaign[] campaigns;
    }

    [Serializable]
    public sealed class Campaign
    {
        public string name,pitch;
        public int fee,share,energy,fatigue,reputation,requiredJobs,attention,family,chemistry;
    }

    [Serializable]
    public struct Lifestyle
    {
        public int version,owned,wearing,jobs,bookedWeek,paidWeek,brand;
        public string news;
        public Campaign agreement;
        public bool Owns(LifestyleItem item) => (owned & (1<<(int)item))!=0;
        public bool Wears(LifestyleItem item) => (wearing & (1<<(int)item))!=0;
        public bool Valid => version==1 && owned>=0 && owned<64 && (wearing & ~owned)==0 &&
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

        public bool CampaignLive => lifestyle.bookedWeek==ClubWeek;
        public bool CampaignPaid => lifestyle.paidWeek==ClubWeek;
        public bool CampaignSlot => CanManageLife && !Resting && !ReturnDue && Period==1;
        public bool CanSignCampaign(Campaign deal) => CanManageLife && !CampaignPaid && !CampaignLive &&
            !Resting && !ReturnDue && Reputation>=deal.reputation && lifestyle.jobs>=deal.requiredJobs &&
            (Day<6 || Period<=1);

        public bool SignCampaign(int expected,int revision,LifestyleRules rules,int brand)
        {
            if(slot!=expected || lifeRevision!=revision || brand<0 || brand>=rules.campaigns.Length) return false;
            var deal=rules.campaigns[brand];
            if(!CanSignCampaign(deal)) return false;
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
