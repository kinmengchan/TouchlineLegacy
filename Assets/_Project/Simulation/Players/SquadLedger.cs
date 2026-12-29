using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public sealed class PlayerRecord
    {
        public string id, name, role, cityId;
        public int startingAge, joinedSeason;
        public int[] ratings;
        public int Age(int season) => startingAge+season-joinedSeason;

        // GDD §12. Ties go to speed, never reduce a rating already at or below the floor.
        public static int PaceLoss(int[] stats,int age,int declineAfter,int floor)
        {
            if(age<=declineAfter || stats==null || stats.Length<11) return -1;
            int index=stats[10]>=stats[9] ? 10 : 9;
            return stats[index]>floor ? index : -1;
        }

        public void CloseSeason(int season,int declineAfter,int floor)
        {
            int index=PaceLoss(ratings,Age(season),declineAfter,floor);
            if(index>=0) ratings[index]--;
        }
    }

    [Serializable]
    public sealed class SquadSheet
    {
        public PlayerRecord[] players;
        public int matchesPerSeason,declineAfter,floor;
        public string[] labels;
    }

    [Serializable]
    public sealed class MatchMemory
    {
        public string fixture;
        public int home,away,season,round,userGoals;
        public string[] people,looks;
        public int[] ages;
        public bool Played(string id) => Array.IndexOf(people,id)>=0;
    }

    // Exhibition history is separate from the deterministic match and career saves.
    [Serializable]
    public sealed class SquadLedger
    {
        public int version=1,season=1,round;
        public List<PlayerRecord> people=new();
        public List<MatchMemory> history=new();

        public PlayerRecord Resolve(string id,PlayerRecord source)
        {
            var person=people.Find(p=>p.id==id);
            if(person!=null) return person;
            person=new PlayerRecord {
                id=id, name=source.name, role=source.role, cityId=source.cityId,
                startingAge=source.startingAge, joinedSeason=season,
                ratings=(int[])source.ratings.Clone()
            };
            people.Add(person);
            return person;
        }

        public bool Complete(FullMatch game,string fixture,SquadSheet rules,PlayerRecord[] roster,string[] looks)
        {
            if(game.Practice || !game.finished || string.IsNullOrEmpty(fixture) ||
                history.Exists(h=>h.fixture==fixture)) return false;
            // All starters appeared. A reserve can be replaced before the whistle.
            int count=22+game.subs[0]+game.subs[1];
            var result=new MatchMemory {
                fixture=fixture,season=season,round=round+1,home=game.goals[0],away=game.goals[1],
                userGoals=game.scored,people=new string[count],looks=new string[count],ages=new int[count]
            };
            int n=0;
            for(int i=0;i<32;i++)
            {
                if(i>=22 && (i<27 ? i-22>=game.subs[0] : i-27>=game.subs[1])) continue;
                result.people[n]=roster[i].id;
                result.looks[n]=looks[i];
                result.ages[n++]=roster[i].Age(season);
            }
            history.Add(result);
            if(++round==rules.matchesPerSeason)
            {
                foreach(var person in people) person.CloseSeason(season,rules.declineAfter,rules.floor);
                round=0;
                season++;
            }
            return true;
        }
    }
}
