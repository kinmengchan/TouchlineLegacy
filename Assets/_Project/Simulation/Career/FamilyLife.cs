using System;

namespace Touchline.Domain
{
    [Serializable]
    public struct FamilyRules
    {
        public int deadlineDay,familyGain,familyLoss,trustLoss,mentorVisits,schoolAge,legendSeasons;

        public ChildStage Stage(int age) => age<2 ? ChildStage.Infant :
            age<schoolAge ? ChildStage.Little : age<13 ? ChildStage.Junior :
            age<18 ? ChildStage.Teen : ChildStage.Grown;
    }

    public enum ChildStage { Infant, Little, Junior, Teen, Grown }

    public enum PersonalBeat { None, Friend, Partner, Marriage, Child, Repair }

    [Serializable]
    public struct FamilyLife
    {
        public int version,week,due,visits,otherYear;
        public bool otherAdopted,mentor,used;
        // A relative of the current player, separate from their own children.
        public int siblingYear;
        public bool siblingAdopted;
        public string person,conflict,report;
        public PersonalBeat beat;
        public FamilyRules terms;
        public bool Pending => beat!=PersonalBeat.None;
        public bool Valid => version==1 && week>=0 && visits>=0 && otherYear>=0 && siblingYear>=0 &&
            (!Pending || beat>=PersonalBeat.Friend && beat<=PersonalBeat.Repair &&
                !string.IsNullOrEmpty(person) && due>=0 && terms.mentorVisits>0);
    }

    public sealed partial class AcademyWeek
    {
        public FamilyLife homeLife=new() {version=1};
        public const string ChildContact="family/children";
        public int FamilyDeadline(FamilyRules r) => slot/21*21+r.deadlineDay*3+2;

        public PersonalBeat PersonalInvite(CityPack pack,FamilyRules rules,out string who)
        {
            who=null;
            if(!CanManageLife || homeLife.Pending || homeLife.week==ClubWeek ||
                slot>FamilyDeadline(rules) || Resting || ReturnDue) return PersonalBeat.None;
            if(!string.IsNullOrEmpty(homeLife.conflict))
            {
                who=homeLife.conflict;
                return PersonalBeat.Repair;
            }
            // Rank known contacts independently of the order they were met.
            uint best=0;
            string pick=null;
            PersonalBeat beat=PersonalBeat.None;
            void Consider(string id,PersonalBeat type)
            {
                uint rank=WorldDraw.Hash(id+"/"+offerSeed+"/"+ClubWeek);
                rank=unchecked(rank*1664525u+1013904223u);
                if(pick!=null && (rank<best || rank==best && string.CompareOrdinal(id,pick)>=0)) return;
                best=rank; pick=id; beat=type;
            }
            if(childYear>0) Consider(ChildContact,PersonalBeat.Child);
            foreach(var story in city.stories)
            {
                var p=Array.Find(pack.people,x=>x.id==story.person);
                if(p==null || story.Stage==0 && story.teamBond==0) continue;
                if(story.Committed && Age>=18 && p.age>=18 && p.romance)
                    Consider(p.id,story.Married ? PersonalBeat.Marriage : PersonalBeat.Partner);
                else if(!story.Together && story.Bond(pack.rules)>=pack.rules.friendAt)
                    Consider(p.id,PersonalBeat.Friend);
            }
            who=pick;
            return beat;
        }

        public bool ReplyPersonal(int expected,int revision,CityPack pack,FamilyRules rules,string who,PersonalBeat beat,bool accept)
        {
            if(expected!=slot || revision!=lifeRevision || beat==PersonalBeat.None ||
                PersonalInvite(pack,rules,out string live)!=beat || who!=live) return false;
            lifeRevision++;
            homeLife.week=ClubWeek;
            if(!accept)
            {
                homeLife.report="You left the evening free.";
                if(beat==PersonalBeat.Repair) homeLife.conflict="";
                return true;
            }
            homeLife.person=who;
            homeLife.terms=rules;
            homeLife.due=FamilyDeadline(rules);
            homeLife.beat=beat;
            return true;
        }

        // Calendar previews share city state. Copy the affected record before writing to it.
        void AdjustContact(string id,int trustDelta,bool bond)
        {
            if(id==ChildContact) return;
            city=city.CopyContact(id);
            var story=city.Find(id);
            story.personalTrust=Math.Clamp(story.personalTrust+trustDelta,-100,0);
            if(bond) story.teamBond++;
            city.revision++;
        }

        void MissPersonal()
        {
            if(!homeLife.Pending || slot<homeLife.due) return;
            var r=homeLife.terms;
            if(homeLife.person==ChildContact) family=Math.Max(0,family-r.familyLoss);
            else AdjustContact(homeLife.person,-r.trustLoss,false);
            BreakWord();
            if(string.IsNullOrEmpty(crises.home)) crises.home=homeLife.person;
            homeLife.conflict=homeLife.person;
            homeLife.beat=PersonalBeat.None;
            homeLife.report="You missed the evening. A chance to make up will come next week.";
            last+="   /   "+homeLife.report;
            lifeRevision++;
        }

        public bool SpendEvening(int expected,int revision)
        {
            if(slot!=expected || revision!=lifeRevision || !CanManageLife || !homeLife.Pending ||
                Period!=2 || slot>homeLife.due) return false;
            var r=homeLife.terms;
            bool child=homeLife.person==ChildContact;
            bool repair=homeLife.beat==PersonalBeat.Repair;
            AdjustContact(homeLife.person,repair ? r.trustLoss : 0,true);
            if(child || city.Find(homeLife.person).Committed) family+=r.familyGain;
            if(child) homeLife.visits++;
            homeLife.report=child && Year-childYear<r.schoolAge ?
                "You read the bedtime story all the way to the dragon’s last save." :
                repair ? "You put the phone away and listened. The apology landed." :
                child ? (r.Stage(Year-childYear) switch {
                    ChildStage.Grown=>"You sorted the old match tickets together and relived the away days.",
                    ChildStage.Teen=>"You watched your debut together and talked about the nerves before kick-off.",
                    _=>"Your child saved the ticket in a scrapbook. You wrote the score together."
                }) :
                homeLife.beat==PersonalBeat.Marriage ? "You both picked a night to keep free. No press, no football." :
                homeLife.beat==PersonalBeat.Partner ? "You talked through the away trips and made time for each other." :
                "You stayed until the café closed. A friend got to hear your side of the story.";
            StartLetter(Correspondent.Home,homeLife.person,homeLife.report,!repair);
            homeLife.beat=PersonalBeat.None;
            homeLife.conflict="";
            lifeRevision++;
            Advance(homeLife.report);
            return true;
        }

        public bool SwapSuccessor(int expected,int revision)
        {
            if(slot!=expected || revision!=lifeRevision || !CanManageLife || childYear==0 || homeLife.otherYear==0) return false;
            (childYear,homeLife.otherYear)=(homeLife.otherYear,childYear);
            (adopted,homeLife.otherAdopted)=(homeLife.otherAdopted,adopted);
            lifeRevision++;
            return true;
        }

        public bool ParentSession(int expected,int revision,bool independent)
        {
            if(slot!=expected || revision!=lifeRevision || !CanManageLife || Season!=1 ||
                !homeLife.mentor || homeLife.used) return false;
            if(!independent && (Period!=1 || !Book(slot,11))) return false;
            homeLife.used=true;
            lifeRevision++;
            if(independent) return true;
            family+=homeLife.terms.familyGain;
            last="Film review with your parent   /   You spotted the run together.";
            return true;
        }
    }
}
