using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class AgentRules
    {
        public string name;
        public int startingTrust,jobTrust,clubTrust,hitTrust,missTrust,trusted,raise,trustedRaise;
        public int[] extraTargets,extraBonus;
    }

    [Serializable]
    public struct PersonalAgent
    {
        public int version,registrations,hits,misses,season,kind,quote;
        public bool midseason;
        public string club;

        public bool Valid => version==1 && registrations>=0 && hits>=0 && misses>=0 && season>=0 &&
            kind>=0 && kind<=2 && (season==0 ? quote==0 : quote>0 && !string.IsNullOrEmpty(club));
    }

    public sealed partial class AcademyWeek
    {
        public PersonalAgent agent=new() {version=1};

        public int AgentTrust(AgentRules r) => Clamp(r.startingTrust+lifestyle.jobs*r.jobTrust+
            agent.registrations*r.clubTrust+agent.hits*r.hitTrust-agent.misses*r.missTrust);

        public bool CounterUsed => agent.season==Season && agent.midseason==Midseason;

        public int AgentRaise(Deal d,AgentRules r) => CounterUsed ? 0 :
            Math.Min(d.room-d.bonus,AgentTrust(r)>=r.trusted ? r.trustedRaise : r.raise);

        public bool CounterOffer(int expected,int revision,int index,string club,int quote,AgentRules rules)
        {
            if(slot!=expected || revision!=lifeRevision || !CanManageLife || CounterUsed) return false;
            var offers=Choices();
            if(index<0 || index>=offers.Length) return false;
            var d=offers[index];
            int raise=AgentRaise(d,rules);
            if(raise<=0 || d.club!=club || quote!=d.bonus+raise) return false;
            agent.season=Season;
            agent.midseason=Midseason;
            agent.kind=index;
            agent.club=club;
            agent.quote=quote;
            lifeRevision++;
            return true;
        }

        public static SponsorTerms PartnerTerms(LifestyleRules rules,int brand,bool stretch)
        {
            var terms=rules.contracts[brand];
            if(stretch)
            {
                terms.target+=rules.agent.extraTargets[brand];
                terms.bonus+=rules.agent.extraBonus[brand];
            }
            return terms;
        }

        // Advice uses the same minute projections and wage caps as the actual offers.
        public static Deal RecommendDeal(Deal[] deals,bool income)
        {
            Deal best=null;
            foreach(var d in deals)
            {
                if(best==null || (income ?
                    d.bonus>best.bonus || d.bonus==best.bonus && d.minutes>best.minutes :
                    d.minutes>best.minutes || d.minutes==best.minutes && d.bonus>best.bonus))
                    best=d;
            }
            return best;
        }
    }
}
