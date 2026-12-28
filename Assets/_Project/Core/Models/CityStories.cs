using System;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class CityPerson
    {
        public string id, name, job, place, atlas;
        public int tile, age;
        public bool romance;
        public string trigger,headline,invitation,dilemma,memory,reunion,tradition;
        public int freeDay;
        public string opening, first, second, one, two, outing, plan, promise, alternative,
            kept, changed, future, ending;
    }

    [Serializable]
    public sealed class CityRules
    {
        public int followUpDays,planDays,callbackDays,invitationDays,datingDays,commitmentDays,checkInDays,quietDays,repeatDays;
        public int startBond, startTrust, startChemistry, friendAt, rivalAt, bondStep,
            trustStep, chemistryStep, challenge;
    }

    [Serializable]
    public sealed class CityPack
    {
        public int version;
        public CityRules rules;
        public CityPerson[] people;
    }

    public enum Connection { Meet, Challenge, Cooperate, Date, Friends, Couple, Marry, Wait, Part, Resolve }

    // Independent preview. Save the ordered decisions, rebuild effects instead of granting them on load.
    [Serializable]
    public sealed class CityStory
    {
        public string person;
        public int teamBond,personalTrust;
        internal CityStory Copy() => (CityStory)MemberwiseClone();
        public bool teamRival;
        public Connection[] decisions = Array.Empty<Connection>();
        // Extra chapters keep the initial friendship and legacy saves intact.
        public int lastNight,adultConnectionNight,datingNight,partnerNight,partnerYear,visits,reunions;
        public Connection[] personal=Array.Empty<Connection>();
        public int Chapters => personal?.Length ?? 0;
        public int Stage => decisions.Length;
        public bool Dating => Chapters>0 ? personal[0]==Connection.Date : Stage >= 2 && decisions[1] == Connection.Date;
        public bool Together => Dating && (Chapters>0 ? Array.IndexOf(personal,Connection.Part)<0 :
            Stage < 4 || decisions[3] == Connection.Couple);
        public bool Committed => Together && (Chapters>0 ? Array.IndexOf(personal,Connection.Couple)>=0 : Stage>=4);
        public bool Married => Chapters>0 ? Array.IndexOf(personal,Connection.Marry)>=0 : Stage >= 5 && decisions[4] == Connection.Marry;
        public bool Complete => Stage >= 4 && (Chapters>0 || !Together || Stage >= 5);

        public string Relationship(CityRules rules)
        {
            if (Married) return "Wife";
            if (Together) return Committed ? "Girlfriend" : "Dating";
            bool friend = Bond(rules) >= rules.friendAt;
            bool rival = Rivalry(rules) >= rules.rivalAt;
            if (rival) return friend ? "Friendly rival" : "Rival";
            return friend ? "Friend" : Stage == 0 && teamBond==0 ? "New" : "Acquaintance";
        }

        int Count(Connection choice) => Array.FindAll(decisions,d => d == choice).Length;
        public int Bond(CityRules r) => Math.Clamp(r.startBond + r.bondStep *
            (teamBond + Stage - Count(Connection.Challenge) - Count(Connection.Part)),0,100);
        public int Trust(CityRules r) => Math.Clamp(r.startTrust + personalTrust + r.trustStep *
            (Count(Connection.Cooperate) + Count(Connection.Resolve)),0,100);
        public int Chemistry(CityRules r) => Math.Clamp(r.startChemistry +
            (Stage > 0 && decisions[0] == Connection.Cooperate ? r.chemistryStep : 0),0,100);
        public int Rivalry(CityRules r) => Count(Connection.Resolve) > 0 ? 0 :
            Math.Clamp((Count(Connection.Challenge)+(teamRival ? 1 : 0))*r.challenge,0,100);

        public bool CanChoose(CityPerson p, int playerAge, bool single, Connection choice)
        {
            if (person != p.id || Complete) return false;
            bool adult = playerAge >= 18 && p.age >= 18 && p.romance;
            return Stage switch
            {
                0 or 2 => choice == Connection.Cooperate || choice == Connection.Meet,
                1 => choice == Connection.Friends || choice == Connection.Challenge ||
                     (choice == Connection.Date && adult && single),
                3 when Dating => choice == Connection.Part || (choice == Connection.Couple && adult),
                3 => choice == Connection.Friends || choice == Connection.Challenge ||
                    (choice == Connection.Resolve && Count(Connection.Challenge) > 0),
                4 => adult && (choice == Connection.Marry || choice == Connection.Wait),
                _ => false
            };
        }
    }

    [Serializable]
    public sealed class CitySession
    {
        public int version = 1;
        public int revision,previewDay,declinedNight,lastReunionNight;
        public string lastScene;
        public CityStory[] stories = Array.Empty<CityStory>();

        public CitySession CopyContact(string person)
        {
            var copy=(CitySession)MemberwiseClone();
            copy.stories=Array.ConvertAll(stories,s=>s.person==person ? s.Copy() : s);
            return copy;
        }

        public CityStory Find(string person) =>
            Array.Find(stories,s => s.person == person) ?? new CityStory { person = person };

        public bool Single => !Array.Exists(stories,s => s.Together);

        public void TeamConnection(string person,bool rival)
        {
            var story=Find(person);
            if(!Array.Exists(stories,s=>s.person==person))
            {
                Array.Resize(ref stories,stories.Length+1);
                stories[stories.Length-1]=story;
            }
            if(rival) story.teamRival=true;
            else story.teamBond++;
            revision++;
        }

        public bool Commit(CityPerson p, int age, int expectedRevision, Connection choice)
        {
            if (version != 1 || revision != expectedRevision) return false;
            var story = Find(p.id);
            if (!story.CanChoose(p,age,Single,choice)) return false;
            if (!Array.Exists(stories,s=>s.person==p.id))
            {
                Array.Resize(ref stories,stories.Length+1);
                stories[stories.Length-1] = story;
            }
            Array.Resize(ref story.decisions,story.Stage+1);
            story.decisions[story.Stage-1] = choice;
            revision++;
            return true;
        }
    }
}
