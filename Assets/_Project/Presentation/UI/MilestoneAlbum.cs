using System;
using System.Collections.Generic;
using Touchline.Domain;
using Milestone=Touchline.Presentation.AcademyHub.Milestone;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Touchline.PlayMode")]

namespace Touchline.Presentation
{
    [Serializable]
    internal struct MilestoneLook
    {
        public string face,club;
        public int age,year,number;
        public MatchStyle style;
        public bool boots;
        public bool Valid => age>=16 && FootballerLook.Valid(face);
    }

    [Serializable]
    internal struct FamilyPrize
    {
        public int generation;
        public Milestone kind;
        public string caption;
        public MilestoneLook look;
    }

    internal sealed partial class AcademySave
    {
        public List<FamilyPrize> familyPrizesV1=new();

        public void PassShirt(AcademyWeek successor)
        {
            var memories=new List<FamilyPrize>();
            void Keep(Milestone kind,string caption,MilestoneLook look)
            {
                if(look.Valid) memories.Add(new FamilyPrize {
                    generation=week.generation,kind=kind,caption=caption,look=look
                });
            }
            if(week.honours!=null) foreach(var h in week.honours)
            {
                var look=SeasonLook(h.year,false);
                string label=h.year+"   /   "+h.club;
                if(h.rank==1) Keep(Milestone.Meridian,label,look);
                if(h.leagueTitle) Keep(Milestone.League,label,look);
                if(h.risingStar) Keep(Milestone.RisingStar,label,look);
            }
            if(internationalsV1!=null)
                foreach(var win in internationalsV1)
                    Keep(Milestone.International,win.year+"   /   "+week.national.country,win);
            if(clubCupsV1!=null)
                foreach(var win in clubCupsV1)
                    if(win.number>0 && win.number<=week.clubTrophies.Count)
                        Keep(Milestone.ClubCup,week.clubTrophies[win.number-1],win);
            Keep(Milestone.Transfer,departureV1.year+"   /   "+week.formerClub,departureV1);
            Keep(Milestone.Retirement,retirementV1.year+"   /   Pass the shirt",retirementV1);
            memories.Sort((a,b)=>a.look.year!=b.look.year ? a.look.year.CompareTo(b.look.year) :
                a.kind.CompareTo(b.kind));
            (familyPrizesV1??=new()).AddRange(memories);
            week=successor;
            seasonsV1=new(); internationalsV1=new(); clubCupsV1=new();
            departureV1=retirementV1=default;
            RememberResults();
        }

        // Record changes at the save boundary. Loading an old career establishes
        // the baseline without assigning today's outfit to earlier results.
        public List<MilestoneLook> seasonsV1=new(),internationalsV1=new(),clubCupsV1=new();
        public MilestoneLook departureV1,retirementV1;
        [NonSerialized] int seasonsSeen,cupsSeen,titlesSeen;
        [NonSerialized] string previousClub;
        [NonSerialized] bool retired;

        void RememberResults()
        {
            seasonsSeen=week.honours?.Count??0;
            cupsSeen=week.clubTrophies?.Count??0;
            titlesSeen=week.national?.trophies??0;
            previousClub=week.formerClub;
            retired=week.PassingShirt;
        }

        MilestoneLook Outfit(int year,int number=0,string club=null) => new MilestoneLook {
            club=club,
            face=Look,age=16+year-week.startYear,year=year,number=number,
            style=identityV1.style,boots=week.lifestyle.Wears(LifestyleItem.Boots)
        };

        void RecordMilestones()
        {
            for(int i=seasonsSeen;i<(week.honours?.Count??0);i++)
            {
                var h=week.honours[i];
                if(h.leagueTitle || h.rank==1 || h.risingStar)
                    (seasonsV1??=new()).Add(Outfit(h.year,club:h.club));
            }
            if((week.national?.trophies??0)>titlesSeen)
                (internationalsV1??=new()).Add(Outfit(week.national.championYear,week.national.trophies));
            for(int i=cupsSeen;i<(week.clubTrophies?.Count??0);i++)
                (clubCupsV1??=new()).Add(Outfit(week.Year,i+1,week.Team(0)));
            if(!string.IsNullOrEmpty(week.formerClub) && previousClub!=week.formerClub)
                departureV1=Outfit(week.Year,club:week.formerClub);
            if(week.PassingShirt && !retired) retirementV1=Outfit(week.Year,club:week.Signed ? week.Team(0) : null);
            RememberResults();
        }

        public MilestoneLook SeasonLook(int year,bool international)
        {
            if(international)
            {
                var win=internationalsV1?.FindLast(item=>item.year==year)??default;
                if(win.Valid) return win;
            }
            return seasonsV1?.FindLast(item=>item.year==year)??default;
        }
    }
}
