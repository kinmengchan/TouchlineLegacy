using System;

namespace Touchline.Domain
{
    [Serializable]
    public struct ClubJourney
    {
        public int version,departure,coachYear,meetingYear;
        public string firstClub,partner,history;
        public bool invited,replied;

        public bool Valid => version==1 && departure>=0 && coachYear>=0 && meetingYear>=0 &&
            (departure==0 ? !invited && meetingYear==0 :
                !string.IsNullOrEmpty(firstClub) && !string.IsNullOrEmpty(partner) &&
                (meetingYear==0 || meetingYear>=departure)) && (!replied || meetingYear>0);

        internal void Add(int year,string line)
        {
            history=year+"   /   "+line+(string.IsNullOrEmpty(history) ? "" : "\n"+history);
        }
    }

    public sealed partial class AcademyWeek
    {
        public ClubJourney journey=new() {version=1};

        bool UpgradeJourney()
        {
            if(journey.version==0 && journey.departure==0 && string.IsNullOrEmpty(journey.firstClub))
                journey=new ClubJourney {version=1};
            return journey.Valid && (string.IsNullOrEmpty(journey.firstClub) ||
                Signed && (ClubCountry!=national.country || Array.IndexOf(roster,journey.firstClub)>=0));
        }

        void RememberMove(string club,int year,bool promised)
        {
            string home=journey.firstClub;
            if(string.IsNullOrEmpty(home)) return;
            if(Team(0)==home)
            {
                journey.departure=year;
                journey.partner=PartnerAt(home,Year);
                journey.meetingYear=0;
                journey.invited=journey.replied=false;
                journey.Add(year,promised ? "You promised to stay at "+home+" but signed for "+club+". The supporters took down your banner." :
                    "You left "+home+" for "+club+". Your first shirt is still on the clubhouse wall.");
            }
            else if(club==home && journey.departure>0)
            {
                journey.Add(year,"Back at "+home+". "+(SupporterMemory(home)<0 ?
                    "Some supporters still turn their backs." : "The youth team carried your old banner out."));
                journey.departure=journey.meetingYear=0;
                journey.invited=journey.replied=false;
                journey.partner="";
            }
        }

        public bool CommunityReturn => Signed && journey.departure>0 && !journey.invited &&
            Team(0)!=journey.firstClub && string.IsNullOrEmpty(loanParent);

        void ShareWithAcademy()
        {
            if(!CommunityReturn) return;
            string club=journey.firstClub;
            // A fee preview shares the world history. Detach before changing supporter memories.
            continuity=continuity.CopyMemories();
            int next=Math.Min(0,SupporterMemory(club)+1);
            continuity.Remember(TerraceKey(club),next);
            journey.invited=next==0;
            journey.Add(Year,journey.invited ? club+" asked if you’d come home after your support for the academy." :
                club+" thanked you for the new kit. The torn banner still hangs in two pieces.");
        }

        public Deal Homecoming()
        {
            if(!journey.invited || !CanManageLife || !Window || Midseason || OpenTraining ||
                Year<=journey.departure || !string.IsNullOrEmpty(loanParent) || Team(0)==journey.firstClub) return null;
            int index=Array.IndexOf(roster,journey.firstClub);
            if(index<0) return null;
            int tier=0;
            while(index>=Offset(tier+1)) tier++;
            // The academy invitation is a base-pay offer, never a shortcut up the pyramid.
            if(tier<division) return null;
            var offer=new Deal {club=journey.firstClub,title="Homecoming",tier=tier};
            Forecast(offer,Year);
            return offer;
        }

        public bool SignHomecoming(int expected,int revision,string club)
        {
            if(expected!=slot || revision!=lifeRevision) return false;
            var offer=Homecoming();
            if(offer==null || offer.club!=club || !RegisterDeal(1,offer,Season,Year)) return false;
            lifeRevision++;
            return true;
        }

        void RememberReunion()
        {
            if(!Signed || journey.departure==0 || journey.meetingYear>0 ||
                Team(Opponent)!=journey.firstClub || PartnerAt(journey.firstClub,Year)!=journey.partner) return;
            journey.meetingYear=Year;
            journey.Add(Year,"After facing "+journey.firstClub+", your old No. 9 waited in the tunnel.");
        }

        public bool TunnelOpen => journey.meetingYear>0 && !journey.replied && Signed &&
            Team(0)!=journey.firstClub && PartnerAt(journey.firstClub,Year)==journey.partner;

        public bool AnswerReunion(int expected,int revision,bool friendly,SquadRules rules)
        {
            if(slot!=expected || lifeRevision!=revision || !CanManageLife || !TunnelOpen || !rules.Valid) return false;
            string key="bond/"+journey.partner;
            continuity.Remember("race/"+journey.partner,friendly ? 0 : 1);
            continuity.Remember(key,Clamp(continuity.Recall(key)+(friendly ? rules.bondGain : -rules.bondLoss)));
            journey.replied=true;
            journey.Add(Year,friendly ? "You swapped shirts with your old No. 9. The race is over." :
                "You challenged your old No. 9. You both want the last word next time.");
            personality.Record(friendly ? 'T' : 'R',"Tunnel reunion");
            lifeRevision++;
            return true;
        }

        public bool CoachFarewell => Signed && newManagerYear==Year && journey.coachYear!=Year;
        public int HandoverDrill(bool followNew) => CoachDrill(Team(0),followNew ? Year : Year-1);

        public bool TrainAfterDeparture(int expected,int revision,bool followNew,SquadRules rules)
        {
            if(expected!=slot || revision!=lifeRevision || !CanManageLife || !CoachFarewell || !rules.Valid ||
                Resting || ReturnDue || Period!=1 || !Book(expected,HandoverDrill(followNew))) return false;
            journey.coachYear=Year;
            if(followNew) trust+=rules.coachGain;
            else room.morale=Clamp(room.morale+WinMood);
            journey.Add(Year,Team(0)+(followNew ? " welcomed a new manager. You led the first drill." :
                " ran the departed manager’s favourite drill one last time."));
            lifeRevision++;
            return true;
        }
    }
}
