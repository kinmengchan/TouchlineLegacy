using System;
using System.Collections.Generic;

namespace Touchline.Domain
{
    public sealed partial class AcademyWeek
    {
        [Serializable]
        public struct ClubShift
        {
            public string member;
            public int day,minutes;
        }

        public List<ClubShift> clubShifts=new();
        public string injuredMember;
        public int fitDay;
        public string wingReport;
        public int wingReportSlot;

        bool TrackClub => rotation!=null && Signed && worldVersion==1;
        int WingShirt => RoomShirt(SquadTopic.ShirtRace);
        public string WingName => ActiveSquads?.Player(Team(0),WingShirt).name??"No. 14";
        public int WingTarget => rotation.wingRating;
        public int WingMinutes => TeammateMinutes(WingShirt);
        public int WingDaysOut => DaysOut(WingShirt);
        public bool WingChance => TrackClub && Matchday && Reserve && !Resting && !ReturnDue &&
            (WingDaysOut>0 || WingMinutes>=rotation.rotateAt);

        bool UpgradeShifts()
        {
            clubShifts??=new();
            if(clubShifts.Count>7*15 || fitDay<0 || fitDay>slot/3 && string.IsNullOrEmpty(injuredMember)) return false;
            foreach(var shift in clubShifts)
                if(string.IsNullOrEmpty(shift.member) || shift.day<0 || shift.day>slot/3 ||
                    shift.minutes<1 || shift.minutes>90) return false;
            return true;
        }

        public int TeammateMinutes(int shirt)
        {
            if(!TrackClub) return 0;
            string member=SquadMember(shirt);
            int total=0;
            foreach(var shift in clubShifts)
                if(shift.member==member && shift.day>=slot/3-rotation.windowDays) total+=shift.minutes;
            return total;
        }

        public int DaysOut(int shirt) => TrackClub && fitDay>slot/3 && injuredMember==SquadMember(shirt)
            ? fitDay-slot/3 : 0;

        int AbsentShirt
        {
            get
            {
                if(!TrackClub || fitDay<=slot/3) return 0;
                for(int i=2;i<=LeagueHistory.SquadSize;i++)
                    if(i!=7 && DaysOut(i)>0) return i;
                return 0;
            }
        }

        int FreshReserve(int omit=0)
        {
            int best=0,least=int.MaxValue;
            for(int i=0;i<5;i++)
            {
                int shirt=12+(slot/3+i)%5;
                if(shirt==omit || DaysOut(shirt)>0) continue;
                int load=TeammateMinutes(shirt);
                if(load<least) { best=shirt; least=load; }
            }
            return best;
        }

        int RestStarter()
        {
            if(!Matchday || International || rotation==null || !Signed) return 0;
            int absent=AbsentShirt;
            if(absent>0 && absent<=11) return absent;
            int pick=slot/3%2==0 ? 8 : 10;
            int most=TeammateMinutes(pick);
            for(int shirt=2;shirt<=11;shirt++)
            {
                if(shirt==7) continue;
                int load=TeammateMinutes(shirt);
                if(load>most) { most=load; pick=shirt; }
            }
            return most>=rotation.rotateAt || clubShifts.Count==0 && RotationMinutes<90 ? pick : 0;
        }

        void PrepareLineup(FullMatch game)
        {
            if(!Signed || International || rotation==null) return;
            int outgoing=OutgoingShirt;
            if(outgoing!=0) game.RotateStarter(outgoing,FreshReserve());
            if(TrackClub)
                game.TrackClubMinutes(AbsentShirt);
        }

        void RecordClub(FullMatch game,bool bench)
        {
            if(!TrackClub || International) return;
            int day=slot/3;
            clubShifts.RemoveAll(s=>s.day<day-rotation.windowDays);
            // Unplayed fixtures use the named replacement and a full-game XI.
            int outgoing=bench ? OutgoingShirt : game.restedActor;
            int incoming=bench ? (outgoing==0 ? 0 : FreshReserve()) : game.startingReserve-11;
            int cover=bench ? (incoming!=WingShirt && WingDaysOut==0 ? WingShirt : FreshReserve(incoming)) : 0;
            int candidate=0,highest=0;
            for(int shirt=1;shirt<=LeagueHistory.SquadSize;shirt++)
            {
                if(shirt==7 || DaysOut(shirt)>0) continue;
                int minutes=!bench && game.clubMinutes?.Length==17 ? game.clubMinutes[shirt] :
                    (shirt<=11 && shirt!=outgoing || shirt==incoming || shirt==cover ? 90 : 0);
                if(minutes<=0) continue;
                string member=SquadMember(shirt);
                int load=TeammateMinutes(shirt)+minutes;
                clubShifts.Add(new ClubShift {member=member,day=day,minutes=minutes});
                if(shirt==1 || reducedSetbacks || fitDay>day || load<rotation.protectAt || load<=highest) continue;
                uint seed=WorldDraw.Hash("squad/"+game.seed+"/"+member);
                if(WorldDraw.Roll(ref seed,100)>=rotation.teammatePercent) continue;
                candidate=shirt; highest=load;
            }
            // Keep one short absence at a time with the current five-player bench.
            if(candidate!=0)
            {
                injuredMember=SquadMember(candidate);
                fitDay=day+rotation.teammateDays;
            }
        }

        void ResolveWingChance(FullMatch game)
        {
            if(!WingChance) return;
            bool kept=game.Rating>=WingTarget;
            if(CupToday==null && reviewCount==3)
            {
                wingReportSlot=slot;
                wingReport="Right wing   /   Your four-game review decides the next team sheet.";
                return;
            }
            if(kept) { selectionMinutes=30; recallWork=0; }
            wingReportSlot=slot;
            wingReport=$"Right wing   /   {game.Rating/10}.{game.Rating%10}   ·   "+
                (kept ? "You earned a place in the rotation." : "Keep working on "+Sessions[CoachDrill(Team(0),Year)].name+".");
        }
    }
}
