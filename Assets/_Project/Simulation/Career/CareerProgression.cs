using System;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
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
