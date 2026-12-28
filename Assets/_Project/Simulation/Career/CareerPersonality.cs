using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class PersonalityPath
    {
        public string code,name,hint,person,title,message;
        public int session;
        public int brand,feeBoost,jobDiscount,renewal,bid,bond,passes,loss,trust;
    }

    [Serializable]
    public sealed class PersonalityRules
    {
        public int window,threshold,managerTrust;
        public PersonalityPath[] paths;
    }

    [Serializable]
    public struct CareerPersonality
    {
        // Immutable history also keeps MemberwiseClone previews isolated.
        public const int Capacity=16;
        public int version,visitSeason;
        public string history,source,report;

        public bool Upgrade(int season)
        {
            if(version==0 && string.IsNullOrEmpty(history) && visitSeason==0) version=1;
            if(version!=1 || visitSeason<0 || visitSeason>season) return false;
            history??="";
            if(history.Length>Capacity) return false;
            foreach(char code in history) if("PSTR".IndexOf(code)<0) return false;
            return true;
        }

        internal void Record(char code,string reason)
        {
            version=1;
            history+=code;
            if(history.Length>Capacity) history=history.Substring(history.Length-Capacity);
            source=reason;
        }

        public int Count(PersonalityPath path,PersonalityRules rules)
        {
            int count=0,length=history?.Length??0;
            for(int i=Math.Max(0,length-rules.window);i<length;i++)
                if(history[i]==path.code[0]) count++;
            return count;
        }

        public PersonalityPath Lead(PersonalityRules rules)
        {
            PersonalityPath leader=null;
            int best=rules.threshold-1;
            foreach(var path in rules.paths)
            {
                int score=Count(path,rules);
                if(score<best) continue;
                leader=score==best ? null : path;
                best=score;
            }
            return leader;
        }
    }

    public sealed partial class AcademyWeek
    {
        public CareerPersonality personality=new() {version=1};

        public PersonalityPath ManagerPreference(PersonalityRules rules)
        {
            uint index=WorldDraw.Hash(CoachKey(Team(0),Year))%(uint)rules.paths.Length;
            return rules.paths[index];
        }

        // Quote from copies. Already accepted promises keep their original terms.
        public TransferRules ManagerTerms(AcademyCatalogue pack)
        {
            var terms=pack.lifestyle.transfers;
            var lead=personality.Lead(pack.personality);
            if(lead==null) return terms;
            terms.renewalPremium+=lead.renewal;
            terms.bidPremium+=lead.bid;
            if(lead==ManagerPreference(pack.personality))
                terms.keptTrust+=pack.personality.managerTrust;
            return terms;
        }

        public SquadRules RoomTerms(AcademyCatalogue pack)
        {
            var terms=pack.squadLife;
            var lead=personality.Lead(pack.personality);
            if(lead==null) return terms;
            terms.bondGain+=lead.bond;
            terms.bondLoss+=lead.loss;
            terms.passTarget+=lead.passes;
            terms.coachGain+=lead.trust;
            return terms;
        }

        public bool PersonalityReady(PersonalityRules rules) =>
            CanManageLife && Period==1 && !Resting && !ReturnDue && personality.visitSeason<Season &&
            personality.Lead(rules) is PersonalityPath path && Available(path.session);

        public bool MeetContact(int expected,int revision,string code,PersonalityRules rules)
        {
            if(slot!=expected || revision!=lifeRevision || !PersonalityReady(rules)) return false;
            var path=personality.Lead(rules);
            if(path.code!=code || !Book(expected,path.session)) return false;
            city=city.CopyContact(path.person);
            city.TeamConnection(path.person,false);
            personality.visitSeason=Season;
            personality.report=path.title+"   /   "+Sessions[path.session].name;
            lifeRevision++;
            return true;
        }
    }
}
