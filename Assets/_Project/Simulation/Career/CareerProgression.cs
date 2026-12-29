using System;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
        // GDD §12. Older careers start tracking from their next injury or season end.
        public const int DeclineAfter=32, PaceFloor=45;
        public int knocksV1,mentorSeasonV1;
        public string medicalNoteV1,mentorIdV1,mentorNoteV1,paceNoteV1;
        public bool playmakerV1;
        public bool Veteran => Age>DeclineAfter;
        public int PaceAtRisk => PlayerRecord.PaceLoss(ratings,Age,DeclineAfter,PaceFloor);
        public string WingRole => playmakerV1 ? "Wide playmaker" : "Right winger";

        void AgeAtSeasonEnd()
        {
            int index=PaceAtRisk;
            if(index<0) return;
            int before=ratings[index]--;
            paceNoteV1=$"Age {Age}   /   "+(index==10 ? "Speed" : "Acceleration")+$" {before} → {ratings[index]}";
            journey.Add(Year,paceNoteV1);
        }

        void RegisterKnock(string cause)
        {
            if(returnSlot==0) knocksV1++;
            returnSlot=Math.Max(returnSlot,slot+3*RecoveryDays);
            medicalNoteV1=$"S{Season} W{Week}   /   "+cause;
        }

        public bool ExtraSessionReady => CanManageLife && !Resting && !ReturnDue && Period==1 && Available(13);
        public bool ReserveRehab(int expected,int revision)
        {
            if(slot!=expected || lifeRevision!=revision || !managedReturn || !ExtraSessionReady || !Book(expected,13)) return false;
            managedReturn=false;
            last="Reserve session complete. Regular selection limits apply.";
            medicalNoteV1+="   /   "+last;
            lifeRevision++;
            return true;
        }

        public bool ChangeWingRole(int expected,int revision,bool playmaker)
        {
            if(slot!=expected || lifeRevision!=revision || !Veteran || managedReturn || !ExtraSessionReady ||
                playmaker==playmakerV1 || !Book(expected,13)) return false;
            playmakerV1=playmaker;
            last="Role trial complete   /   "+WingRole;
            journey.Add(Year,last);
            lifeRevision++;
            return true;
        }

        public int JuniorShirt
        {
            get
            {
                if(!Veteran || ActiveSquads is not WorldSquads squad) return 0;
                int best=0,age=Age;
                for(int shirt=2;shirt<=11;shirt++)
                {
                    if(shirt==FullMatch.User+1) continue;
                    int candidate=squad.Player(Team(0),shirt).age;
                    if(candidate>=age) continue;
                    best=shirt; age=candidate;
                }
                return best;
            }
        }

        public bool MentorJunior(int expected,int revision,string member,SquadRules rules)
        {
            if(slot!=expected || lifeRevision!=revision || !rules.Valid || !ExtraSessionReady ||
                managedReturn || mentorSeasonV1==Season) return false;
            int shirt=JuniorShirt;
            if(shirt==0 || SquadMember(shirt)!=member) return false;
            string name=ActiveSquads.Player(Team(0),shirt).name;
            if(!Book(expected,13)) return false;
            mentorIdV1=member;
            mentorSeasonV1=Season;
            continuity.Remember("bond/"+member,Clamp(SquadBond(shirt)+rules.bondGain));
            mentorNoteV1=last=$"Season {Season}   /   {name} spotted the return pass. Bond {SquadBond(shirt)}.";
            journey.Add(Year,last);
            lifeRevision++;
            return true;
        }

        // These additive fields default to zero in existing careers.
        public int levelsEarned, xp, statPoints, xpRemainder, lastXp;
        public bool lastLevelUp;
        public int Level => 1+levelsEarned;
        public int NextLevelXp => Math.Min(200,100+10*levelsEarned);
        public const int MasteryThreshold=80, OutfieldStats=20;
        const int SeasonXp=420, PerformanceXp=140, WinXp=140, CapXp=20, FirstFixtureXp=100;

        void AwardExperience(FullMatch game)
        {
            bool win=game.goals[0]>game.goals[1] ||
                game.goals[0]==game.goals[1] && game.penGoals[0]>game.penGoals[1];
            bool standout=game.Rating>=70;
            if(International || game.clubCup) lastXp=CapXp+(win ? 5 : 0)+(standout ? 5 : 0);
            else
            {
                // Keep fractional progress inside the league calendar that earned it.
                int pool=xpRemainder+SeasonXp+(win ? WinXp : 0)+(standout ? PerformanceXp : 0);
                lastXp=pool/SeasonGames;
                xpRemainder=Round+1==SeasonGames ? 0 : pool%SeasonGames;
            }
            if(levelsEarned==0 && xp==0) lastXp+=FirstFixtureXp;
            xp+=lastXp;
            lastLevelUp=xp>=NextLevelXp;
            while(xp>=NextLevelXp)
            {
                xp-=NextLevelXp;
                levelsEarned++;
                statPoints++;
            }
        }

        public bool Allocate(int skill,int expectedRating,int expectedPoints)
        {
            if(skill<0 || skill>=OutfieldStats || statPoints<1 || statPoints!=expectedPoints ||
                ratings[skill]!=expectedRating || ratings[skill]>=MasteryThreshold) return false;
            ratings[skill]++;
            statPoints--;
            return true;
        }
    }
}
