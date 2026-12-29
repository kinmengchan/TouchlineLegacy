using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    [Serializable]
    public struct HomeSupport
    {
        public int receiveMillimetres,passErrorReductionPercent,goalThresholdBonus;
        public bool Valid => receiveMillimetres>=0 && receiveMillimetres<=100 &&
            passErrorReductionPercent>=0 && passErrorReductionPercent<=15 &&
            goalThresholdBonus>=0 && goalThresholdBonus<=16;
    }

    [Serializable]
    public sealed class RotationRules
    {
        public HomeSupport homeSupport;
        public int windowDays,rotateAt,protectAt,fatigueThreshold,knockPercent,teammateDays,teammatePercent,wingRating,spotlightRating;
        public bool Valid => homeSupport.Valid && windowDays>0 && windowDays<7 && rotateAt>0 && protectAt>rotateAt &&
            fatigueThreshold>0 && fatigueThreshold<=100 && knockPercent>0 && knockPercent<=100 &&
            teammateDays>0 && teammatePercent>0 && teammatePercent<=100 && wingRating>0 && wingRating<=100 && spotlightRating>=wingRating && spotlightRating<=100;
    }

    public sealed partial class AcademyWeek
    {
        [Serializable]
        public struct Appearance { public int day,minutes; }
        public List<Appearance> recentMinutes=new();
        [NonSerialized] RotationRules rotation;
        internal HomeSupport Support => Signed && rotation!=null ? rotation.homeSupport : default;

        public void EnableRotation(RotationRules rules)
        {
            if(rules==null || !rules.Valid) throw new ArgumentException("Invalid fixture rotation rules");
            rotation=rules;
        }

        bool UpgradeRotation()
        {
            recentMinutes??=new();
            int previous=-1;
            foreach(var match in recentMinutes)
            {
                if(match.day<=previous || match.day>slot/3 || match.minutes<1 || match.minutes>90) return false;
                previous=match.day;
            }
            return recentMinutes.Count<=7 && UpgradeShifts();
        }

        public int RecentMinutes
        {
            get
            {
                if(rotation==null || !Signed) return 0;
                int total=0;
                foreach(var match in recentMinutes)
                    if(match.day>=slot/3-rotation.windowDays) total+=match.minutes;
                return total;
            }
        }

        public bool Congested => Matchday && RecentMinutes>0;
        public bool MustWatch => Matchday && (Reserve && !WingChance || Resting || ReturnDue);
        public bool CanRestFixture => Congested && !International && !MustWatch && !PassingShirt;
        public int RotationMinutes => !Congested ? 90 : RecentMinutes>=rotation.protectAt ? 30 :
            RecentMinutes>=rotation.rotateAt ? 60 : 90;

        public int IncomingShirt => OutgoingShirt==0 ? 0 : FreshReserve();
        public int OutgoingShirt => RestStarter();

        public int KnockChance(int minutes,int sprintLoad)
        {
            if(!Congested || reducedSetbacks || managedReturn || minutes<=0 ||
                RecentMinutes+minutes<rotation.protectAt ||
                fatigue+(minutes+2)/3+sprintLoad<rotation.fatigueThreshold) return 0;
            return rotation.knockPercent;
        }

        void RecordLoad(FullMatch game,int minutes)
        {
            if(rotation==null || !Signed) return;
            int risk=KnockChance(minutes,game.SprintLoad);
            // Keep the medical roll independent of the engine's replay stream.
            uint seed=WorldDraw.Hash("load/"+game.seed+"/"+slot);
            if(risk>0 && WorldDraw.Roll(ref seed,100)<risk)
                RegisterKnock("Fixture overload");
            int day=slot/3;
            recentMinutes.RemoveAll(a=>a.day<day-rotation.windowDays);
            recentMinutes.Add(new Appearance {day=day,minutes=minutes});
        }

        bool WatchInternational()
        {
            var game=FullMatch.Start(FixtureSeed);
            game.knockout=true;
            SimulateBenchScore(game,0);
            media.Record(this,game,true);
            lastXp=0; lastLevelUp=false;
            cupNight=slot/3+1;
            national.Resolve(game,startYear,false);
            Advance(national.lastScore+"   /   Unavailable");
            return true;
        }
    }
}
